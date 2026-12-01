
/* =====================================================================
   SPYC:I - Apertura y cierre de caja (pantalla de Roy Velasquez)
   Ejecutar DESPUES de 03_libro_reclamaciones.sql.
   Es idempotente: no elimina ni modifica datos existentes.
   Registra los turnos de caja, el monto inicial y el cuadre de efectivo.
   Solo permite un turno de caja abierto por sede.
   ===================================================================== */
USE [restaurante];
GO
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;   -- necesario para el indice filtrado UX_Caja_Turno_Sede_Abierta
GO

-- Registro de apertura y cierre de caja por sede
IF OBJECT_ID('dbo.Caja_Turno', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Caja_Turno
    (
        ID_Caja_Turno INT IDENTITY(1,1) NOT NULL,
        ID_Sede VARCHAR(20) NOT NULL,
        ID_Usuario_Apertura INT NOT NULL,
        ID_Usuario_Cierre INT NULL,

        Fec_Apertura DATETIME NOT NULL
            CONSTRAINT DF_Caja_Turno_Fec_Apertura
            DEFAULT (GETDATE()),

        Fec_Cierre DATETIME NULL,

        Monto_Inicial DECIMAL(12,2) NOT NULL,
        Total_Ventas DECIMAL(12,2) NULL,
        Total_Efectivo DECIMAL(12,2) NULL,
        Efectivo_Contado DECIMAL(12,2) NULL,

        -- El efectivo esperado incluye el sencillo inicial
        Efectivo_Esperado AS
            (Monto_Inicial + Total_Efectivo),

        -- Positivo: sobrante. Negativo: faltante.
        Diferencia AS
            (Efectivo_Contado - Monto_Inicial - Total_Efectivo),

        Estado VARCHAR(10) NOT NULL
            CONSTRAINT DF_Caja_Turno_Estado
            DEFAULT ('Abierta'),

        Observacion_Apertura VARCHAR(250) NULL,
        Observacion_Cierre VARCHAR(250) NULL,

        CONSTRAINT PK_Caja_Turno
            PRIMARY KEY (ID_Caja_Turno),

        CONSTRAINT FK_Caja_Turno_Sede
            FOREIGN KEY (ID_Sede)
            REFERENCES dbo.Sede (ID_Sede),

        CONSTRAINT FK_Caja_Turno_Usuario_Apertura
            FOREIGN KEY (ID_Usuario_Apertura)
            REFERENCES dbo.Usuario (ID_Usuario),

        CONSTRAINT FK_Caja_Turno_Usuario_Cierre
            FOREIGN KEY (ID_Usuario_Cierre)
            REFERENCES dbo.Usuario (ID_Usuario),

        CONSTRAINT CK_Caja_Turno_Estado
            CHECK (Estado IN ('Abierta', 'Cerrada')),

        CONSTRAINT CK_Caja_Turno_Montos
            CHECK (
                Monto_Inicial >= 0
                AND Total_Ventas >= 0
                AND Total_Efectivo >= 0
                AND Total_Efectivo <= Total_Ventas
                AND Efectivo_Contado >= 0
            ),

        CONSTRAINT CK_Caja_Turno_Fechas
            CHECK (
                Fec_Cierre IS NULL
                OR Fec_Cierre >= Fec_Apertura
            ),

        CONSTRAINT CK_Caja_Turno_Cierre
            CHECK (
                (
                    Estado = 'Abierta'
                    AND Fec_Cierre IS NULL
                    AND ID_Usuario_Cierre IS NULL
                    AND Total_Ventas IS NULL
                    AND Total_Efectivo IS NULL
                    AND Efectivo_Contado IS NULL
                )
                OR
                (
                    Estado = 'Cerrada'
                    AND Fec_Cierre IS NOT NULL
                    AND ID_Usuario_Cierre IS NOT NULL
                    AND Total_Ventas IS NOT NULL
                    AND Total_Efectivo IS NOT NULL
                    AND Efectivo_Contado IS NOT NULL
                )
            )
    );
END;
GO

-- Evita que una sede tenga dos cajas abiertas simultaneamente
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_Caja_Turno_Sede_Abierta'
      AND object_id = OBJECT_ID('dbo.Caja_Turno')
)
BEGIN
    CREATE UNIQUE INDEX UX_Caja_Turno_Sede_Abierta
        ON dbo.Caja_Turno (ID_Sede)
        WHERE Estado = 'Abierta';
END;
GO

PRINT 'Tabla Caja_Turno configurada correctamente.';
GO
