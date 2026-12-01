
using System;
using System.Data;
using System.Data.SqlClient;
using ENTIDADES;
using NEGOCIO;

namespace DATOS
{
    public class DATOS_CAJA_TURNO : ICajaTurnoRepositorio
    {
        public ENTIDAD_CAJA_TURNO Obtener_Turno_Abierto(string idSede)
        {
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    connection.Open();
                    return Buscar_Turno(connection, null, idSede);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al consultar el turno de caja: " + ex.Message, ex);
            }
        }

        // Busca el turno abierto de la sede
        private ENTIDAD_CAJA_TURNO Buscar_Turno(
            SqlConnection connection,
            SqlTransaction transaccion,
            string idSede)
        {

            string query =
                "SELECT * FROM Caja_Turno " +
                (transaccion != null
                    ? "WITH (UPDLOCK, HOLDLOCK) "
                    : "") +
                "WHERE ID_Sede = @ID_Sede AND Estado = 'Abierta'";


            using (SqlCommand cmd =
                new SqlCommand(query, connection, transaccion))
            {
                cmd.Parameters.AddWithValue("@ID_Sede", idSede);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return new ENTIDAD_CAJA_TURNO
                    {
                        ID_Caja_Turno =
                            Convert.ToInt32(dr["ID_Caja_Turno"]),
                        ID_Sede = dr["ID_Sede"].ToString(),
                        ID_Usuario_Apertura =
                            Convert.ToInt32(dr["ID_Usuario_Apertura"]),
                        Fec_Apertura =
                            Convert.ToDateTime(dr["Fec_Apertura"]),
                        Monto_Inicial =
                            Convert.ToDecimal(dr["Monto_Inicial"]),
                        Estado = dr["Estado"].ToString(),
                        Observacion_Apertura =
                            dr["Observacion_Apertura"].ToString()
                    };
                }
            }
        }

        // Registra la apertura y devuelve el ID generado por SQL Server
        public int Abrir(ENTIDAD_CAJA_TURNO turno)
        {
            string query =
                "INSERT INTO Caja_Turno " +
                "(ID_Sede, ID_Usuario_Apertura, Monto_Inicial, " +
                "Observacion_Apertura) " +
                "OUTPUT INSERTED.ID_Caja_Turno " +
                "VALUES (@ID_Sede, @ID_Usuario, @Monto_Inicial, " +
                "@Observacion)";

            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd =
                    new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue(
                        "@ID_Sede", turno.ID_Sede);

                    cmd.Parameters.AddWithValue(
                        "@ID_Usuario", turno.ID_Usuario_Apertura);

                    Agregar_Monto(cmd, "@Monto_Inicial",
                        turno.Monto_Inicial);

                    cmd.Parameters.AddWithValue(
                        "@Observacion",
                        (object)turno.Observacion_Apertura
                        ?? DBNull.Value);

                    connection.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new InvalidOperationException(
                        "La sede ya tiene una caja abierta.", ex);

                throw new Exception(
                    "Error al abrir la caja: " + ex.Message, ex);
            }
        }

        // Consulta las ventas del turno actual
        public ENTIDAD_RESUMEN_CAJA Cargar_Resumen(string idSede)
        {
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    connection.Open();

                    using (SqlTransaction transaccion =
                        connection.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        ENTIDAD_CAJA_TURNO turno =
                            Buscar_Turno(connection, transaccion, idSede);

                        ENTIDAD_RESUMEN_CAJA resumen = null;

                        if (turno != null)
                        {
                            DateTime hasta =
                                Obtener_Fecha(connection, transaccion);

                            resumen = Resumir_Ventas(
                                connection, transaccion, turno, hasta);
                        }

                        transaccion.Commit();
                        return resumen;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al cargar el resumen de caja: "
                    + ex.Message, ex);
            }
        }

        // Incluye todos los metodos de pago, incluso sin ventas
        private ENTIDAD_RESUMEN_CAJA Resumir_Ventas(
            SqlConnection connection,
            SqlTransaction transaccion,
            ENTIDAD_CAJA_TURNO turno,
            DateTime hasta)
        {
            string query =
                "SELECT mp.ID_Metodo_Pago, mp.Nom_Metodo_Pago, " +
                "COUNT(v.ID_Venta) AS Cantidad_Ventas, " +
                "ISNULL(SUM(v.Monto_Total), 0) AS Importe " +
                "FROM Metodo_Pago mp " +
                "LEFT JOIN Venta v " +
                "ON v.ID_Metodo_Pago = mp.ID_Metodo_Pago " +
                "AND v.ID_Sede = @ID_Sede " +
                "AND v.Fec_Venta >= @Desde " +
                "AND v.Fec_Venta < @Hasta " +
                "GROUP BY mp.ID_Metodo_Pago, mp.Nom_Metodo_Pago " +
                "ORDER BY mp.ID_Metodo_Pago";

            ENTIDAD_RESUMEN_CAJA resumen =
                new ENTIDAD_RESUMEN_CAJA
                {
                    Turno = turno
                };

            using (SqlCommand cmd =
                new SqlCommand(query, connection, transaccion))
            {
                cmd.Parameters.AddWithValue(
                    "@ID_Sede", turno.ID_Sede);

                cmd.Parameters.AddWithValue(
                    "@Desde", turno.Fec_Apertura);

                cmd.Parameters.AddWithValue("@Hasta", hasta);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string nombre =
                            dr["Nom_Metodo_Pago"].ToString();

                        resumen.Pagos.Add(new ENTIDAD_PAGO_CAJA
                        {
                            ID_Metodo_Pago =
                                dr["ID_Metodo_Pago"].ToString(),

                            Nom_Metodo_Pago = nombre,

                            Cantidad_Ventas =
                                Convert.ToInt32(dr["Cantidad_Ventas"]),

                            Importe =
                                Convert.ToDecimal(dr["Importe"]),

                            Es_Efectivo =
                                string.Equals(
                                    nombre.Trim(),
                                    "Efectivo",
                                    StringComparison.OrdinalIgnoreCase)
                        });
                    }
                }
            }

            return resumen;
        }

        // Recalcula y guarda los totales al momento del cierre
        public bool Cerrar(
            int idTurno, string idSede,
            int idUsuario, decimal efectivoContado,
            string observacion,
            decimal totalVentasEsperado,
            decimal totalEfectivoEsperado)
        {
            using (SqlConnection connection = CONEXION.Crear())
            {
                connection.Open();

                using (SqlTransaction transaccion =
                    connection.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    try
                    {
                        ENTIDAD_CAJA_TURNO turno =
                            Buscar_Turno(
                                connection, transaccion, idSede);

                        if (turno == null ||
                            turno.ID_Caja_Turno != idTurno)
                        {
                            transaccion.Rollback();
                            return false;
                        }

                        DateTime fechaCierre =
                            Obtener_Fecha(connection, transaccion);

                        ENTIDAD_RESUMEN_CAJA resumen =
                            Resumir_Ventas(
                                connection, transaccion,
                                turno, fechaCierre);

                        if (resumen.Total_Ventas != totalVentasEsperado || resumen.Total_Efectivo != totalEfectivoEsperado)
                        {
                            throw new InvalidOperationException(
                                "Las ventas del turno han cambiado. " +
                                "Actualice el resumen y confirme nuevamente el cierre.");
                        }

                        string query =
                            "UPDATE Caja_Turno SET " +
                            "ID_Usuario_Cierre = @ID_Usuario, " +
                            "Fec_Cierre = @Fec_Cierre, " +
                            "Total_Ventas = @Total_Ventas, " +
                            "Total_Efectivo = @Total_Efectivo, " +
                            "Efectivo_Contado = @Efectivo_Contado, " +
                            "Observacion_Cierre = @Observacion, " +
                            "Estado = 'Cerrada' " +
                            "WHERE ID_Caja_Turno = @ID_Turno " +
                            "AND ID_Sede = @ID_Sede " +
                            "AND Estado = 'Abierta'";

                        int filas;

                        using (SqlCommand cmd =
                            new SqlCommand(query,
                                connection, transaccion))
                        {
                            cmd.Parameters.AddWithValue(
                                "@ID_Turno", idTurno);

                            cmd.Parameters.AddWithValue(
                                "@ID_Sede", idSede);

                            cmd.Parameters.AddWithValue(
                                "@ID_Usuario", idUsuario);

                            cmd.Parameters.AddWithValue(
                                "@Fec_Cierre", fechaCierre);

                            Agregar_Monto(cmd, "@Total_Ventas",
                                resumen.Total_Ventas);

                            Agregar_Monto(cmd, "@Total_Efectivo",
                                resumen.Total_Efectivo);

                            Agregar_Monto(cmd, "@Efectivo_Contado",
                                efectivoContado);

                            cmd.Parameters.AddWithValue(
                                "@Observacion",
                                (object)observacion ?? DBNull.Value);

                            filas = cmd.ExecuteNonQuery();
                        }

                        if (filas != 1)
                        {
                            transaccion.Rollback();
                            return false;
                        }

                        transaccion.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();

                        throw new Exception(
                            "Error al cerrar la caja: "
                            + ex.Message, ex);
                    }
                }
            }
        }

        // Usa la hora del servidor de base de datos
        private static DateTime Obtener_Fecha(
            SqlConnection connection,
            SqlTransaction transaccion)
        {
            using (SqlCommand cmd =
                new SqlCommand("SELECT GETDATE()",
                    connection, transaccion))
            {
                return Convert.ToDateTime(cmd.ExecuteScalar());
            }
        }


        // ------------------------------------------------ Historial

        public DataTable Cargar_Sedes()
        {
            string query =
                "SELECT ID_Sede, Nom_Sede FROM Sede ORDER BY ID_Sede";

            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, connection))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al cargar las sedes: " + ex.Message, ex);
            }
        }

        public DataTable Cargar_Historial(
            string idSede, DateTime desde, DateTime hasta)
        {
            string query = @"
        SELECT
            ct.ID_Caja_Turno AS Turno,
            s.Nom_Sede AS Sede,
            ct.Fec_Apertura AS Apertura,
            CONCAT(ea.Nombre, ' ', ea.Apellido)
                AS Responsable_Apertura,
            ct.Fec_Cierre AS Cierre,
            CASE
                WHEN ct.ID_Usuario_Cierre IS NULL THEN NULL
                ELSE CONCAT(ec.Nombre, ' ', ec.Apellido)
            END AS Responsable_Cierre,
            ct.Monto_Inicial,
            ct.Total_Ventas,
            ct.Total_Efectivo,
            ct.Efectivo_Esperado,
            ct.Efectivo_Contado,
            ct.Diferencia,
            ct.Estado,
            ct.Observacion_Apertura,
            ct.Observacion_Cierre
        FROM Caja_Turno ct
        INNER JOIN Sede s
            ON ct.ID_Sede = s.ID_Sede
        INNER JOIN Usuario ua
            ON ct.ID_Usuario_Apertura = ua.ID_Usuario
        INNER JOIN Empleado ea
            ON ua.ID_Empleado = ea.ID_Empleado
        LEFT JOIN Usuario uc
            ON ct.ID_Usuario_Cierre = uc.ID_Usuario
        LEFT JOIN Empleado ec
            ON uc.ID_Empleado = ec.ID_Empleado
        WHERE (@ID_Sede IS NULL OR ct.ID_Sede = @ID_Sede)
            AND ct.Fec_Apertura >= @Desde
            AND ct.Fec_Apertura < @Hasta
        ORDER BY ct.Fec_Apertura DESC,
                 ct.ID_Caja_Turno DESC";

            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd =
                    new SqlCommand(query, connection))
                {
                    cmd.Parameters.Add(
                        "@ID_Sede", SqlDbType.VarChar, 20).Value =
                        (object)idSede ?? DBNull.Value;

                    cmd.Parameters.AddWithValue(
                        "@Desde", desde.Date);

                    cmd.Parameters.AddWithValue(
                        "@Hasta", hasta.Date.AddDays(1));

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al cargar el historial de caja: "
                    + ex.Message, ex);
            }
        }


        // Mantiene la precision monetaria de Caja_Turno
        private static void Agregar_Monto(
            SqlCommand cmd, string nombre, decimal monto)
        {
            SqlParameter parametro =
                cmd.Parameters.Add(nombre, SqlDbType.Decimal);

            parametro.Precision = 12;
            parametro.Scale = 2;
            parametro.Value = monto;
        }
    }
}
