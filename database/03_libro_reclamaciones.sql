/* =====================================================================
   SPYC:I – Libro de Reclamaciones (pantalla de David Castillon)
   Ejecutar DESPUÉS de 02_cambios_spyci.sql. Es idempotente: se puede
   correr varias veces sin error y no borra datos existentes.

   Usa la tabla Queja que ya existía (ID_Queja, ID_Detalle_Venta,
   Comentario, Fec_Queja) y le agrega lo que exige una hoja de reclamación:
   la venta, el tipo, los datos del consumidor, su pedido y la respuesta.
   ===================================================================== */
USE [restaurante];
GO
SET NOCOUNT ON;
GO

-- Venta reclamada (el comprobante). ID_Detalle_Venta queda opcional: solo
-- se llena cuando el reclamo es sobre un producto de la compra.
IF COL_LENGTH('dbo.Queja', 'ID_Venta') IS NULL
    ALTER TABLE dbo.Queja ADD ID_Venta VARCHAR(20) NULL
        CONSTRAINT FK_Queja_Venta FOREIGN KEY REFERENCES dbo.Venta (ID_Venta);
GO

-- Reclamo: disconformidad con el producto o servicio.
-- Queja: malestar con la atención, no relacionado con el producto.
IF COL_LENGTH('dbo.Queja', 'Tipo') IS NULL
    ALTER TABLE dbo.Queja ADD Tipo VARCHAR(10) NOT NULL
        CONSTRAINT DF_Queja_Tipo DEFAULT ('Reclamo') WITH VALUES;
GO
IF OBJECT_ID('dbo.CK_Queja_Tipo', 'C') IS NULL
    ALTER TABLE dbo.Queja ADD CONSTRAINT CK_Queja_Tipo CHECK (Tipo IN ('Reclamo', 'Queja'));
GO

-- Datos del consumidor: muchas ventas son a "Cliente varios", por eso se
-- guardan en la hoja y no dependen de la tabla Cliente
IF COL_LENGTH('dbo.Queja', 'Nom_Consumidor') IS NULL
    ALTER TABLE dbo.Queja ADD Nom_Consumidor VARCHAR(100) NULL;
GO
IF COL_LENGTH('dbo.Queja', 'Doc_Consumidor') IS NULL
    ALTER TABLE dbo.Queja ADD Doc_Consumidor VARCHAR(12) NULL;
GO
IF COL_LENGTH('dbo.Queja', 'Contacto_Consumidor') IS NULL
    ALTER TABLE dbo.Queja ADD Contacto_Consumidor VARCHAR(100) NULL;
GO

-- Detalle más largo y lo que el consumidor pide como solución
IF COL_LENGTH('dbo.Queja', 'Comentario') < 500
    ALTER TABLE dbo.Queja ALTER COLUMN Comentario VARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.Queja', 'Pedido_Consumidor') IS NULL
    ALTER TABLE dbo.Queja ADD Pedido_Consumidor VARCHAR(250) NULL;
GO

-- Atención: Pendiente → Atendido, con la respuesta y su fecha
IF COL_LENGTH('dbo.Queja', 'Estado') IS NULL
    ALTER TABLE dbo.Queja ADD Estado VARCHAR(10) NOT NULL
        CONSTRAINT DF_Queja_Estado DEFAULT ('Pendiente') WITH VALUES;
GO
IF OBJECT_ID('dbo.CK_Queja_Estado', 'C') IS NULL
    ALTER TABLE dbo.Queja ADD CONSTRAINT CK_Queja_Estado CHECK (Estado IN ('Pendiente', 'Atendido'));
GO
IF COL_LENGTH('dbo.Queja', 'Respuesta') IS NULL
    ALTER TABLE dbo.Queja ADD Respuesta VARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.Queja', 'Fec_Respuesta') IS NULL
    ALTER TABLE dbo.Queja ADD Fec_Respuesta DATETIME NULL;
GO

IF OBJECT_ID('dbo.DF_Queja_Fec_Queja', 'D') IS NULL
    ALTER TABLE dbo.Queja ADD CONSTRAINT DF_Queja_Fec_Queja DEFAULT (GETDATE()) FOR Fec_Queja;
GO
