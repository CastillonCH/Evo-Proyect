USE [restaurante];
GO

IF COL_LENGTH('dbo.Abastecimiento', 'ID_Proveedor') IS NULL
BEGIN
    ALTER TABLE dbo.Abastecimiento
        ADD ID_Proveedor VARCHAR(20) NULL;
END
GO

IF COL_LENGTH('dbo.Abastecimiento', 'Estado') IS NULL
BEGIN
    ALTER TABLE dbo.Abastecimiento
        ADD Estado VARCHAR(20) NOT NULL
            CONSTRAINT DF_Abastecimiento_Estado DEFAULT ('Recibida');
END
GO

UPDATE dbo.Abastecimiento
SET Estado = 'Recibida'
WHERE Estado IS NULL OR LTRIM(RTRIM(Estado)) = '';
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_Abastecimiento_Proveedor'
      AND parent_object_id = OBJECT_ID('dbo.Abastecimiento')
)
BEGIN
    ALTER TABLE dbo.Abastecimiento WITH NOCHECK
        ADD CONSTRAINT FK_Abastecimiento_Proveedor
            FOREIGN KEY (ID_Proveedor) REFERENCES dbo.Proveedor(ID_Proveedor);
END
GO
