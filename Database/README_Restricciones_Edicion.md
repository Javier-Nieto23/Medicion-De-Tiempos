# Restricciones de Edición de Operaciones

## Descripción

Se han implementado restricciones de seguridad para controlar las ediciones de operaciones en el sistema.

## Reglas de Edición

### 1. Límite de Ediciones por Operación
- **Máximo:** 5 ediciones por operación
- Una vez alcanzado este límite, no se podrá editar más esa operación

### 2. Tiempo de Espera entre Ediciones
- **Espera requerida:** 24 horas
- Después de realizar una edición, debe esperar 24 horas para poder editar nuevamente la misma operación
- El sistema mostrará exactamente cuántas horas y minutos faltan

### 3. Persistencia de Restricciones
- Las restricciones se mantienen incluso si:
  - El usuario cierra sesión
  - Se cierra la aplicación
  - Se reinicia el servidor
- Los datos se almacenan en la tabla `HistorialEdiciones` en la base de datos

## Mensajes del Sistema

### Límite de Ediciones Alcanzado
```
Esta operación ha alcanzado el límite máximo de 5 ediciones.
```

### Tiempo de Espera No Cumplido
```
Debe esperar X horas y Y minutos desde la última edición.
Última edición: DD/MM/YYYY HH:mm
Ediciones realizadas: N/5
```

## Instalación de la Base de Datos

### Opción 1: Ejecución Automática
La tabla `HistorialEdiciones` se crea automáticamente la primera vez que se intenta guardar una edición.

### Opción 2: Ejecución Manual (Recomendado)
1. Abrir **SQL Server Management Studio**
2. Conectarse a la base de datos `MedidorTiempos`
3. Abrir el archivo `Database/CreateHistorialEdiciones.sql`
4. Ejecutar el script (F5)
5. Verificar que la tabla se creó correctamente:
   ```sql
   SELECT * FROM HistorialEdiciones
   ```

## Estructura de la Tabla HistorialEdiciones

| Campo        | Tipo         | Descripción                           |
|--------------|--------------|---------------------------------------|
| IdHistorial  | INT (PK)     | Identificador único del registro      |
| IdOperacion  | INT (FK)     | ID de la operación editada            |
| IdUsuario    | INT (FK)     | ID del usuario que realizó la edición |
| FechaEdicion | DATETIME     | Fecha y hora de la edición            |

## Flujo de Trabajo

1. Usuario selecciona una operación del grid
2. Hace clic en el botón **"Editar"**
3. El sistema valida:
   - ✅ Que no se hayan realizado 5 ediciones
   - ✅ Que hayan pasado 24 horas desde la última edición
4. Si pasa las validaciones:
   - Se muestra el diálogo para seleccionar campos a editar
   - Usuario edita los campos
   - Hace clic en **"Guardar Cambios"**
   - Se registra la edición en `HistorialEdiciones`
5. Si NO pasa las validaciones:
   - Se muestra mensaje con la restricción específica
   - No se permite editar

## Consultas Útiles para Administradores

### Ver historial de ediciones de una operación
```sql
SELECT 
    h.IdHistorial,
    h.IdOperacion,
    u.NombreUsuario,
    h.FechaEdicion
FROM HistorialEdiciones h
INNER JOIN Usuarios u ON h.IdUsuario = u.IdUsuario
WHERE h.IdOperacion = @IdOperacion
ORDER BY h.FechaEdicion DESC
```

### Ver operaciones con más ediciones
```sql
SELECT 
    IdOperacion,
    COUNT(*) AS TotalEdiciones
FROM HistorialEdiciones
GROUP BY IdOperacion
ORDER BY TotalEdiciones DESC
```

### Resetear contador de ediciones (SOLO ADMINISTRADOR)
```sql
-- ADVERTENCIA: Solo usar en casos excepcionales
DELETE FROM HistorialEdiciones 
WHERE IdOperacion = @IdOperacion
```

## Notas Técnicas

- Las validaciones se realizan en el método `ValidarPermisosEdicion()`
- El registro se guarda en `RegistrarEdicionEnHistorial()`
- El sistema usa `Tuple<bool, string>` para retornar el estado y mensaje de validación
- La tabla se crea automáticamente si no existe en el primer intento de edición
