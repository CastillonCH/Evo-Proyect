USE [restaurante];
GO

-- 1. Agregar ID_Proveedor, Estado, Fecha_Recepcion y Comentario a Abastecimiento
IF COL_LENGTH('dbo.Abastecimiento', 'ID_Proveedor') IS NULL
BEGIN
    ALTER TABLE dbo.Abastecimiento ADD ID_Proveedor VARCHAR(20) NULL;
    ALTER TABLE dbo.Abastecimiento
        ADD CONSTRAINT FK_Abastecimiento_Proveedor
        FOREIGN KEY (ID_Proveedor) REFERENCES dbo.Proveedor(ID_Proveedor);
END
GO

IF COL_LENGTH('dbo.Abastecimiento', 'Estado') IS NULL
BEGIN
    ALTER TABLE dbo.Abastecimiento
        ADD Estado VARCHAR(20) NOT NULL
        CONSTRAINT DF_Abastecimiento_Estado DEFAULT 'Pendiente';
END
GO

IF COL_LENGTH('dbo.Abastecimiento', 'Fecha_Recepcion') IS NULL
BEGIN
    ALTER TABLE dbo.Abastecimiento ADD Fecha_Recepcion DATETIME NULL;
END
GO

IF COL_LENGTH('dbo.Abastecimiento', 'Comentario') IS NULL
BEGIN
    ALTER TABLE dbo.Abastecimiento ADD Comentario VARCHAR(200) NULL;
END
GO

-- 2. Regularizar abastecimientos históricos (ya sumados al inventario anteriormente)
UPDATE a
SET a.Estado = 'Recibida',
    a.Fecha_Recepcion = a.Fecha_Abastecimiento,
    a.ID_Proveedor = COALESCE(a.ID_Proveedor, (
        SELECT TOP 1 d.ID_Proveedor
        FROM dbo.Detalle_Abastecimiento d
        WHERE d.ID_Abastecimiento = a.ID_Abastecimiento
    ))
FROM dbo.Abastecimiento a
WHERE a.Fecha_Recepcion IS NULL
  AND a.Estado = 'Pendiente'
  AND EXISTS (
      SELECT 1 FROM dbo.Detalle_Abastecimiento d
      WHERE d.ID_Abastecimiento = a.ID_Abastecimiento
  );
GO

-- 3. Procedimiento transaccional: marcar orden como Recibida y subir el stock automáticamente
CREATE OR ALTER PROCEDURE dbo.sp_RecibirOrdenCompra
    @ID_Abastecimiento VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @ID_Sede VARCHAR(20);

        SELECT @ID_Sede = ID_Sede
        FROM dbo.Abastecimiento WITH (UPDLOCK, HOLDLOCK)
        WHERE ID_Abastecimiento = @ID_Abastecimiento
          AND Estado = 'Pendiente';

        IF @ID_Sede IS NULL
        BEGIN
            RAISERROR('La orden de compra no existe o ya fue procesada.', 16, 1);
            ROLLBACK TRAN;
            RETURN;
        END

        UPDATE dbo.Abastecimiento
        SET Estado = 'Recibida',
            Fecha_Recepcion = GETDATE()
        WHERE ID_Abastecimiento = @ID_Abastecimiento;

        -- Sumar stock a los insumos que ya existen en Inventario para esa sede
        UPDATE inv
        SET inv.Cant_Total = ISNULL(inv.Cant_Total, 0) + d.Cantidad
        FROM dbo.Inventario inv
        INNER JOIN dbo.Detalle_Abastecimiento d
            ON inv.ID_Insumo = d.ID_Insumo
        WHERE inv.ID_Sede = @ID_Sede
          AND d.ID_Abastecimiento = @ID_Abastecimiento;

        -- Si algún insumo no existía aún en Inventario para esa sede, crear la fila
        INSERT INTO dbo.Inventario (ID_Sede, ID_Insumo, Cant_Total, Stock_Minimo)
        SELECT @ID_Sede, d.ID_Insumo, d.Cantidad, 20
        FROM dbo.Detalle_Abastecimiento d
        WHERE d.ID_Abastecimiento = @ID_Abastecimiento
          AND NOT EXISTS (
              SELECT 1 FROM dbo.Inventario inv
              WHERE inv.ID_Sede = @ID_Sede AND inv.ID_Insumo = d.ID_Insumo
          );

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO
