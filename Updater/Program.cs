using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Diagnostics;
using System.Threading;

namespace Updater
{
    class Program
    {
        // Usage: updater.exe [downloadUrl]
        // If no URL provided, reads from update.config in same directory
        static int Main(string[] args)
        {
            try
            {
                Console.WriteLine("=== Actualizador de Medicion de Tiempos ===\n");

                // Get install path (where updater.exe is located)
                string installPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string url = null;
                string appExeName = "Medicion de Tiempos.exe";

                // Get URL from args or config file
                if (args.Length > 0)
                {
                    url = args[0];
                }
                else
                {
                    string configPath = Path.Combine(installPath, "update.config");
                    if (File.Exists(configPath))
                    {
                        var lines = File.ReadAllLines(configPath);
                        foreach (var line in lines)
                        {
                            if (line.StartsWith("URL="))
                            {
                                url = line.Substring(4).Trim();
                            }
                            else if (line.StartsWith("APP="))
                            {
                                appExeName = line.Substring(4).Trim();
                            }
                        }
                    }
                }

                if (string.IsNullOrEmpty(url))
                {
                    Console.WriteLine("Error: No se especifico URL de descarga.");
                    Console.WriteLine("Uso: updater.exe <url>");
                    Console.WriteLine("O crear archivo update.config con:");
                    Console.WriteLine("URL=https://github.com/user/repo/releases/download/v1.0.0/App.zip");
                    Console.WriteLine("APP=Medicion de Tiempos.exe");
                    Console.ReadKey();
                    return 1;
                }

                Console.WriteLine("URL: " + url);
                Console.WriteLine("Carpeta de instalacion: " + installPath);
                Console.WriteLine("\nPresione Enter para continuar o Ctrl+C para cancelar...");
                Console.ReadLine();

                // Check if main app is running and ask user to close it
                string appExePath = Path.Combine(installPath, appExeName);
                if (File.Exists(appExePath))
                {
                    var appProcessName = Path.GetFileNameWithoutExtension(appExeName);
                    var processes = Process.GetProcessesByName(appProcessName);
                    if (processes.Length > 0)
                    {
                        Console.WriteLine("\nLa aplicacion esta en ejecucion. Por favor cierre la aplicacion y presione Enter...");
                        Console.ReadLine();
                        
                        // Wait a bit and check again
                        Thread.Sleep(1000);
                        processes = Process.GetProcessesByName(appProcessName);
                        if (processes.Length > 0)
                        {
                            Console.WriteLine("Cerrando aplicacion automaticamente...");
                            foreach (var p in processes)
                            {
                                try { p.Kill(); p.WaitForExit(5000); } catch { }
                            }
                        }
                    }
                }

                string tempDir = Path.Combine(Path.GetTempPath(), "updater_temp_" + DateTime.Now.Ticks);
                Directory.CreateDirectory(tempDir);

                string zipPath = Path.Combine(tempDir, "update.zip");

                Console.WriteLine("\nDescargando actualizacion...");
                using (var wc = new WebClient())
                {
                    wc.DownloadProgressChanged += (s, e) => {
                        Console.Write("\rProgreso: {0}%", e.ProgressPercentage);
                    };
                    wc.DownloadFileCompleted += (s, e) => {
                        Console.WriteLine("\nDescarga completada.");
                    };
                    wc.DownloadFileAsync(new Uri(url), zipPath);
                    while (wc.IsBusy) Thread.Sleep(100);
                }

                Console.WriteLine("Extrayendo archivos...");
                string extractDir = Path.Combine(tempDir, "extracted");
                ZipFile.ExtractToDirectory(zipPath, extractDir);

                // Create batch script to replace files after updater exits
                string batchPath = Path.Combine(tempDir, "update.bat");
                using (var sw = new StreamWriter(batchPath, false, System.Text.Encoding.Default))
                {
                    sw.WriteLine("@echo off");
                    sw.WriteLine("echo Esperando a que el actualizador termine...");
                    sw.WriteLine("timeout /t 2 /nobreak >nul");
                    sw.WriteLine("echo Creando backup...");
                    
                    string backupPath = installPath.TrimEnd('\\') + "_backup_" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    sw.WriteLine("if not exist \"{0}\" mkdir \"{0}\"", backupPath);
                    sw.WriteLine("xcopy \"{0}\\*.*\" \"{1}\\\" /E /I /Y >nul", installPath, backupPath);
                    
                    sw.WriteLine("echo Instalando nueva version...");
                    sw.WriteLine("xcopy \"{0}\\*.*\" \"{1}\\\" /E /Y >nul", extractDir, installPath);
                    
                    sw.WriteLine("echo Limpiando archivos temporales...");
                    sw.WriteLine("rd /s /q \"{0}\" >nul 2>&1", tempDir);
                    
                    sw.WriteLine("echo Actualizacion completada.");
                    
                    // Restart app if exists
                    if (File.Exists(appExePath))
                    {
                        sw.WriteLine("echo Reiniciando aplicacion...");
                        sw.WriteLine("start \"\" \"{0}\"", appExePath);
                    }
                    
                    sw.WriteLine("timeout /t 3 /nobreak >nul");
                    sw.WriteLine("exit");
                }

                Console.WriteLine("\nIniciando proceso de actualizacion...");
                Console.WriteLine("El actualizador se cerrara y la aplicacion se actualizara automaticamente.\n");

                // Start batch and exit
                var psi = new ProcessStartInfo();
                psi.FileName = batchPath;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = false;
                Process.Start(psi);

                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error: " + ex.Message);
                Console.WriteLine("\nPresione una tecla para salir...");
                Console.ReadKey();
                return 2;
            }
        }
    }
}
