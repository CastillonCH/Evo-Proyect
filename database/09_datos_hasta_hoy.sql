/* =====================================================================
   SPYC:I - Datos de operación desde el 16/12/2024 hasta la fecha actual
   La base original no tiene movimientos entre dic-2024 y oct-2026.
   Este script completa ese periodo con ventas, turnos de caja, reclamos,
   órdenes de compra y mermas coherentes entre sí.
   Ejecutar DESPUÉS de 03, 04, 07 y 08.
   Es idempotente: si el periodo ya tiene ventas no inserta nada.
   Usa una semilla fija, así todos obtienen los mismos datos.
   El stock actual de Inventario no se modifica.
   ===================================================================== */
USE [restaurante];
GO
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

IF EXISTS (SELECT 1 FROM dbo.Venta WHERE Fec_Venta >= '2025-01-01' AND Fec_Venta < '2026-10-01')
BEGIN
    PRINT 'El periodo ya tiene datos: no se insertó nada.';
    RETURN;
END

DECLARE @semilla FLOAT = RAND(20261201);
DECLARE @inicio DATE = '2024-12-16';
DECLARE @ahora DATETIME = GETDATE();
DECLARE @hoy DATE = CAST(GETDATE() AS DATE);

-- Correlativos actuales (se sigue la numeración existente)
DECLARE @nP INT  = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Pedido, 2, 10) AS INT)), 0) FROM dbo.Pedido WHERE ID_Pedido LIKE 'P%');
DECLARE @nDP INT = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Detalle_Pedido, 3, 10) AS INT)), 0) FROM dbo.Detalle_Pedido WHERE ID_Detalle_Pedido LIKE 'DP%');
DECLARE @nV INT  = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Venta, 2, 10) AS INT)), 0) FROM dbo.Venta WHERE ID_Venta LIKE 'V%');
DECLARE @nDV INT = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Detalle_Venta, 3, 10) AS INT)), 0) FROM dbo.Detalle_Venta WHERE ID_Detalle_Venta LIKE 'DV%');

DECLARE @Platos TABLE (N INT IDENTITY(1, 1) PRIMARY KEY, ID_Plato VARCHAR(20), Precio DECIMAL(10, 2));
INSERT INTO @Platos (ID_Plato, Precio) SELECT ID_Plato, Prec_Original FROM dbo.Plato ORDER BY ID_Plato;
DECLARE @totalPlatos INT = (SELECT COUNT(*) FROM @Platos);

DECLARE @Empresas TABLE (N INT IDENTITY(1, 1) PRIMARY KEY, Razon VARCHAR(100));
INSERT INTO @Empresas (Razon) VALUES ('Inversiones Lima Norte SAC'), ('Comercial Santa Rosa EIRL'), ('Servicios Generales Andinos SAC'),
    ('Constructora Los Olivos SAC'), ('Distribuciones Rimac EIRL'), ('Tecnologia y Gestion Peru SAC');

DECLARE @Lineas TABLE (ID_Detalle_Pedido VARCHAR(20), ID_Plato VARCHAR(20), Cantidad INT, Precio DECIMAL(10, 2));

DECLARE @dia DATE = @inicio, @lun INT, @base FLOAT, @n INT, @k INT, @r FLOAT;
DECLARE @fecha DATETIME, @sede VARCHAR(20), @tipo VARCHAR(20), @cliente VARCHAR(20), @estado VARCHAR(20);
DECLARE @metodo VARCHAR(20), @comprobante VARCHAR(20), @ruc VARCHAR(11), @razon VARCHAR(100);
DECLARE @idP VARCHAR(20), @idV VARCHAR(20), @idDP VARCHAR(20), @items INT, @i INT, @plato INT, @cant INT, @total DECIMAL(10, 2), @minutos INT;

BEGIN TRANSACTION;

-- ---------------------------------------------------------------- 1. Ventas
WHILE @dia <= @hoy
BEGIN
    SET @lun = DATEDIFF(DAY, '19000101', @dia) % 7;            -- 0 = lunes ... 6 = domingo
    SET @base = CASE WHEN @lun >= 4 THEN 8.5 ELSE 5.5 END;    -- viernes a domingo hay más público
    IF MONTH(@dia) = 12 SET @base = @base * 1.3;              -- fiestas de fin de año
    IF MONTH(@dia) IN (7, 8) SET @base = @base * 1.1;         -- vacaciones de medio año
    IF YEAR(@dia) = 2026 SET @base = @base * 1.15;            -- crecimiento de la franquicia
    SET @n = CAST(@base + RAND() * 4 - 1.5 AS INT);
    SET @k = 0;

    WHILE @k < @n
    BEGIN
        SET @k = @k + 1;
        SET @fecha = DATEADD(SECOND, CAST(39600 + RAND() * 41400 AS INT), CAST(@dia AS DATETIME));   -- 11:00 a 22:30
        IF @fecha > DATEADD(MINUTE, -2, @ahora) CONTINUE;

        SET @r = RAND();
        SET @sede = CASE WHEN @r < 0.30 THEN 'S001' WHEN @r < 0.48 THEN 'S002' WHEN @r < 0.66 THEN 'S003'
                         WHEN @r < 0.83 THEN 'S004' ELSE 'S005' END;
        SET @r = RAND();
        SET @tipo = CASE WHEN @r < 0.55 THEN 'Comer aquí' WHEN @r < 0.80 THEN 'Para llevar' ELSE 'Delivery' END;
        IF @tipo = 'Delivery' OR RAND() < 0.55
            SET @cliente = 'C' + RIGHT('0000' + CAST(1 + CAST(RAND() * 1000 AS INT) % 1000 AS VARCHAR(4)), 4);
        ELSE
            SET @cliente = 'C0000';

        -- Los pedidos de hoy aún en curso alimentan Cocina y la pantalla del salón
        SET @minutos = DATEDIFF(MINUTE, @fecha, @ahora);
        SET @estado = CASE WHEN @dia < @hoy OR @minutos > 45 THEN 'Entregado'
                           WHEN @minutos <= 10 THEN 'Pendiente'
                           WHEN @minutos <= 25 THEN 'En preparación'
                           ELSE 'Listo' END;

        SET @r = RAND();
        SET @metodo = CASE WHEN @r < 0.40 THEN 'MP001' WHEN @r < 0.60 THEN 'MP003' WHEN @r < 0.75 THEN 'MP002'
                           WHEN @r < 0.95 THEN 'MP005' WHEN @r < 0.98 THEN 'MP004' ELSE 'MP006' END;
        IF RAND() < 0.10
        BEGIN
            SET @comprobante = 'Factura';
            SET @ruc = '20' + RIGHT('000000000' + CAST(CAST(RAND() * 999999999 AS BIGINT) AS VARCHAR(9)), 9);
            SET @razon = (SELECT Razon FROM @Empresas WHERE N = 1 + CAST(RAND() * 6 AS INT) % 6);
        END
        ELSE
            SELECT @comprobante = 'Boleta', @ruc = NULL, @razon = NULL;

        SET @nP = @nP + 1;
        SET @idP = 'P' + RIGHT('00000' + CAST(@nP AS VARCHAR(10)), 5);
        INSERT INTO dbo.Pedido (ID_Pedido, ID_Cliente, Fec_Pedido, Estado_Pedido, Observaciones, Tipo_Pedido, ID_Sede)
        VALUES (@idP, @cliente, @fecha, @estado, NULL, @tipo, @sede);

        DELETE FROM @Lineas;
        SET @items = 1 + CAST(RAND() * 4 AS INT) % 4;
        SET @i = 0;
        WHILE @i < @items
        BEGIN
            SET @i = @i + 1;
            SET @plato = 1 + CAST(RAND() * @totalPlatos AS INT) % @totalPlatos;
            SET @r = RAND();
            SET @cant = CASE WHEN @r < 0.75 THEN 1 WHEN @r < 0.95 THEN 2 ELSE 3 END;
            SET @nDP = @nDP + 1;
            SET @idDP = 'DP' + RIGHT('00000' + CAST(@nDP AS VARCHAR(10)), 5);
            INSERT INTO @Lineas (ID_Detalle_Pedido, ID_Plato, Cantidad, Precio)
            SELECT @idDP, ID_Plato, @cant, Precio FROM @Platos WHERE N = @plato;
        END

        INSERT INTO dbo.Detalle_Pedido (ID_Detalle_Pedido, ID_Pedido, ID_Plato, Cantidad, Pre_Unitario_Final)
        SELECT ID_Detalle_Pedido, @idP, ID_Plato, Cantidad, Precio FROM @Lineas;

        SET @total = (SELECT SUM(Cantidad * Precio) FROM @Lineas);
        SET @nV = @nV + 1;
        SET @idV = 'V' + RIGHT('00000' + CAST(@nV AS VARCHAR(10)), 5);
        INSERT INTO dbo.Venta (ID_Venta, ID_Pedido, Fec_Venta, Monto_Total, ID_Metodo_Pago, ID_Sede, Tipo_Comprobante, RUC, Razon_Social)
        VALUES (@idV, @idP, DATEADD(MINUTE, 1, @fecha), @total, @metodo, @sede, @comprobante, @ruc, @razon);

        INSERT INTO dbo.Detalle_Venta (ID_Detalle_Venta, ID_Detalle_Pedido, Tipo_Documento, ID_Venta, ID_Plato, Precio, Cant)
        SELECT 'DV' + RIGHT('00000' + CAST(@nDV + ROW_NUMBER() OVER (ORDER BY ID_Detalle_Pedido) AS VARCHAR(10)), 5),
               ID_Detalle_Pedido, @comprobante, @idV, ID_Plato, Precio, Cantidad
        FROM @Lineas;
        SET @nDV = @nDV + @items;
    END

    SET @dia = DATEADD(DAY, 1, @dia);
END

-- ---------------------------------------------------------------- 2. Turnos de caja
-- Un turno cerrado por sede y día con ventas; el efectivo contado casi siempre cuadra
INSERT INTO dbo.Caja_Turno (ID_Sede, ID_Usuario_Apertura, ID_Usuario_Cierre, Fec_Apertura, Fec_Cierre, Monto_Inicial,
                            Total_Ventas, Total_Efectivo, Efectivo_Contado, Estado, Observacion_Apertura, Observacion_Cierre)
SELECT t.ID_Sede, 2, 2,
       DATEADD(MINUTE, 630, CAST(t.Dia AS DATETIME)), DATEADD(MINUTE, 1385, CAST(t.Dia AS DATETIME)),
       200, t.Ventas, t.Efectivo,
       200 + t.Efectivo + CASE t.Azar WHEN 0 THEN -5.00 WHEN 1 THEN -10.00 WHEN 2 THEN 2.50 ELSE 0 END,
       'Cerrada', NULL,
       CASE t.Azar WHEN 0 THEN 'Faltante por vuelto mal entregado' WHEN 1 THEN 'Faltante en el conteo final'
                   WHEN 2 THEN 'Sobrante de sencillo' END
FROM (SELECT v.ID_Sede, CAST(v.Fec_Venta AS DATE) AS Dia, SUM(v.Monto_Total) AS Ventas,
             SUM(CASE WHEN v.ID_Metodo_Pago = 'MP001' THEN v.Monto_Total ELSE 0 END) AS Efectivo,
             ABS(CHECKSUM(v.ID_Sede, CAST(v.Fec_Venta AS DATE))) % 25 AS Azar
      FROM dbo.Venta v
      WHERE v.Fec_Venta >= @inicio AND v.Fec_Venta < @hoy
      GROUP BY v.ID_Sede, CAST(v.Fec_Venta AS DATE)) t;

-- Hoy las cajas están abiertas (así se puede vender en la demostración)
INSERT INTO dbo.Caja_Turno (ID_Sede, ID_Usuario_Apertura, Fec_Apertura, Monto_Inicial, Estado, Observacion_Apertura)
SELECT s.ID_Sede, 2, DATEADD(MINUTE, 630, CAST(@hoy AS DATETIME)), 200, 'Abierta', NULL
FROM dbo.Sede s
WHERE NOT EXISTS (SELECT 1 FROM dbo.Caja_Turno c WHERE c.ID_Sede = s.ID_Sede AND c.Estado = 'Abierta');

-- ---------------------------------------------------------------- 3. Libro de reclamaciones
DECLARE @nQ INT = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Queja, 3, 10) AS INT)), 0) FROM dbo.Queja WHERE ID_Queja LIKE 'LR%');
DECLARE @DetReclamo TABLE (N INT IDENTITY(1, 1), Texto VARCHAR(250), Pedido VARCHAR(250));
INSERT INTO @DetReclamo (Texto, Pedido) VALUES
    ('El pollo llegó frío y poco crocante a la mesa.', 'Cambio del producto.'),
    ('La hamburguesa vino sin el queso que se pidió.', 'Reposición del producto con lo solicitado.'),
    ('Se cobró un producto que no fue entregado.', 'Devolución del importe cobrado de más.'),
    ('La porción era notablemente más pequeña de lo habitual.', 'Reposición de la porción completa.'),
    ('El pedido de delivery llegó incompleto, faltaba un plato.', 'Envío del plato faltante o devolución.'),
    ('El postre estaba derretido al momento de recibirlo.', 'Cambio del producto.');
DECLARE @DetQueja TABLE (N INT IDENTITY(1, 1), Texto VARCHAR(250), Pedido VARCHAR(250));
INSERT INTO @DetQueja (Texto, Pedido) VALUES
    ('La atención en caja fue muy lenta, se esperó más de veinte minutos.', 'Mejorar los tiempos de atención.'),
    ('El personal fue poco amable al momento de atender.', 'Que se tomen medidas y se mejore el trato.'),
    ('El local estaba sucio en la zona de mesas.', 'Mejorar la limpieza del salón.'),
    ('Demoraron mucho en entregar el pedido para llevar.', 'Mejorar el despacho de pedidos para llevar.');
DECLARE @Respuestas TABLE (N INT IDENTITY(1, 1), Texto VARCHAR(500));
INSERT INTO @Respuestas (Texto) VALUES
    ('Se repuso el producto y se ofrecieron disculpas al cliente por el inconveniente.'),
    ('Se devolvió el importe observado mediante el mismo medio de pago.'),
    ('Se conversó con el personal del turno y se reforzó la capacitación en atención al cliente.'),
    ('Se revisaron los tiempos de despacho del local y se coordinó un plan de mejora con el encargado.');
DECLARE @Nombres TABLE (N INT IDENTITY(1, 1), Nombre VARCHAR(100));
INSERT INTO @Nombres (Nombre) VALUES ('María Quispe Huamán'), ('José Ramírez Torres'), ('Lucía Flores Mendoza'),
    ('Carlos Vargas Rojas'), ('Ana Castillo Paredes'), ('Luis Chávez Salazar'), ('Rosa Gutiérrez Ríos'), ('Jorge Díaz Medina');

DECLARE @cola TABLE (N INT IDENTITY(1, 1), ID_Venta VARCHAR(20), Fec_Venta DATETIME, ID_Cliente VARCHAR(20));
INSERT INTO @cola (ID_Venta, Fec_Venta, ID_Cliente)
SELECT v.ID_Venta, v.Fec_Venta, p.ID_Cliente
FROM dbo.Venta v INNER JOIN dbo.Pedido p ON p.ID_Pedido = v.ID_Pedido
WHERE v.Fec_Venta >= @inicio
  AND (ABS(CHECKSUM(v.ID_Venta)) % 90 = 0
       OR (v.Fec_Venta >= DATEADD(DAY, -30, @ahora) AND ABS(CHECKSUM(v.ID_Venta)) % 25 = 0))
ORDER BY v.Fec_Venta;

DECLARE @q INT = 1, @qTotal INT = (SELECT COUNT(*) FROM @cola), @qVenta VARCHAR(20), @qFecha DATETIME, @qCliente VARCHAR(20);
DECLARE @qTipo VARCHAR(10), @qDetalle VARCHAR(20), @qTexto VARCHAR(250), @qPedido VARCHAR(250), @qNombre VARCHAR(100);
DECLARE @qContacto VARCHAR(100), @qEstado VARCHAR(10), @qRespuesta VARCHAR(500), @qFecResp DATETIME, @qSel INT;
WHILE @q <= @qTotal
BEGIN
    -- El reclamo se registra en el local, en horario de atención, hasta 2 días después de la compra
    SELECT @qVenta = ID_Venta, @qCliente = ID_Cliente,
           @qFecha = DATEADD(SECOND, 39600 + CAST(RAND() * 39600 AS INT),
                             CAST(DATEADD(DAY, CAST(RAND() * 3 AS INT), CAST(Fec_Venta AS DATE)) AS DATETIME))
    FROM @cola WHERE N = @q;
    IF @qFecha < (SELECT DATEADD(MINUTE, 20, Fec_Venta) FROM @cola WHERE N = @q)
        SET @qFecha = (SELECT DATEADD(MINUTE, 20, Fec_Venta) FROM @cola WHERE N = @q);
    IF @qFecha > @ahora SET @qFecha = DATEADD(MINUTE, -30, @ahora);

    IF RAND() < 0.7
    BEGIN
        SET @qTipo = 'Reclamo';
        SET @qDetalle = (SELECT TOP 1 ID_Detalle_Venta FROM dbo.Detalle_Venta WHERE ID_Venta = @qVenta ORDER BY ID_Detalle_Venta);
        SET @qSel = 1 + CAST(RAND() * 6 AS INT) % 6;
        SELECT @qTexto = Texto, @qPedido = Pedido FROM @DetReclamo WHERE N = @qSel;
        SET @qRespuesta = (SELECT Texto FROM @Respuestas WHERE N = 1 + CAST(RAND() * 2 AS INT) % 2);
    END
    ELSE
    BEGIN
        SET @qTipo = 'Queja';
        SET @qDetalle = NULL;
        SET @qSel = 1 + CAST(RAND() * 4 AS INT) % 4;
        SELECT @qTexto = Texto, @qPedido = Pedido FROM @DetQueja WHERE N = @qSel;
        SET @qRespuesta = (SELECT Texto FROM @Respuestas WHERE N = 3 + CAST(RAND() * 2 AS INT) % 2);
    END

    IF @qCliente <> 'C0000' AND RAND() < 0.6
        SELECT @qNombre = LEFT(ISNULL(Nom_Cliente, '') + ' ' + ISNULL(Ape_Cliente, ''), 100),
               @qContacto = ISNULL(NULLIF(Tel_Cliente, ''), Email)
        FROM dbo.Cliente WHERE ID_Cliente = @qCliente;
    ELSE
        SELECT @qNombre = Nombre, @qContacto = '9' + RIGHT('00000000' + CAST(CAST(RAND() * 99999999 AS INT) AS VARCHAR(8)), 8)
        FROM @Nombres WHERE N = 1 + CAST(RAND() * 8 AS INT) % 8;
    IF ISNULL(LTRIM(@qContacto), '') = '' SET @qContacto = '9' + RIGHT('00000000' + CAST(CAST(RAND() * 99999999 AS INT) AS VARCHAR(8)), 8);

    -- Los de más de un mes ya fueron atendidos; los recientes siguen pendientes
    -- (los de más de 15 días hábiles aparecen fuera de plazo en la bandeja)
    IF @qFecha < DATEADD(DAY, -30, @ahora)
        SELECT @qEstado = 'Atendido', @qFecResp = DATEADD(HOUR, 24 * (2 + CAST(RAND() * 9 AS INT)), @qFecha);
    ELSE
        SELECT @qEstado = 'Pendiente', @qFecResp = NULL, @qRespuesta = NULL;
    IF @qFecResp > @ahora SET @qFecResp = @ahora;

    SET @nQ = @nQ + 1;
    INSERT INTO dbo.Queja (ID_Queja, ID_Venta, ID_Detalle_Venta, Tipo, Nom_Consumidor, Doc_Consumidor, Contacto_Consumidor,
                           Comentario, Pedido_Consumidor, Fec_Queja, Estado, Respuesta, Fec_Respuesta)
    VALUES ('LR' + RIGHT('00000' + CAST(@nQ AS VARCHAR(10)), 5), @qVenta, @qDetalle, @qTipo, @qNombre,
            RIGHT('00000000' + CAST(10000000 + CAST(RAND() * 79999999 AS INT) AS VARCHAR(8)), 8), @qContacto,
            @qTexto, @qPedido, @qFecha, @qEstado, @qRespuesta, @qFecResp);
    SET @q = @q + 1;
END

-- ---------------------------------------------------------------- 4. Órdenes de compra a proveedores
DECLARE @nAB INT = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Abastecimiento, 3, 10) AS INT)), 0) FROM dbo.Abastecimiento WHERE ID_Abastecimiento LIKE 'AB%');
DECLARE @nDA INT = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Detalle, 3, 10) AS INT)), 0) FROM dbo.Detalle_Abastecimiento WHERE ID_Detalle LIKE 'DA%');
DECLARE @mes DATE = '2024-12-01', @idAB VARCHAR(20), @prov VARCHAR(20), @fCompra DATETIME, @s INT, @estadoAB VARCHAR(20);
WHILE @mes <= @hoy
BEGIN
    SET @s = 1;
    WHILE @s <= 5
    BEGIN
        SET @sede = 'S00' + CAST(@s AS VARCHAR(1));
        SET @fCompra = DATEADD(MINUTE, 480 + CAST(RAND() * 240 AS INT), CAST(DATEADD(DAY, CAST(RAND() * 27 AS INT), @mes) AS DATETIME));
        IF @mes = DATEFROMPARTS(YEAR(@hoy), MONTH(@hoy), 1)       -- la compra del mes en curso se hizo hace 1 a 3 días
            SET @fCompra = DATEADD(MINUTE, -(1440 + CAST(RAND() * 2880 AS INT)), @ahora);
        SET @prov = 'PR00' + CAST(1 + CAST(RAND() * 3 AS INT) % 3 AS VARCHAR(1));
        IF @fCompra >= @inicio AND @fCompra < @ahora
        BEGIN
            -- Las órdenes de los últimos días todavía no llegan al local
            SET @estadoAB = CASE WHEN @fCompra > DATEADD(DAY, -4, @ahora) THEN 'Pendiente' ELSE 'Recibida' END;
            SET @nAB = @nAB + 1;
            SET @idAB = 'AB' + RIGHT('00000' + CAST(@nAB AS VARCHAR(10)), 5);
            INSERT INTO dbo.Abastecimiento (ID_Abastecimiento, Fecha_Abastecimiento, ID_Sede, ID_Proveedor, Estado)
            VALUES (@idAB, @fCompra, @sede, @prov, @estadoAB);

            INSERT INTO dbo.Detalle_Abastecimiento (ID_Detalle, ID_Abastecimiento, ID_Insumo, Cantidad, Precio_Unitario, ID_Proveedor, Comentario)
            SELECT 'DA' + RIGHT('00000' + CAST(@nDA + ROW_NUMBER() OVER (ORDER BY x.ID_Insumo) AS VARCHAR(10)), 5),
                   @idAB, x.ID_Insumo, 10 + ABS(CHECKSUM(@idAB, x.ID_Insumo)) % 51, ISNULL(i.Precio_Unitario, 5), @prov, NULL
            FROM (SELECT TOP (3 + ABS(CHECKSUM(@idAB)) % 3) inv.ID_Insumo
                  FROM dbo.Inventario inv
                  WHERE inv.ID_Sede = @sede
                  ORDER BY CHECKSUM(@idAB, inv.ID_Insumo)) x
            INNER JOIN dbo.Insumo i ON i.ID_Insumo = x.ID_Insumo;
            SET @nDA = @nDA + @@ROWCOUNT;
        END
        SET @s = @s + 1;
    END
    SET @mes = DATEADD(MONTH, 1, @mes);
END

-- ---------------------------------------------------------------- 5. Mermas
DECLARE @nMR INT = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ID_Merma, 3, 10) AS INT)), 0) FROM dbo.Merma WHERE ID_Merma LIKE 'MR%');
DECLARE @Motivos TABLE (N INT IDENTITY(1, 1), Motivo VARCHAR(50), Comentario VARCHAR(200));
INSERT INTO @Motivos (Motivo, Comentario) VALUES
    ('Caducidad / Vencimiento', 'Producto vencido detectado en la revisión semanal.'),
    ('Derrame', NULL),
    ('Rotura / Daño', 'Envase dañado durante la descarga.'),
    ('Mala manipulación', 'Producto mal almacenado fuera de la cámara.'),
    ('Plaga / Contaminación', 'Se descartó por contaminación cruzada.'),
    ('Otro', NULL);
DECLARE @fMerma DATETIME = DATEADD(HOUR, 18, CAST(@inicio AS DATETIME)), @mot INT, @insumo VARCHAR(20);
WHILE @fMerma < @ahora
BEGIN
    SET @sede = 'S00' + CAST(1 + CAST(RAND() * 5 AS INT) % 5 AS VARCHAR(1));
    SET @insumo = (SELECT TOP 1 ID_Insumo FROM dbo.Inventario WHERE ID_Sede = @sede ORDER BY CHECKSUM(@fMerma, ID_Insumo));
    SET @mot = 1 + CAST(RAND() * 6 AS INT) % 6;
    SET @nMR = @nMR + 1;
    INSERT INTO dbo.Merma (ID_Merma, Fecha_Merma, ID_Sede, ID_Insumo, Cantidad, Motivo, Comentario, ID_Usuario)
    SELECT 'MR' + RIGHT('00000' + CAST(@nMR AS VARCHAR(10)), 5), @fMerma, @sede, @insumo,
           CAST(0.5 + RAND() * 2.5 AS DECIMAL(10, 3)), Motivo, Comentario, 1
    FROM @Motivos WHERE N = @mot;
    SET @fMerma = DATEADD(MINUTE, CAST(RAND() * 120 AS INT) - 60, DATEADD(DAY, 6 + CAST(RAND() * 8 AS INT), @fMerma));
END

COMMIT TRANSACTION;

PRINT 'Datos insertados hasta el ' + CONVERT(VARCHAR(10), @hoy, 103) + '.';
SELECT (SELECT COUNT(*) FROM dbo.Venta WHERE Fec_Venta >= @inicio) AS Ventas,
       (SELECT COUNT(*) FROM dbo.Caja_Turno WHERE Fec_Apertura >= @inicio) AS Turnos_Caja,
       (SELECT COUNT(*) FROM dbo.Queja WHERE Fec_Queja >= @inicio) AS Reclamos,
       (SELECT COUNT(*) FROM dbo.Abastecimiento WHERE Fecha_Abastecimiento >= @inicio) AS Ordenes_Compra,
       (SELECT COUNT(*) FROM dbo.Merma WHERE Fecha_Merma >= @inicio) AS Mermas;
GO
