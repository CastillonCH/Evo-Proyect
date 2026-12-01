USE [restaurante];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('[dbo].[Merma]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Merma] (
        [ID_Merma]     [varchar](20)   NOT NULL,
        [Fecha_Merma]  [datetime]      NOT NULL DEFAULT (GETDATE()),
        [ID_Sede]      [varchar](20)   NOT NULL,
        [ID_Insumo]    [varchar](20)   NOT NULL,
        [Cantidad]     [decimal](10, 3) NOT NULL,
        [Motivo]       [varchar](50)   NOT NULL,
        [Comentario]   [varchar](200)  NULL,
        [ID_Usuario]   [int]           NULL,
        CONSTRAINT [PK_Merma] PRIMARY KEY CLUSTERED ([ID_Merma] ASC),
        CONSTRAINT [FK_Merma_Sede] FOREIGN KEY ([ID_Sede]) REFERENCES [dbo].[Sede] ([ID_Sede]),
        CONSTRAINT [FK_Merma_Insumo] FOREIGN KEY ([ID_Insumo]) REFERENCES [dbo].[Insumo] ([ID_Insumo]),
        CONSTRAINT [FK_Merma_Usuario] FOREIGN KEY ([ID_Usuario]) REFERENCES [dbo].[Usuario] ([ID_Usuario]),
        CONSTRAINT [CK_Merma_Cantidad] CHECK ([Cantidad] > 0)
    );
END
GO

-- Procedimiento para registrar una merma y descontar stock en Inventario de forma atómica
IF OBJECT_ID('[dbo].[usp_Registrar_Merma]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_Registrar_Merma];
GO

CREATE PROCEDURE [dbo].[usp_Registrar_Merma]
    @ID_Sede     varchar(20),
    @ID_Insumo   varchar(20),
    @Cantidad    decimal(10, 3),
    @Motivo      varchar(50),
    @Comentario  varchar(200) = NULL,
    @ID_Usuario  int = NULL,
    @Nuevo_ID    varchar(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Cantidad IS NULL OR @Cantidad <= 0
    BEGIN
        RAISERROR('La cantidad de merma debe ser mayor a cero.', 16, 1);
        RETURN;
    END

    BEGIN TRAN;

    DECLARE @Stock_Actual decimal(10, 3);
    SELECT @Stock_Actual = [Cant_Total]
    FROM [dbo].[Inventario] WITH (UPDLOCK, ROWLOCK)
    WHERE [ID_Sede] = @ID_Sede AND [ID_Insumo] = @ID_Insumo;

    IF @Stock_Actual IS NULL
    BEGIN
        ROLLBACK TRAN;
        RAISERROR('No existe registro de inventario para el insumo en la sede indicada.', 16, 1);
        RETURN;
    END

    IF @Stock_Actual < @Cantidad
    BEGIN
        ROLLBACK TRAN;
        RAISERROR('La cantidad de merma supera el stock disponible en la sede.', 16, 1);
        RETURN;
    END

    DECLARE @Siguiente int;
    SELECT @Siguiente = ISNULL(MAX(CAST(SUBSTRING([ID_Merma], 3, 18) AS int)), 0) + 1
    FROM [dbo].[Merma] WITH (TABLOCKX)
    WHERE [ID_Merma] LIKE 'MR%';

    SET @Nuevo_ID = 'MR' + RIGHT('00000' + CAST(@Siguiente AS varchar(10)), 5);

    INSERT INTO [dbo].[Merma] (
        [ID_Merma], [Fecha_Merma], [ID_Sede], [ID_Insumo], [Cantidad], [Motivo], [Comentario], [ID_Usuario]
    )
    VALUES (
        @Nuevo_ID, GETDATE(), @ID_Sede, @ID_Insumo, @Cantidad, @Motivo, @Comentario, @ID_Usuario
    );

    UPDATE [dbo].[Inventario]
    SET [Cant_Total] = ISNULL([Cant_Total], 0) - @Cantidad
    WHERE [ID_Sede] = @ID_Sede AND [ID_Insumo] = @ID_Insumo;

    COMMIT TRAN;
END
GO

-- Procedimiento para consultar el historial de mermas
IF OBJECT_ID('[dbo].[usp_Listar_Mermas]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_Listar_Mermas];
GO

CREATE PROCEDURE [dbo].[usp_Listar_Mermas]
    @ID_Sede varchar(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.[ID_Merma],
        m.[Fecha_Merma],
        m.[ID_Sede],
        s.[Nom_Sede],
        m.[ID_Insumo],
        i.[Nombre] AS [Nom_Insumo],
        ISNULL(u.[Nom_Unidad_Medida], i.[ID_Unidad_Medida]) AS [Unidad],
        m.[Cantidad],
        m.[Motivo],
        m.[Comentario],
        m.[ID_Usuario]
    FROM [dbo].[Merma] m
    INNER JOIN [dbo].[Sede] s ON m.[ID_Sede] = s.[ID_Sede]
    INNER JOIN [dbo].[Insumo] i ON m.[ID_Insumo] = i.[ID_Insumo]
    LEFT JOIN [dbo].[Unidad_Medida] u ON i.[ID_Unidad_Medida] = u.[ID_Unidad_Medida]
    WHERE (@ID_Sede IS NULL OR @ID_Sede = '' OR m.[ID_Sede] = @ID_Sede)
    ORDER BY m.[Fecha_Merma] DESC, m.[ID_Merma] DESC;
END
GO