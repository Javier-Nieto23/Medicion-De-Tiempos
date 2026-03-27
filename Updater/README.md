Updater
=======

Pequeño proyecto `updater.exe` para descargar un ZIP desde una URL y reemplazar una carpeta de instalación.

Uso sugerido desde la aplicación principal:
1) Detectar nueva versión (por ejemplo consultando `https://.../version.json`).
2) Descargar asset URL y ejecutar `updater.exe <url> <installPath> --restart MyApp.exe`.

Notas:
- Requiere permisos para escribir en la carpeta de instalación. Si la app está en `Program Files`, el `updater.exe` debe ejecutarse elevado (como administrador).
- Este ejemplo es minimal y no hace validación de integridad ni firma. Recomiendo añadir checksum (SHA256) y validación.
- Publicar el ZIP en GitHub Releases y usar el enlace directo del asset como `url`.
