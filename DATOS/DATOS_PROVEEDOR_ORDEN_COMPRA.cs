using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ENTIDADES;
using NEGOCIO;

namespace DATOS
{
    public class DATOS_PROVEEDOR_ORDEN_COMPRA : IProveedorOrdenCompraRepositorio
    {
        public DataTable Listar_Proveedores()
        {
            string query = "SELECT ID_Proveedor, Nom_Proveedor, Dir_Proveedor, Tel_Proveedor, Email " +
                           "FROM Proveedor ORDER BY Nom_Proveedor";
            return Cargar_Tabla(query, "los proveedores");
        }

        public void Guardar_Proveedor(ENTIDAD_PROVEEDOR proveedor)
        {
            using (SqlConnection connection = CONEXION.Crear())
            {
                connection.Open();
                SqlTransaction transaccion = connection.BeginTransaction();
                try
                {
                    string nuevoId = GeneradorCodigo.Siguiente(
                        CONEXION.Ultimo_Codigo(connection, transaccion, "Proveedor", "ID_Proveedor", "PR", 5), "PR", 5);

                    string query = "INSERT INTO Proveedor (ID_Proveedor, Nom_Proveedor, Dir_Proveedor, Tel_Proveedor, Email) " +
                                   "VALUES (@ID_Proveedor, @Nom_Proveedor, @Dir_Proveedor, @Tel_Proveedor, @Email)";

                    using (SqlCommand cmd = new SqlCommand(query, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID_Proveedor", nuevoId);
                        cmd.Parameters.AddWithValue("@Nom_Proveedor", proveedor.Nom_Proveedor);
                        cmd.Parameters.AddWithValue("@Dir_Proveedor", (object)proveedor.Dir_Proveedor ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Tel_Proveedor", (object)proveedor.Tel_Proveedor ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", (object)proveedor.Email ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    proveedor.ID_Proveedor = nuevoId;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("No se pudo guardar el proveedor: " + ex.Message, ex);
                }
            }
        }

        public void Actualizar_Proveedor(ENTIDAD_PROVEEDOR proveedor)
        {
            string query = "UPDATE Proveedor SET Nom_Proveedor = @Nom_Proveedor, Dir_Proveedor = @Dir_Proveedor, " +
                           "Tel_Proveedor = @Tel_Proveedor, Email = @Email WHERE ID_Proveedor = @ID_Proveedor";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@ID_Proveedor", proveedor.ID_Proveedor);
                        cmd.Parameters.AddWithValue("@Nom_Proveedor", proveedor.Nom_Proveedor);
                        cmd.Parameters.AddWithValue("@Dir_Proveedor", (object)proveedor.Dir_Proveedor ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Tel_Proveedor", (object)proveedor.Tel_Proveedor ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", (object)proveedor.Email ?? DBNull.Value);
                        connection.Open();
                        int filas = cmd.ExecuteNonQuery();
                        if (filas == 0)
                            throw new Exception("No se encontró el proveedor indicado.");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo actualizar el proveedor: " + ex.Message, ex);
            }
        }

        public void Eliminar_Proveedor(string idProveedor)
        {
            string query = "DELETE FROM Proveedor WHERE ID_Proveedor = @ID_Proveedor";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@ID_Proveedor", idProveedor);
                        connection.Open();
                        int filas = cmd.ExecuteNonQuery();
                        if (filas == 0)
                            throw new Exception("No se encontró el proveedor a eliminar.");
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new Exception("No se puede eliminar el proveedor porque tiene órdenes de compra o registros asociados.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo eliminar el proveedor: " + ex.Message, ex);
            }
        }

        public DataTable Listar_Insumos_Bajo_Stock(string idSede)
        {
            string query =
                "SELECT inv.ID_Insumo, i.Nombre AS Nom_Insumo, ISNULL(um.Nom_Unidad_Medida, '') AS Unidad, " +
                "ISNULL(inv.Cant_Total, 0) AS Cant_Actual, ISNULL(inv.Stock_Minimo, 0) AS Stock_Minimo, " +
                "CASE WHEN (ISNULL(inv.Stock_Minimo, 0) * 2) - ISNULL(inv.Cant_Total, 0) > 0 " +
                "     THEN (ISNULL(inv.Stock_Minimo, 0) * 2) - ISNULL(inv.Cant_Total, 0) ELSE 1 END AS Cantidad_Sugerida, " +
                "ISNULL(i.Precio_Unitario, 0) AS Precio_Unitario " +
                "FROM Inventario inv " +
                "INNER JOIN Insumo i ON inv.ID_Insumo = i.ID_Insumo " +
                "LEFT JOIN Unidad_Medida um ON i.ID_Unidad_Medida = um.ID_Unidad_Medida " +
                "WHERE inv.ID_Sede = @ID_Sede AND ISNULL(inv.Cant_Total, 0) < ISNULL(inv.Stock_Minimo, 0) " +
                "ORDER BY i.Nombre";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@ID_Sede", idSede);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar insumos bajo stock mínimo: " + ex.Message, ex);
            }
        }

        public List<ENTIDAD_DETALLE_ABASTECIMIENTO> Calcular_Sugerencia_Orden(string idSede)
        {
            DataTable dt = Listar_Insumos_Bajo_Stock(idSede);
            List<ENTIDAD_DETALLE_ABASTECIMIENTO> sugerencia = new List<ENTIDAD_DETALLE_ABASTECIMIENTO>();

            foreach (DataRow row in dt.Rows)
            {
                sugerencia.Add(new ENTIDAD_DETALLE_ABASTECIMIENTO
                {
                    ID_Insumo = row["ID_Insumo"].ToString(),
                    Nom_Insumo = row["Nom_Insumo"].ToString(),
                    Cantidad = row["Cantidad_Sugerida"] == DBNull.Value ? 1 : Convert.ToInt32(row["Cantidad_Sugerida"]),
                    Precio_Unitario = row["Precio_Unitario"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Precio_Unitario"])
                });
            }

            return sugerencia;
        }

        public DataTable Listar_Ordenes_Compra(string idSede, string estado)
        {
            string query =
                "SELECT a.ID_Abastecimiento, a.Fecha_Abastecimiento, a.ID_Sede, s.Nom_Sede, " +
                "a.ID_Proveedor, ISNULL(p.Nom_Proveedor, 'Sin proveedor') AS Nom_Proveedor, " +
                "ISNULL(a.Estado, 'Recibida') AS Estado, " +
                "ISNULL(SUM(da.Cantidad * da.Precio_Unitario), 0) AS Total_Orden " +
                "FROM Abastecimiento a " +
                "LEFT JOIN Sede s ON a.ID_Sede = s.ID_Sede " +
                "LEFT JOIN Proveedor p ON a.ID_Proveedor = p.ID_Proveedor " +
                "LEFT JOIN Detalle_Abastecimiento da ON a.ID_Abastecimiento = da.ID_Abastecimiento " +
                "WHERE (@ID_Sede IS NULL OR a.ID_Sede = @ID_Sede) " +
                "  AND (@Estado IS NULL OR ISNULL(a.Estado, 'Recibida') = @Estado) " +
                "GROUP BY a.ID_Abastecimiento, a.Fecha_Abastecimiento, a.ID_Sede, s.Nom_Sede, a.ID_Proveedor, p.Nom_Proveedor, a.Estado " +
                "ORDER BY a.Fecha_Abastecimiento DESC, a.ID_Abastecimiento DESC";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@ID_Sede", (object)idSede ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Estado", (object)estado ?? DBNull.Value);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar las órdenes de compra: " + ex.Message, ex);
            }
        }

        public DataTable Obtener_Detalle_Orden(string idAbastecimiento)
        {
            string query =
                "SELECT da.ID_Detalle, da.ID_Insumo, i.Nombre AS Nom_Insumo, da.Cantidad, da.Precio_Unitario, " +
                "(da.Cantidad * da.Precio_Unitario) AS Subtotal " +
                "FROM Detalle_Abastecimiento da " +
                "INNER JOIN Insumo i ON da.ID_Insumo = i.ID_Insumo " +
                "WHERE da.ID_Abastecimiento = @ID_Abastecimiento " +
                "ORDER BY da.ID_Detalle";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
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
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el detalle de la orden: " + ex.Message, ex);
            }
        }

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

                    string queryCabecera =
                        "INSERT INTO Abastecimiento (ID_Abastecimiento, Fecha_Abastecimiento, ID_Sede, ID_Proveedor, Estado) " +
                        "VALUES (@ID_Abastecimiento, @Fecha, @ID_Sede, @ID_Proveedor, 'Pendiente')";

                    using (SqlCommand cmd = new SqlCommand(queryCabecera, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                        cmd.Parameters.AddWithValue("@Fecha", orden.Fecha_Abastecimiento);
                        cmd.Parameters.AddWithValue("@ID_Sede", orden.ID_Sede);
                        cmd.Parameters.AddWithValue("@ID_Proveedor", orden.ID_Proveedor);
                        cmd.ExecuteNonQuery();
                    }

                    foreach (ENTIDAD_DETALLE_ABASTECIMIENTO det in orden.Detalles)
                    {
                        string idDetalle = GeneradorCodigo.Siguiente(ultimoDetalle, "DA", 5);
                        ultimoDetalle = idDetalle;

                        string queryDetalle =
                            "INSERT INTO Detalle_Abastecimiento (ID_Detalle, ID_Abastecimiento, ID_Insumo, Cantidad, Precio_Unitario, ID_Proveedor, Comentario) " +
                            "VALUES (@ID_Detalle, @ID_Abastecimiento, @ID_Insumo, @Cantidad, @Precio, @ID_Proveedor, @Comentario)";

                        using (SqlCommand cmd = new SqlCommand(queryDetalle, connection, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@ID_Detalle", idDetalle);
                            cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                            cmd.Parameters.AddWithValue("@ID_Insumo", det.ID_Insumo);
                            cmd.Parameters.AddWithValue("@Cantidad", det.Cantidad);
                            cmd.Parameters.AddWithValue("@Precio", det.Precio_Unitario);
                            cmd.Parameters.AddWithValue("@ID_Proveedor", orden.ID_Proveedor);
                            cmd.Parameters.AddWithValue("@Comentario", (object)orden.Comentario ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaccion.Commit();
                    orden.ID_Abastecimiento = idAbastecimiento;
                    orden.Estado = "Pendiente";
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("No se pudo crear la orden de compra: " + ex.Message, ex);
                }
            }
        }

        public void Marcar_Orden_Recibida(string idAbastecimiento)
        {
            using (SqlConnection connection = CONEXION.Crear())
            {
                connection.Open();
                SqlTransaction transaccion = connection.BeginTransaction();
                try
                {
                    string idSede = null;
                    string estadoActual = null;

                    string queryConsulta =
                        "SELECT ID_Sede, ISNULL(Estado, 'Recibida') AS Estado " +
                        "FROM Abastecimiento WHERE ID_Abastecimiento = @ID_Abastecimiento";

                    using (SqlCommand cmd = new SqlCommand(queryConsulta, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                                throw new Exception("No se encontró la orden de compra indicada.");

                            idSede = dr["ID_Sede"].ToString();
                            estadoActual = dr["Estado"].ToString();
                        }
                    }

                    if (!string.Equals(estadoActual, "Pendiente", StringComparison.OrdinalIgnoreCase))
                        throw new Exception("Solo se pueden marcar como recibidas las órdenes en estado Pendiente.");

                    string queryActualizarEstado =
                        "UPDATE Abastecimiento SET Estado = 'Recibida' WHERE ID_Abastecimiento = @ID_Abastecimiento";
                    using (SqlCommand cmd = new SqlCommand(queryActualizarEstado, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                        cmd.ExecuteNonQuery();
                    }

                    string querySumarStock =
                        "UPDATE inv SET inv.Cant_Total = ISNULL(inv.Cant_Total, 0) + da.Cantidad " +
                        "FROM Inventario inv " +
                        "INNER JOIN Detalle_Abastecimiento da ON da.ID_Insumo = inv.ID_Insumo " +
                        "WHERE da.ID_Abastecimiento = @ID_Abastecimiento AND inv.ID_Sede = @ID_Sede; " +
                        "INSERT INTO Inventario (ID_Sede, ID_Insumo, Cant_Total) " +
                        "SELECT @ID_Sede, da.ID_Insumo, da.Cantidad " +
                        "FROM Detalle_Abastecimiento da " +
                        "WHERE da.ID_Abastecimiento = @ID_Abastecimiento " +
                        "  AND NOT EXISTS (SELECT 1 FROM Inventario inv WHERE inv.ID_Sede = @ID_Sede AND inv.ID_Insumo = da.ID_Insumo);";

                    using (SqlCommand cmd = new SqlCommand(querySumarStock, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID_Abastecimiento", idAbastecimiento);
                        cmd.Parameters.AddWithValue("@ID_Sede", idSede);
                        cmd.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("No se pudo marcar la orden como recibida: " + ex.Message, ex);
                }
            }
        }

        private DataTable Cargar_Tabla(string query, string descripcion)
        {
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar " + descripcion + ": " + ex.Message, ex);
            }
        }
    }
}
