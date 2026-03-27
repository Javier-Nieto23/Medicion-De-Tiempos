-- Script SQL para crear tabla de Historial de Ediciones
-- Ejecutar este script en SQL Server Management Studio

USE MedidorTiempos
GO

-- Crear tabla para rastrear ediciones
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'HistorialEdiciones')
BEGIN
    CREATE TABLE HistorialEdiciones (
        IdHistorial INT IDENTITY(1,1) PRIMARY KEY,
        IdOperacion INT NOT NULL,
        IdUsuario INT NOT NULL,
        FechaEdicion DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_HistorialEdiciones_Operaciones FOREIGN KEY (IdOperacion) 
            REFERENCES Operaciones(IdOperacion),
        CONSTRAINT FK_HistorialEdiciones_Usuarios FOREIGN KEY (IdUsuario) 
            REFERENCES Usuarios(IdUsuario)
    )
    
    PRINT 'Tabla HistorialEdiciones creada correctamente.'
END
ELSE
BEGIN
    PRINT 'La tabla HistorialEdiciones ya existe.'
END
GO

-- Crear índices para mejorar el rendimiento
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_HistorialEdiciones_IdOperacion')
BEGIN
    CREATE INDEX IX_HistorialEdiciones_IdOperacion ON HistorialEdiciones(IdOperacion)
    PRINT 'Índice IX_HistorialEdiciones_IdOperacion creado.'
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_HistorialEdiciones_FechaEdicion')
BEGIN
    CREATE INDEX IX_HistorialEdiciones_FechaEdicion ON HistorialEdiciones(FechaEdicion)
    PRINT 'Índice IX_HistorialEdiciones_FechaEdicion creado.'
END
GO

PRINT 'Script completado exitosamente.'
