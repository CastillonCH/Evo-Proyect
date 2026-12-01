using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ENTIDADES;
using NEGOCIO;

namespace DATOS
{
    public class DATOS_ORDEN_COMPRA : IOrdenCompraRepositorio
    {
        public DataTable Cargar_Ordenes(string idSede, string estado)
        {
            const string query =
                "SELECT a.ID_Abastecimiento, a.Fecha_Abastecimiento, s.Nom_Sede AS Sede, " +
                "       ISNULL(p.Nom_Proveedor, 'Sin proveedor') AS Proveedor, " +
                "       a.Estado, a.Fecha_Recepcion, " +
                "       (SELECT COUNT(*) FROM Detalle_Abastecimiento d WHERE d.ID_Abastecimiento = a.ID_Abastecimiento) AS Items, " +
                "       ISNULL((SELECT SUM(d.Cantidad * d.Precio_Unitario) FROM Detalle_Abastecimiento d WHERE d.ID_Abastecimiento = a.ID_Abastecimiento), 0) AS Total, " +
                "       ISNULL(a.Comentario, '') AS Comentario " +
                "FROM Abastecimiento a " +
                "INNER JOIN Sede s ON a.ID_Sede = s.ID_Sede " +
                "LEFT JOIN Proveedor p ON a.ID_Proveedor = p.ID_Proveedor " +
                "WHERE (@ID_Sede IS NULL OR a.ID_Sede = @ID_Sede) " +
                "  AND (@Estado = 'Todos' OR a.Estado = @Estado) " +
                "ORDER BY a.Fecha_Abastecimiento DESC, a.ID_Abastecimiento DESC";

            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ID_Sede", string.IsNullOrEmpty(idSede) ? (object)DBNull.Value : idSede);
                    cmd.Parameters.AddWithValue("@Estado", string.IsNullOrEmpty(estado) ? "Todos" : estado);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar las órdenes de compra: " + ex.Message, ex);
            }
        }

        public DataTable Cargar_Detalle_Orden(string idAbastecimiento)
        {
            const string query =
                "SELECT d.ID_Insumo, i.Nombre AS Insumo, ISNULL(um.Nom_Unidad_Medida, '') AS Unidad, " +
                "       d.Cantidad, d.Precio_Unitario, (d.Cantidad * d.Precio_Unitario) AS Subtotal " +
                "FROM Detalle_Abastecimiento d " +
                "INNER JOIN Insumo i ON d.ID_Insumo = i.ID_Insumo " +
                "LEFT JOIN Unidad_Medida um ON i.ID_Unidad_Medida = um.ID_Unidad_Medida " +
                "WHERE d.ID_Abastecimiento = @ID_Abastecimiento " +
                "ORDER BY i.Nombre";

            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar el detalle de la orden: " + ex.Message, ex);
            }
        }

        // Sugiere automáticamente todos los insumos bajo el stock mínimo de la sede
        public List<ENTIDAD_DETALLE_ABASTECIMIENTO> Sugerir_Insumos_Bajo_Minimo(string idSede)
        {
            const string query =
                "SELECT inv.ID_Insumo, i.Nombre, ISNULL(um.Nom_Unidad_Medida, '') AS Unidad, " +
                "       ISNULL(inv.Cant_Total, 0) AS Stock_Actual, inv.Stock_Minimo, " +
                "       ISNULL(i.Precio_Unitario, 0) AS Precio_Unitario " +
                "FROM Inventario inv " +
                "INNER JOIN Insumo i ON inv.ID_Insumo = i.ID_Insumo " +
                "LEFT JOIN Unidad_Medida um ON i.ID_Unidad_Medida = um.ID_Unidad_Medida " +
                "WHERE inv.ID_Sede = @ID_Sede AND ISNULL(inv.Cant_Total, 0) < inv.Stock_Minimo " +
                "ORDER BY (inv.Stock_Minimo - ISNULL(inv.Cant_Total, 0)) DESC, i.Nombre";

            try
            {
                List<ENTIDAD_DETALLE_ABASTECIMIENTO> lista = new List<ENTIDAD_DETALLE_ABASTECIMIENTO>();
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ID_Sede", idSede);
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            decimal actual = Convert.ToDecimal(dr["Stock_Actual"]);
                            decimal minimo = Convert.ToDecimal(dr["Stock_Minimo"]);
                            // Sugiere reponer hasta el doble del mínimo para tener margen operativo
                            int sugerido = (int)Math.Max(1m, Math.Ceiling((minimo * 2m) - actual));

                            lista.Add(new ENTIDAD_DETALLE_ABASTECIMIENTO
                            {
                                ID_Insumo = dr["ID_Insumo"].ToString(),
                                Nom_Insumo = dr["Nombre"].ToString(),
                                Unidad = dr["Unidad"].ToString(),
                                Stock_Actual = actual,
                                Stock_Minimo = minimo,
                                Cantidad = sugerido,
                                Precio_Unitario = Convert.ToDecimal(dr["Precio_Unitario"])
                            });
                        }
                    }
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar insumos bajo el mínimo: " + ex.Message, ex);
            }
        }

        // Crea la orden en estado 'Pendiente' SIN incrementar aún el Inventario
        public void Crear_Orden_Compra(ENTIDAD_ABASTECIMIENTO orden)
        {
            using (SqlConnection connection = CONEXION.Crear())
            {
                connection.Open();
                SqlTransaction transaccion = connection.BeginTransaction();
                try
                {
                    string idAbastecimiento = GeneradorCodigo.Siguiente(
                        CONEXION.Ultimo_Codigo(connection, transaccion, "Abastecimiento", "ID_Abastecimiento", "AB", 5), "AB", 5);
                    string ultimoDetalle = CONEXION.Ultimo_Codigo(connection, transaccion, "Detalle_Abastecimiento", "ID_Detalle", "DA", 5);

                    const string queryCabecera =
                        "INSERT INTO Abastecimiento (ID_Abastecimiento, Fecha_Abastecimiento, ID_Sede, ID_Proveedor, Estado, Comentario) " +
                        "VALUES (@ID, @Fecha, @ID_Sede, @ID_Proveedor, 'Pendiente', @Comentario)";

                    using (SqlCommand cmd = new SqlCommand(queryCabecera, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID", idAbastecimiento);
                        cmd.Parameters.AddWithValue("@Fecha", orden.Fecha_Abastecimiento);
                        cmd.Parameters.AddWithValue("@ID_Sede", orden.ID_Sede);
                        cmd.Parameters.AddWithValue("@ID_Proveedor", orden.ID_Proveedor);
                        cmd.Parameters.AddWithValue("@Comentario", string.IsNullOrWhiteSpace(orden.Comentario) ? (object)DBNull.Value : orden.Comentario.Trim());
                        cmd.ExecuteNonQuery();
                    }

                    const string queryDetalle =
                        "INSERT INTO Detalle_Abastecimiento (ID_Detalle, ID_Abastecimiento, ID_Insumo, Cantidad, Precio_Unitario, ID_Proveedor, Comentario) " +
                        "VALUES (@ID_Detalle, @ID_Abastecimiento, @ID_Insumo, @Cantidad, @Precio, @ID_Proveedor, @Comentario)";

                    foreach (ENTIDAD_DETALLE_ABASTECIMIENTO detalle in orden.Detalles)
                    {
                        string idDetalle = GeneradorCodigo.Siguiente(ultimoDetalle, "DA", 5);
                        ultimoDetalle = idDetalle;

                        using (SqlCommand cmd = new SqlCommand(queryDetalle, connection, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@ID_Detalle", idDetalle);
                            cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                            cmd.Parameters.AddWithValue("@ID_Insumo", detalle.ID_Insumo);
                            cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                            cmd.Parameters.AddWithValue("@Precio", detalle.Precio_Unitario);
                            cmd.Parameters.AddWithValue("@ID_Proveedor", orden.ID_Proveedor);
                            cmd.Parameters.AddWithValue("@Comentario", string.IsNullOrWhiteSpace(orden.Comentario) ? (object)DBNull.Value : orden.Comentario.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaccion.Commit();
                    orden.ID_Abastecimiento = idAbastecimiento;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("No se pudo crear la orden de compra: " + ex.Message, ex);
                }
            }
        }

        // Ejecuta el SP que marca Recibida y suma el stock al Inventario en una transacción
        public void Marcar_Recibida(string idAbastecimiento)
        {
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd = new SqlCommand("dbo.sp_RecibirOrdenCompra", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo recibir la orden de compra: " + ex.Message, ex);
            }
        }

        public void Anular_Orden(string idAbastecimiento)
        {
            const string query =
                "UPDATE Abastecimiento SET Estado = 'Anulada' " +
                "WHERE ID_Abastecimiento = @ID AND Estado = 'Pendiente'";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ID", idAbastecimiento);
                    connection.Open();
                    int filas = cmd.ExecuteNonQuery();
                    if (filas == 0)
                        throw new InvalidOperationException("Solo se pueden anular órdenes en estado Pendiente.");
                }
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo anular la orden de compra: " + ex.Message, ex);
            }
        }
    }
}
