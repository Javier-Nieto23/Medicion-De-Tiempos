using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medicion_de_Tiempos
{
    public partial class Form1 : Form
    {
        private int _userId;
        private string _userName;

        public Form1(int userId, string userName) : this()
        {
            _userId = userId;
            _userName = userName;
        }

        private void NewUser_Click(object sender, EventArgs e)
        {
            var f = new NewUserForm();
            f.ShowDialog(this);
            // optionally refresh users/permissions if needed
        }

        private bool ColumnExists(System.Data.SqlClient.SqlConnection conn, string columnName)
        {
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Operaciones') AND name = @col";
                    cmd.Parameters.AddWithValue("@col", columnName);
                    var obj = cmd.ExecuteScalar();
                    return obj != null;
                }
            }
            catch { return false; }
        }

        private void ExcelBtn_Click(object sender, EventArgs e)
        {
            
            if (GridOperaciones.DataSource == null) {
                MessageBox.Show("No hay datos para exportar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel files (*.xlsx)|*.xlsx|CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.FileName = "Operaciones.xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var dt = (System.Data.DataTable)GridOperaciones.DataSource;
                        var ext = System.IO.Path.GetExtension(sfd.FileName)?.ToLowerInvariant();
                        if (ext == ".xlsx")
                        {
                            ExportToXlsx(dt, sfd.FileName);
                        }
                        else
                        {
                            using (var sw = new System.IO.StreamWriter(sfd.FileName, false, Encoding.UTF8))
                            {
                                // header
                                for (int i = 0; i < dt.Columns.Count; i++)
                                {
                                    if (i > 0) sw.Write(",");
                                    sw.Write(EscapeCsv(dt.Columns[i].ColumnName));
                                }
                                sw.WriteLine();

                                // rows
                                foreach (System.Data.DataRow row in dt.Rows)
                                {
                                    for (int i = 0; i < dt.Columns.Count; i++)
                                    {
                                        if (i > 0) sw.Write(",");
                                        var val = row[i];
                                        // Format DateTime values in ISO so Excel recognizes them reliably
                                        if (val is DateTime dtv)
                                        {
                                            sw.Write(EscapeCsv(dtv.ToString("yyyy-MM-dd HH:mm:ss")));
                                        }
                                        else if (val is DBNull || val == null)
                                        {
                                            sw.Write("");
                                        }
                                        else
                                        {
                                            sw.Write(EscapeCsv(Convert.ToString(val)));
                                        }
                                    }
                                    sw.WriteLine();
                                }
                            }
                        }
                        MessageBox.Show("Exportado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExportToXlsx(System.Data.DataTable dt, string path)
        {
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt, "Sheet1");
                wb.SaveAs(path);
            }
        }

        private string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
            this.Resize += Form1_Resize;

            ExcelBtn.Enabled = false;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            // Make some controls adjust if needed; rely mainly on Anchor properties.
            try
            {
                // ensure grid fills available area
                GridOperaciones.Width = Math.Max(300, this.ClientSize.Width - 40);
                GridOperaciones.Height = Math.Max(150, (this.ClientSize.Height / 3));
                groupBox2.Width = this.ClientSize.Width - 30;
                groupBox1.Width = this.ClientSize.Width - 30;
                groupBox2.Height = Math.Max(200, this.ClientSize.Height - groupBox1.Height - 80);
            }
            catch { }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmpresas();
            LoadTiposOperacion();
            RefreshGrid();
            // Initialize pickers to now so user can edit date and time
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            dateTimePicker3.Value = DateTime.Now;
            dateTimePicker4.Value = DateTime.Now;
            UpdateTiempoTotal();

            // Initialize enabled state: only start is enabled
            SetInitialEnabledState();
            // set user info labels
            label14.Text = _userName;
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    // role
                    cmd.CommandText = "SELECT Rol FROM Usuarios WHERE IdUsuario = @id";
                    cmd.Parameters.AddWithValue("@id", _userId);
                    var obj = cmd.ExecuteScalar();
                    string rol = obj == null || obj == DBNull.Value ? "" : obj.ToString();

                    label18.Text = rol;

                    // ✅ VALIDACIÓN DEL BOTÓN
                    if (rol.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        ExcelBtn.Enabled = true;
                    }
                    else
                    {
                        ExcelBtn.Enabled = false;
                    }
                    // count operations
                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT COUNT(1) FROM Operaciones WHERE IdUsuario = @id";
                    cmd.Parameters.AddWithValue("@id", _userId);
                    var cnt = cmd.ExecuteScalar();
                    label17.Text = (cnt == null || cnt == DBNull.Value) ? "0" : cnt.ToString();
                }
            }
            catch { }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Close hidden Login form (end session) if present
                try
                {
                    var open = Application.OpenForms.Cast<Form>().ToArray();
                    foreach (var f in open)
                    {
                        if (f.GetType().Name == "Login")
                        {
                            try { f.Close(); } catch { }
                        }
                    }
                }
                catch { }

                // Attempt to close any remaining Excel processes gracefully
                try
                {
                    var excels = Process.GetProcessesByName("EXCEL");
                    foreach (var p in excels)
                    {
                        try
                        {
                            if (!p.HasExited)
                            {
                                p.CloseMainWindow();
                                if (!p.WaitForExit(2000)) p.Kill();
                            }
                        }
                        catch { }
                    }
                }
                catch { }

                // Exit application
                Application.Exit();
            }
            catch { }
        }

        private void SetInitialEnabledState()
        {
            // Start enabled
            HoraInicioAuto.Enabled = true;
            dateTimePicker1.Enabled = true;

            // Classification and finish disabled until sequence
            HoraClasiInicioAuto.Enabled = false;
            dateTimePicker3.Enabled = false;
            HoraClasiFinAuto.Enabled = false;
            dateTimePicker4.Enabled = false;
            HoraFinAuto.Enabled = false;
            dateTimePicker2.Enabled = false;
            // Agents disabled until user selects a company
            AgenteCmb.Enabled = false;
        }

        private void LoadEmpresas()
        {
            ClienteCmb.Items.Clear();
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SELECT IdEmpresa, NombreRazonSocial FROM Empresas";
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            ClienteCmb.Items.Add(new ComboItem(rdr.GetInt32(0), rdr.GetString(1)));
                        }
                    }
                }
            }
            catch { }
            // Load agents list once so user can select after choosing company
            LoadAgentes();
        }

        private void LoadAgentes()
        {
            AgenteCmb.Items.Clear();
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SELECT IdAgente, NombreAgente FROM Agentes";
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            AgenteCmb.Items.Add(new ComboItem(rdr.GetInt32(0), rdr.GetString(1)));
                        }
                    }
                }
            }
            catch { }
        }

        private void LoadTiposOperacion()
        {
            TipoOperacion.Items.Clear();
            TipoOperacion.Items.Add("Materia Prima");
            TipoOperacion.Items.Add("Activo Fijo");
            TipoOperacion.Items.Add("Definitivo");
            TipoOperacion.Items.Add("Producto Terminado");
            TipoOperacion.Items.Add("Retrabajo");
        }

        private void ClienteCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            // enable agent selection when a company is chosen; agent list is independent
            AgenteCmb.Enabled = true;
        }

        private void AgenteCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            // no-op for now, placeholder if needed
        }

        private void HoraInicioAuto_Click(object sender, EventArgs e)
        {
            var cliente = ClienteCmb.SelectedItem as ComboItem;
            var agente = AgenteCmb.SelectedItem as ComboItem;
            if (cliente == null || agente == null || TipoOperacion.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar cliente, agente y tipo de operacion antes de iniciar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dateTimePicker1.Value = DateTime.Now;
            // mark started -> enable classification start
            HoraClasiInicioAuto.Enabled = true;
            dateTimePicker3.Enabled = true;
            // once started, disable start button to prevent re-trigger
            HoraInicioAuto.Enabled = false;
            dateTimePicker1.Enabled = false;
            UpdateTiempoTotal();

            // Insert a new Operacion immediately with start time
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    var cols = new System.Collections.Generic.List<string> { "TipoOperacion", "HrsIniOp", "IdUsuario" };
                    var paramNames = new System.Collections.Generic.List<string> { "@t", "@hi", "@u" };
                    cmd.Parameters.AddWithValue("@t", TipoOperacion.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@hi", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@u", _userId);

                    if (ColumnExists(conn, "IdEmpresa"))
                    {
                        cols.Add("IdEmpresa");
                        paramNames.Add("@ie");
                        cmd.Parameters.AddWithValue("@ie", cliente.Id);
                    }
                    if (ColumnExists(conn, "IdAgente"))
                    {
                        cols.Add("IdAgente");
                        paramNames.Add("@ia");
                        cmd.Parameters.AddWithValue("@ia", agente.Id);
                    }

                    cmd.CommandText = $"INSERT INTO Operaciones ({string.Join(",", cols)}) VALUES ({string.Join(",", paramNames)}); SELECT SCOPE_IDENTITY();";
                    var idObj = cmd.ExecuteScalar();
                    // Store IdOperacion in Tag of form for later updates
                    if (idObj != null)
                    {
                        this.Tag = Convert.ToInt32(idObj);
                    }
                }

                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar inicio: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HoraFinAuto_Click(object sender, EventArgs e)
        {
            dateTimePicker2.Value = DateTime.Now;
            UpdateTiempoTotal();

            // Update existing Operacion with HrsFinOp and optionally Notas
            if (this.Tag is int opId)
            {
                try
                {
                    // enforce notas only once
                    var existingNota = GetOperacionNotas(opId);
                    if (!string.IsNullOrEmpty(NotasTextbox.Text.Trim()) && !string.IsNullOrEmpty(existingNota))
                    {
                        MessageBox.Show("La nota ya fue registrada y no puede modificarse.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    using (var conn = DBHelper.GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "UPDATE Operaciones SET HrsFinOp = @hf" + (string.IsNullOrEmpty(NotasTextbox.Text.Trim()) || !string.IsNullOrEmpty(existingNota) ? "" : ", Notas = @n") + " WHERE IdOperacion = @id";
                        cmd.Parameters.AddWithValue("@hf", dateTimePicker2.Value);
                        if (!string.IsNullOrEmpty(NotasTextbox.Text.Trim()) && string.IsNullOrEmpty(existingNota))
                            cmd.Parameters.AddWithValue("@n", NotasTextbox.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", opId);
                        cmd.ExecuteNonQuery();
                    }
                    RefreshGrid();
                    MessageBox.Show("Operacion completa registrada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Reset completo del formulario para nueva operación
                    ResetFormularioParaNuevaOperacion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al finalizar operacion: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void HoraClasiInicioAuto_Click(object sender, EventArgs e)
        {
            dateTimePicker3.Value = DateTime.Now;
            // enable classification finish
            HoraClasiFinAuto.Enabled = true;
            dateTimePicker4.Enabled = true;
            HoraClasiInicioAuto.Enabled = false;
            dateTimePicker3.Enabled = false;

            // Update existing Operacion with HrsIniClaf
            int opIdToUpdate = -1;
            if (this.Tag is int opId) opIdToUpdate = opId;
            else opIdToUpdate = GetSelectedOperationIdFromGrid();
            if (opIdToUpdate > 0)
            {
                try
                {
                    using (var conn = DBHelper.GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "UPDATE Operaciones SET HrsIniClaf = @hci WHERE IdOperacion = @id";
                        cmd.Parameters.AddWithValue("@hci", dateTimePicker3.Value);
                        cmd.Parameters.AddWithValue("@id", opIdToUpdate);
                        cmd.ExecuteNonQuery();
                    }
                    RefreshGrid();
                }
                catch { }
            }
        }

        private void HoraClasiFinAuto_Click(object sender, EventArgs e)
        {
            dateTimePicker4.Value = DateTime.Now;
            // after classification finished, enable service finish
            HoraFinAuto.Enabled = true;
            dateTimePicker2.Enabled = true;
            HoraClasiFinAuto.Enabled = false;
            dateTimePicker4.Enabled = false;
            UpdateTiempoTotal();

            int opIdToUpdate = -1;
            if (this.Tag is int opId) opIdToUpdate = opId;
            else opIdToUpdate = GetSelectedOperationIdFromGrid();
            // Update existing Operacion with HrsFinClaf
            if (opIdToUpdate > 0)
            {
                try
                {
                    using (var conn = DBHelper.GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "UPDATE Operaciones SET HrsFinClaf = @hcf WHERE IdOperacion = @id";
                        cmd.Parameters.AddWithValue("@hcf", dateTimePicker4.Value);
                        cmd.Parameters.AddWithValue("@id", opIdToUpdate);
                        cmd.ExecuteNonQuery();
                    }
                    RefreshGrid();
                }
                catch { }
            }
        }

        private void Borrarbtn_Click(object sender, EventArgs e)
        {
            // Reset completo del formulario
            ResetFormularioParaNuevaOperacion();
        }

        private void ResetFormularioParaNuevaOperacion()
        {
            // Limpiar selecciones (no eliminar items)
            ClienteCmb.SelectedIndex = -1;
            AgenteCmb.SelectedIndex = -1;
            TipoOperacion.SelectedIndex = -1;
            NotasTextbox.Clear();

            // Resetear los DateTimePickers a la hora actual
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            dateTimePicker3.Value = DateTime.Now;
            dateTimePicker4.Value = DateTime.Now;
            TimpTotal.Text = string.Empty;

            // Limpiar el Tag (IdOperacion en progreso)
            this.Tag = null;

            // Resetear estado de controles al paso 1
            SetInitialEnabledState();

            // Recargar lista de agentes
            LoadAgentes();

            // Habilitar botones de flujo normal
            Subirbtn.Enabled = true;
            Borrarbtn.Enabled = true;

            // Ocultar botón Guardar Cambios
            GuardarCambiosbtn.Visible = false;
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            // No habilitar automáticamente el siguiente paso
            // La habilitación ocurre solo al presionar Subir o botón automático
        }

        private void dateTimePicker4_ValueChanged(object sender, EventArgs e)
        {
            // No habilitar automáticamente el siguiente paso
            // La habilitación ocurre solo al presionar Subir o botón automático
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTiempoTotal();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            UpdateTiempoTotal();
        }

        private void UpdateTiempoTotal()
        {
            try
            {
                var start = dateTimePicker1.Value;
                var end = dateTimePicker2.Value;
                if (end >= start)
                {
                    var ts = end - start;
                    TimpTotal.Text = string.Format("{0} horas {1} minutos", (int)ts.TotalHours, ts.Minutes);
                }
                else
                {
                    TimpTotal.Text = "Fin antes de inicio";
                }
            }
            catch { }
        }

        private void Subirbtn_Click(object sender, EventArgs e)
        {
            // Flujo secuencial: 1-Inicio operación, 2-Inicio clasificación, 3-Fin clasificación, 4-Fin operación
            // Detectar en qué paso estamos basándonos en qué dateTimePicker está habilitado

            var cliente = ClienteCmb.SelectedItem as ComboItem;
            var agente = AgenteCmb.SelectedItem as ComboItem;

            // Paso 1: Inicio de operación (dateTimePicker1 habilitado y Tag null)
            if (dateTimePicker1.Enabled && this.Tag == null)
            {
                // Validar datos requeridos
                if (cliente == null || agente == null || TipoOperacion.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione cliente, agente y tipo de operacion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insertar inicio de operación
                try
                {
                    using (var conn = DBHelper.GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        var cols = new System.Collections.Generic.List<string> { "TipoOperacion", "HrsIniOp", "IdUsuario" };
                        var paramNames = new System.Collections.Generic.List<string> { "@t", "@hi", "@u" };
                        cmd.Parameters.AddWithValue("@t", TipoOperacion.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@hi", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@u", _userId);

                        if (ColumnExists(conn, "IdEmpresa"))
                        {
                            cols.Add("IdEmpresa");
                            paramNames.Add("@ie");
                            cmd.Parameters.AddWithValue("@ie", cliente.Id);
                        }
                        if (ColumnExists(conn, "IdAgente"))
                        {
                            cols.Add("IdAgente");
                            paramNames.Add("@ia");
                            cmd.Parameters.AddWithValue("@ia", agente.Id);
                        }

                        cmd.CommandText = $"INSERT INTO Operaciones ({string.Join(",", cols)}) VALUES ({string.Join(",", paramNames)}); SELECT SCOPE_IDENTITY();";
                        var idObj = cmd.ExecuteScalar();
                        if (idObj != null)
                        {
                            this.Tag = Convert.ToInt32(idObj);
                        }
                    }

                    RefreshGrid();
                    // Deshabilitar paso 1, habilitar paso 2
                    HoraInicioAuto.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    HoraClasiInicioAuto.Enabled = true;
                    dateTimePicker3.Enabled = true;
                    MessageBox.Show("Inicio de operación registrado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar inicio: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // Paso 2: Inicio de clasificación (dateTimePicker3 habilitado)
            if (dateTimePicker3.Enabled && this.Tag is int opId2)
            {
                try
                {
                    using (var conn = DBHelper.GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "UPDATE Operaciones SET HrsIniClaf = @hci WHERE IdOperacion = @id";
                        cmd.Parameters.AddWithValue("@hci", dateTimePicker3.Value);
                        cmd.Parameters.AddWithValue("@id", opId2);
                        cmd.ExecuteNonQuery();
                    }

                    RefreshGrid();
                    // Deshabilitar paso 2, habilitar paso 3
                    HoraClasiInicioAuto.Enabled = false;
                    dateTimePicker3.Enabled = false;
                    HoraClasiFinAuto.Enabled = true;
                    dateTimePicker4.Enabled = true;
                    MessageBox.Show("Inicio de clasificación registrado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar inicio de clasificación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // Paso 3: Fin de clasificación (dateTimePicker4 habilitado)
            if (dateTimePicker4.Enabled && this.Tag is int opId3)
            {
                try
                {
                    using (var conn = DBHelper.GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "UPDATE Operaciones SET HrsFinClaf = @hcf WHERE IdOperacion = @id";
                        cmd.Parameters.AddWithValue("@hcf", dateTimePicker4.Value);
                        cmd.Parameters.AddWithValue("@id", opId3);
                        cmd.ExecuteNonQuery();
                    }

                    RefreshGrid();
                    UpdateTiempoTotal();
                    // Deshabilitar paso 3, habilitar paso 4
                    HoraClasiFinAuto.Enabled = false;
                    dateTimePicker4.Enabled = false;
                    HoraFinAuto.Enabled = true;
                    dateTimePicker2.Enabled = true;
                    MessageBox.Show("Fin de clasificación registrado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar fin de clasificación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // Paso 4: Fin de operación (dateTimePicker2 habilitado)
            if (dateTimePicker2.Enabled && this.Tag is int finalOpId)
            {
                try
                {
                    // Verificar si ya hay nota registrada
                    var existingNota = GetOperacionNotas(finalOpId);
                    if (!string.IsNullOrEmpty(NotasTextbox.Text.Trim()) && !string.IsNullOrEmpty(existingNota))
                    {
                        MessageBox.Show("La nota ya fue registrada y no puede modificarse.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    using (var conn = DBHelper.GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "UPDATE Operaciones SET HrsFinOp = @hf" + (string.IsNullOrEmpty(NotasTextbox.Text.Trim()) || !string.IsNullOrEmpty(existingNota) ? "" : ", Notas = @n") + " WHERE IdOperacion = @id";
                        cmd.Parameters.AddWithValue("@hf", dateTimePicker2.Value);
                        if (!string.IsNullOrEmpty(NotasTextbox.Text.Trim()) && string.IsNullOrEmpty(existingNota))
                            cmd.Parameters.AddWithValue("@n", NotasTextbox.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", finalOpId);
                        cmd.ExecuteNonQuery();
                    }

                    RefreshGrid();
                    MessageBox.Show("Operación completa registrada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Reset completo del formulario para nueva operación
                    ResetFormularioParaNuevaOperacion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al finalizar operación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshGrid()
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("IdOperacion");
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Cliente");
            dt.Columns.Add("Agente");
            dt.Columns.Add("HrsIniOp");
            dt.Columns.Add("HrsFinOp");
            dt.Columns.Add("HrsIniClaf");
            dt.Columns.Add("HrsFinClaf");
            dt.Columns.Add("Notas");
            dt.Columns.Add("TipoOperacion");
            dt.Columns.Add("Tiempo Total");
            // Build SQL dynamically based on available columns
            using (var conn = DBHelper.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                bool hasIdAgenteCol = ColumnExists(conn, "IdAgente");
                bool hasIdEmpresaCol = ColumnExists(conn, "IdEmpresa");
                bool hasTiempoTotal = ColumnExists(conn, "TiempoTotal");

                var select = new System.Text.StringBuilder();
                select.Append("o.IdOperacion, u.NombreUsuario AS Usuario, ");

                if (hasIdEmpresaCol)
                {
                    select.Append("e.NombreRazonSocial AS Cliente, ");
                }
                else if (hasIdAgenteCol)
                {
                    select.Append("ee.NombreRazonSocial AS Cliente, ");
                }
                else
                {
                    select.Append("'' AS Cliente, ");
                }

                if (hasIdAgenteCol)
                    select.Append("a.NombreAgente AS Agente, ");
                else
                    select.Append("'' AS Agente, ");

                select.Append("o.HrsIniOp, o.HrsFinOp, o.HrsIniClaf, o.HrsFinClaf, o.Notas, o.TipoOperacion");
                if (hasTiempoTotal)
                    select.Append(", o.TiempoTotal");
                else
                    select.Append(", DATEDIFF(MINUTE, o.HrsIniOp, o.HrsFinOp) AS TiempoTotal");

                var sql = new System.Text.StringBuilder();
                sql.Append("SELECT ").Append(select.ToString()).Append(" FROM Operaciones o LEFT JOIN Usuarios u ON o.IdUsuario = u.IdUsuario");
                if (hasIdAgenteCol)
                    sql.Append(" LEFT JOIN Agentes a ON o.IdAgente = a.IdAgente");
                if (hasIdEmpresaCol)
                    sql.Append(" LEFT JOIN Empresas e ON o.IdEmpresa = e.IdEmpresa");
                else if (hasIdAgenteCol)
                    sql.Append(" LEFT JOIN Empresas ee ON a.IdEmpresa = ee.IdEmpresa");

                cmd.CommandText = sql.ToString();

                var da = new System.Data.SqlClient.SqlDataAdapter((System.Data.SqlClient.SqlCommand)cmd);
                da.Fill(dt);
            }

            GridOperaciones.DataSource = dt;
            GridOperaciones.ClearSelection();
        }

        private int GetSelectedOperationIdFromGrid()
        {
            try
            {
                if (GridOperaciones.SelectedRows.Count > 0)
                {
                    var val = GridOperaciones.SelectedRows[0].Cells[0].Value;
                    if (val != null && int.TryParse(val.ToString(), out int id)) return id;
                }
            }
            catch { }
            return -1;
        }

        private void GridOperaciones_SelectionChanged(object sender, EventArgs e)
        {
            var id = GetSelectedOperationIdFromGrid();
            if (id > 0)
            {
                // set Tag to selected id so subsequent button clicks update that operation
                this.Tag = id;
                // optionally load values into pickers for review
                try
                {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SELECT HrsIniOp, HrsFinOp, HrsIniClaf, HrsFinClaf, Notas, IdEmpresa, IdAgente, TipoOperacion FROM Operaciones WHERE IdOperacion = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            bool hasIniOp = !rdr.IsDBNull(0);
                            bool hasFinOp = !rdr.IsDBNull(1);
                            bool hasIniClaf = !rdr.IsDBNull(2);
                            bool hasFinClaf = !rdr.IsDBNull(3);

                            DateTime iniOp = DateTime.MinValue;
                            DateTime finOp = DateTime.MinValue;
                            if (hasIniOp) { iniOp = rdr.GetDateTime(0); dateTimePicker1.Value = iniOp; }
                            if (hasFinOp) { finOp = rdr.GetDateTime(1); dateTimePicker2.Value = finOp; }
                            if (hasIniClaf) dateTimePicker3.Value = rdr.GetDateTime(2);
                            if (hasFinClaf) dateTimePicker4.Value = rdr.GetDateTime(3);
                            NotasTextbox.Text = rdr.IsDBNull(4) ? "" : rdr.GetString(4);

                            // TipoOperacion
                            if (!rdr.IsDBNull(7))
                            {
                                var tipo = rdr.GetString(7);
                                for (int k = 0; k < TipoOperacion.Items.Count; k++)
                                {
                                    if (TipoOperacion.Items[k].ToString() == tipo)
                                    {
                                        TipoOperacion.SelectedIndex = k;
                                        break;
                                    }
                                }
                            }

                            // compute Tiempo Total
                            if (hasIniOp && hasFinOp)
                            {
                                var ts = finOp - iniOp;
                                TimpTotal.Text = string.Format("{0} horas {1} minutos", (int)ts.TotalHours, ts.Minutes);
                            }
                            else if (hasIniOp && !hasFinOp)
                            {
                                var ts = DateTime.Now - iniOp;
                                TimpTotal.Text = string.Format("{0} horas {1} minutos (en curso)", (int)ts.TotalHours, ts.Minutes);
                            }
                            else
                            {
                                TimpTotal.Text = string.Empty;
                            }

                            // Resolve IdEmpresa and IdAgente. If IdEmpresa is null but IdAgente present, lookup agent's company
                            int? idEmp = null;
                            int? idAg = null;
                            if (!rdr.IsDBNull(5)) idEmp = rdr.GetInt32(5);
                            if (!rdr.IsDBNull(6)) idAg = rdr.GetInt32(6);

                            // do not infer empresa from agente; keep values as stored in the record

                            // set cliente selection
                            if (idEmp.HasValue)
                            {
                                for (int i = 0; i < ClienteCmb.Items.Count; i++)
                                {
                                    if (ClienteCmb.Items[i] is ComboItem ci && ci.Id == idEmp.Value)
                                    {
                                        ClienteCmb.SelectedIndex = i;
                                        break;
                                    }
                                }
                            }

                            // load agents for selected company and set agent
                            if (ClienteCmb.SelectedItem is ComboItem sel)
                            {
                                // keep full agent list; selection will be set below if present
                                LoadAgentes();
                                if (idAg.HasValue)
                                {
                                    for (int i = 0; i < AgenteCmb.Items.Count; i++)
                                    {
                                        if (AgenteCmb.Items[i] is ComboItem ai && ai.Id == idAg.Value)
                                        {
                                            AgenteCmb.SelectedIndex = i;
                                            break;
                                        }
                                    }
                                }
                            }

                            // Configure which button should be enabled based on which timestamp is pending
                            ConfigureButtonsForOperation(hasIniOp, hasIniClaf, hasFinClaf, hasFinOp);
                        }
                    }
                }
                }
                catch { }
            }
            else
            {
                // no selection -> reset
                this.Tag = null;
                SetInitialEnabledState();
            }
        }

        private void ConfigureButtonsForOperation(bool hasIniOp, bool hasIniClaf, bool hasFinClaf, bool hasFinOp)
        {
            // Disable all first
            HoraInicioAuto.Enabled = false;
            dateTimePicker1.Enabled = false;
            HoraClasiInicioAuto.Enabled = false;
            dateTimePicker3.Enabled = false;
            HoraClasiFinAuto.Enabled = false;
            dateTimePicker4.Enabled = false;
            HoraFinAuto.Enabled = false;
            dateTimePicker2.Enabled = false;

            // Determine next pending in sequence: IniOp -> IniClaf -> FinClaf -> FinOp
            if (!hasIniOp)
            {
                HoraInicioAuto.Enabled = true;
                dateTimePicker1.Enabled = true;
            }
            else if (hasIniOp && !hasIniClaf)
            {
                HoraClasiInicioAuto.Enabled = true;
                dateTimePicker3.Enabled = true;
            }
            else if (hasIniClaf && !hasFinClaf)
            {
                HoraClasiFinAuto.Enabled = true;
                dateTimePicker4.Enabled = true;
            }
            else if (hasFinClaf && !hasFinOp)
            {
                HoraFinAuto.Enabled = true;
                dateTimePicker2.Enabled = true;
            }
            else
            {
                // all present; nothing to enable
            }
        }

        // Simple helper for combobox items
        private class ComboItem
        {
            public int Id { get; }
            public string Text { get; }
            public ComboItem(int id, string text) { Id = id; Text = text; }
            public override string ToString() => Text;
        }

        private void UpdateOperacionField(int idOperacion, string fieldName, object value)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = $"IF COL_LENGTH('Operaciones', '{fieldName}') IS NOT NULL BEGIN UPDATE Operaciones SET {fieldName} = @val WHERE IdOperacion = @id END";
                    cmd.Parameters.AddWithValue("@val", value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", idOperacion);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private string GetOperacionNotas(int idOperacion)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SELECT Notas FROM Operaciones WHERE IdOperacion = @id";
                    cmd.Parameters.AddWithValue("@id", idOperacion);
                    var obj = cmd.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value) return obj.ToString();
                }
            }
            catch { }
            return null;
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void Editarbtn_Click(object sender, EventArgs e)
        {
            // Verificar que haya una operación seleccionada
            if (!(this.Tag is int opId))
            {
                MessageBox.Show("Debe seleccionar una operación del grid para editar.", "Advertencia", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar restricciones de edición
            var validacion = ValidarPermisosEdicion(opId, _userId);
            if (!validacion.Item1)
            {
                MessageBox.Show(validacion.Item2, "Restricción de Edición", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mostrar el diálogo para seleccionar campos a editar
            using (var editarForm = new EditarCamposForm())
            {
                if (editarForm.ShowDialog(this) == DialogResult.OK)
                {
                    // Habilitar solo los campos seleccionados para edición
                    ConfigurarCamposParaEdicion(
                        editarForm.EditarCliente,
                        editarForm.EditarAgente,
                        editarForm.EditarTipoOperacion,
                        editarForm.EditarTiempoInicio,
                        editarForm.EditarTiempoInicioClasificacion,
                        editarForm.EditarTiempoFinClasificacion,
                        editarForm.EditarTiempoFin,
                        editarForm.EditarNotas
                    );

                    MessageBox.Show("Ahora puede editar los campos seleccionados. Presione 'Guardar Cambios' cuando termine.", 
                        "Modo Edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private System.Tuple<bool, string> ValidarPermisosEdicion(int idOperacion, int idUsuario)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();

                    // Verificar si existe la tabla HistorialEdiciones
                    cmd.CommandText = "IF OBJECT_ID('HistorialEdiciones', 'U') IS NULL SELECT 0 ELSE SELECT 1";
                    var tablaExiste = (int)cmd.ExecuteScalar();

                    if (tablaExiste == 0)
                    {
                        // Si la tabla no existe, permitir edición (primera vez)
                        return System.Tuple.Create(true, "");
                    }

                    // 1. Verificar cantidad de ediciones (máximo 5)
                    cmd.CommandText = @"
                        SELECT COUNT(*) 
                        FROM HistorialEdiciones 
                        WHERE IdOperacion = @idOp";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@idOp", idOperacion);

                    int totalEdiciones = (int)cmd.ExecuteScalar();

                    if (totalEdiciones >= 5)
                    {
                        return System.Tuple.Create(false, 
                            "Esta operación ha alcanzado el límite máximo de 5 ediciones.");
                    }

                    // 2. Verificar última fecha de edición (debe haber pasado 24 horas)
                    cmd.CommandText = @"
                        SELECT TOP 1 FechaEdicion 
                        FROM HistorialEdiciones 
                        WHERE IdOperacion = @idOp 
                        ORDER BY FechaEdicion DESC";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@idOp", idOperacion);

                    var ultimaEdicion = cmd.ExecuteScalar();

                    if (ultimaEdicion != null && ultimaEdicion != DBNull.Value)
                    {
                        DateTime fechaUltimaEdicion = Convert.ToDateTime(ultimaEdicion);
                        TimeSpan tiempoTranscurrido = DateTime.Now - fechaUltimaEdicion;

                        if (tiempoTranscurrido.TotalHours < 24)
                        {
                            double horasRestantes = 24 - tiempoTranscurrido.TotalHours;
                            int horas = (int)horasRestantes;
                            int minutos = (int)((horasRestantes - horas) * 60);

                            return System.Tuple.Create(false, 
                                $"Debe esperar {horas} horas y {minutos} minutos desde la última edición.\n" +
                                $"Última edición: {fechaUltimaEdicion:dd/MM/yyyy HH:mm}\n" +
                                $"Ediciones realizadas: {totalEdiciones}/5");
                        }
                    }

                    // Si pasa todas las validaciones
                    return System.Tuple.Create(true, "");
                }
            }
            catch (Exception ex)
            {
                return System.Tuple.Create(false, "Error al validar permisos de edición: " + ex.Message);
            }
        }

        private void ConfigurarCamposParaEdicion(bool cliente, bool agente, bool tipoOp, 
            bool tiempoInicio, bool tiempoInicioClasif, bool tiempoFinClasif, bool tiempoFin, bool notas)
        {
            // Deshabilitar todos primero
            ClienteCmb.Enabled = false;
            AgenteCmb.Enabled = false;
            TipoOperacion.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker3.Enabled = false;
            dateTimePicker4.Enabled = false;
            dateTimePicker2.Enabled = false;
            NotasTextbox.Enabled = false;

            // Deshabilitar botones automáticos durante edición
            HoraInicioAuto.Enabled = false;
            HoraClasiInicioAuto.Enabled = false;
            HoraClasiFinAuto.Enabled = false;
            HoraFinAuto.Enabled = false;

            // Deshabilitar botones de flujo normal
            Subirbtn.Enabled = false;
            Borrarbtn.Enabled = false;

            // Mostrar botón Guardar Cambios
            GuardarCambiosbtn.Visible = true;

            // Habilitar solo los campos seleccionados
            if (cliente) ClienteCmb.Enabled = true;
            if (agente) AgenteCmb.Enabled = true;
            if (tipoOp) TipoOperacion.Enabled = true;
            if (tiempoInicio) dateTimePicker1.Enabled = true;
            if (tiempoInicioClasif) dateTimePicker3.Enabled = true;
            if (tiempoFinClasif) dateTimePicker4.Enabled = true;
            if (tiempoFin) dateTimePicker2.Enabled = true;
            if (notas) NotasTextbox.Enabled = true;
        }

        private void GuardarCambiosbtn_Click(object sender, EventArgs e)
        {
            if (!(this.Tag is int opId))
            {
                MessageBox.Show("No hay operación seleccionada para guardar.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();

                    // Actualizar campos habilitados
                    if (ClienteCmb.Enabled && ClienteCmb.SelectedItem is ComboItem cli)
                    {
                        UpdateOperacionField(opId, "IdEmpresa", cli.Id);
                    }

                    if (AgenteCmb.Enabled && AgenteCmb.SelectedItem is ComboItem agt)
                    {
                        UpdateOperacionField(opId, "IdAgente", agt.Id);
                    }

                    if (TipoOperacion.Enabled && TipoOperacion.SelectedIndex >= 0)
                    {
                        UpdateOperacionField(opId, "TipoOperacion", TipoOperacion.SelectedItem.ToString());
                    }

                    if (dateTimePicker1.Enabled)
                    {
                        UpdateOperacionField(opId, "HrsIniOp", dateTimePicker1.Value);
                    }

                    if (dateTimePicker3.Enabled)
                    {
                        UpdateOperacionField(opId, "HrsIniClaf", dateTimePicker3.Value);
                    }

                    if (dateTimePicker4.Enabled)
                    {
                        UpdateOperacionField(opId, "HrsFinClaf", dateTimePicker4.Value);
                    }

                    if (dateTimePicker2.Enabled)
                    {
                        UpdateOperacionField(opId, "HrsFinOp", dateTimePicker2.Value);
                    }

                    if (NotasTextbox.Enabled)
                    {
                        UpdateOperacionField(opId, "Notas", NotasTextbox.Text.Trim());
                    }

                    // Registrar la edición en el historial
                    RegistrarEdicionEnHistorial(opId, _userId);
                }

                RefreshGrid();
                MessageBox.Show("Cambios guardados correctamente.", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Resetear al estado normal
                ResetFormularioParaNuevaOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cambios: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistrarEdicionEnHistorial(int idOperacion, int idUsuario)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();

                    // Verificar si la tabla existe
                    cmd.CommandText = "IF OBJECT_ID('HistorialEdiciones', 'U') IS NULL SELECT 0 ELSE SELECT 1";
                    var tablaExiste = (int)cmd.ExecuteScalar();

                    if (tablaExiste == 0)
                    {
                        // Crear la tabla si no existe
                        cmd.CommandText = @"
                            CREATE TABLE HistorialEdiciones (
                                IdHistorial INT IDENTITY(1,1) PRIMARY KEY,
                                IdOperacion INT NOT NULL,
                                IdUsuario INT NOT NULL,
                                FechaEdicion DATETIME NOT NULL DEFAULT GETDATE()
                            )";
                        cmd.ExecuteNonQuery();
                    }

                    // Insertar registro de edición
                    cmd.CommandText = @"
                        INSERT INTO HistorialEdiciones (IdOperacion, IdUsuario, FechaEdicion)
                        VALUES (@idOp, @idUser, GETDATE())";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@idOp", idOperacion);
                    cmd.Parameters.AddWithValue("@idUser", idUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Log error pero no interrumpir el flujo
                System.Diagnostics.Debug.WriteLine("Error al registrar historial de edición: " + ex.Message);
            }
        }
    }
}
