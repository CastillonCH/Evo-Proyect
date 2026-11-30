using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ENTIDADES;
using NEGOCIO;

namespace DATOS
{
    // Libro de Reclamaciones sobre la tabla Queja (columnas en 03_libro_reclamaciones.sql)
    public class DATOS_RECLAMO : IReclamoRepositorio
    {
        public DataTable Cargar_Sedes()
        {
            string query = "SELECT ID_Sede, Nom_Sede FROM Sede ORDER BY ID_Sede";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(query, connection))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar las sedes: " + ex.Message, ex);
            }
        }

        // El comprobante muestra el código de venta y el de pedido: se acepta cualquiera de los dos
        public ENTIDAD_VENTA_RECLAMO Buscar_Venta(string codigo)
        {
            string queryVenta = "SELECT v.ID_Venta, v.ID_Pedido, v.Fec_Venta, v.Monto_Total, v.Tipo_Comprobante, s.Nom_Sede, " +
                                "c.ID_Cliente, c.Nom_Cliente, c.Ape_Cliente, c.Tel_Cliente, c.Email " +
                                "FROM Venta v " +
                                "INNER JOIN Pedido p ON p.ID_Pedido = v.ID_Pedido " +
                                "LEFT JOIN Cliente c ON c.ID_Cliente = p.ID_Cliente " +
                                "LEFT JOIN Sede s ON s.ID_Sede = v.ID_Sede " +
                                "WHERE v.ID_Venta = @Codigo OR v.ID_Pedido = @Codigo";
            string queryProductos = "SELECT dv.ID_Detalle_Venta, pl.Nom_Plato, dv.Cant, dv.Precio " +
                                    "FROM Detalle_Venta dv INNER JOIN Plato pl ON pl.ID_Plato = dv.ID_Plato " +
                                    "WHERE dv.ID_Venta = @ID_Venta ORDER BY dv.ID_Detalle_Venta";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    connection.Open();
                    ENTIDAD_VENTA_RECLAMO venta = null;

                    using (SqlCommand cmd = new SqlCommand(queryVenta, connection))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string idCliente = dr["ID_Cliente"].ToString();
                                string telefono = dr["Tel_Cliente"].ToString();
                                venta = new ENTIDAD_VENTA_RECLAMO
                                {
                                    ID_Venta = dr["ID_Venta"].ToString(),
                                    ID_Pedido = dr["ID_Pedido"].ToString(),
                                    Fec_Venta = Convert.ToDateTime(dr["Fec_Venta"]),
                                    Monto_Total = Convert.ToDecimal(dr["Monto_Total"]),
                                    Tipo_Comprobante = dr["Tipo_Comprobante"].ToString(),
                                    Nom_Sede = dr["Nom_Sede"].ToString(),
                                    Es_Cliente_Varios = idCliente == "" || idCliente == "C0000",
                                    Cliente = (dr["Nom_Cliente"] + " " + dr["Ape_Cliente"]).Trim(),
                                    Contacto = telefono != "" ? telefono : dr["Email"].ToString()
                                };
                            }
                        }
                    }

                    if (venta == null)
                        return null;

                    using (SqlCommand cmd = new SqlCommand(queryProductos, connection))
                    {
                        cmd.Parameters.AddWithValue("@ID_Venta", venta.ID_Venta);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                venta.Productos.Add(new ENTIDAD_PRODUCTO_VENDIDO
                                {
                                    ID_Detalle_Venta = dr["ID_Detalle_Venta"].ToString(),
                                    Nom_Plato = dr["Nom_Plato"].ToString(),
                                    Cantidad = Convert.ToInt32(dr["Cant"]),
                                    Precio = Convert.ToDecimal(dr["Precio"])
                                });
                            }
                        }
                    }
                    return venta;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar la venta: " + ex.Message, ex);
            }
        }

        // Código correlativo LR00001 generado dentro de la transacción (dos cajas no repiten código)
        public string Registrar(ENTIDAD_RECLAMO reclamo)
        {
            string query = "INSERT INTO Queja (ID_Queja, ID_Venta, ID_Detalle_Venta, Tipo, Nom_Consumidor, Doc_Consumidor, " +
                           "Contacto_Consumidor, Comentario, Pedido_Consumidor, Fec_Queja, Estado) " +
                           "VALUES (@ID_Queja, @ID_Venta, @ID_Detalle_Venta, @Tipo, @Nom_Consumidor, @Doc_Consumidor, " +
                           "@Contacto_Consumidor, @Comentario, @Pedido_Consumidor, @Fec_Queja, @Estado)";
            using (SqlConnection connection = CONEXION.Crear())
            {
                connection.Open();
                SqlTransaction transaccion = connection.BeginTransaction();
                try
                {
                    string idReclamo = GeneradorCodigo.Siguiente(
                        CONEXION.Ultimo_Codigo(connection, transaccion, "Queja", "ID_Queja", "LR", 5), "LR", 5);

                    using (SqlCommand cmd = new SqlCommand(query, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID_Queja", idReclamo);
                        cmd.Parameters.AddWithValue("@ID_Venta", reclamo.ID_Venta);
                        cmd.Parameters.AddWithValue("@ID_Detalle_Venta", (object)reclamo.ID_Detalle_Venta ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Tipo", reclamo.Tipo);
                        cmd.Parameters.AddWithValue("@Nom_Consumidor", reclamo.Nom_Consumidor);
                        cmd.Parameters.AddWithValue("@Doc_Consumidor", reclamo.Doc_Consumidor);
                        cmd.Parameters.AddWithValue("@Contacto_Consumidor", reclamo.Contacto_Consumidor);
                        cmd.Parameters.AddWithValue("@Comentario", reclamo.Detalle);
                        cmd.Parameters.AddWithValue("@Pedido_Consumidor", reclamo.Pedido_Consumidor);
                        cmd.Parameters.AddWithValue("@Fec_Queja", reclamo.Fec_Registro);
                        cmd.Parameters.AddWithValue("@Estado", reclamo.Estado);
                        cmd.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return idReclamo;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("Error al registrar el reclamo: " + ex.Message, ex);
                }
            }
        }

        public List<ENTIDAD_RECLAMO> Cargar_Reclamos(string idSede, string estado)
        {
            string query = "SELECT q.ID_Queja, q.Fec_Queja, q.Tipo, q.Estado, q.ID_Venta, s.Nom_Sede, q.ID_Detalle_Venta, " +
                           "pl.Nom_Plato, q.Nom_Consumidor, q.Doc_Consumidor, q.Contacto_Consumidor, q.Comentario, " +
                           "q.Pedido_Consumidor, q.Respuesta, q.Fec_Respuesta " +
                           "FROM Queja q " +
                           "INNER JOIN Venta v ON v.ID_Venta = q.ID_Venta " +
                           "LEFT JOIN Sede s ON s.ID_Sede = v.ID_Sede " +
                           "LEFT JOIN Detalle_Venta dv ON dv.ID_Detalle_Venta = q.ID_Detalle_Venta " +
                           "LEFT JOIN Plato pl ON pl.ID_Plato = dv.ID_Plato " +
                           "WHERE (@ID_Sede IS NULL OR v.ID_Sede = @ID_Sede) AND (@Estado IS NULL OR q.Estado = @Estado) " +
                           "ORDER BY CASE q.Estado WHEN 'Pendiente' THEN 0 ELSE 1 END, q.Fec_Queja";
            try
            {
                List<ENTIDAD_RECLAMO> reclamos = new List<ENTIDAD_RECLAMO>();
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@ID_Sede", (object)idSede ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Estado", (object)estado ?? DBNull.Value);
                        connection.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                reclamos.Add(new ENTIDAD_RECLAMO
                                {
                                    ID_Reclamo = dr["ID_Queja"].ToString(),
                                    Fec_Registro = Convert.ToDateTime(dr["Fec_Queja"]),
                                    Tipo = dr["Tipo"].ToString(),
                                    Estado = dr["Estado"].ToString(),
                                    ID_Venta = dr["ID_Venta"].ToString(),
                                    Nom_Sede = dr["Nom_Sede"].ToString(),
                                    ID_Detalle_Venta = dr["ID_Detalle_Venta"] == DBNull.Value ? null : dr["ID_Detalle_Venta"].ToString(),
                                    Producto = dr["Nom_Plato"] == DBNull.Value ? "Toda la compra" : dr["Nom_Plato"].ToString(),
                                    Nom_Consumidor = dr["Nom_Consumidor"].ToString(),
                                    Doc_Consumidor = dr["Doc_Consumidor"].ToString(),
                                    Contacto_Consumidor = dr["Contacto_Consumidor"].ToString(),
                                    Detalle = dr["Comentario"].ToString(),
                                    Pedido_Consumidor = dr["Pedido_Consumidor"].ToString(),
                                    Respuesta = dr["Respuesta"].ToString(),
                                    Fec_Respuesta = dr["Fec_Respuesta"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Fec_Respuesta"])
                                });
                            }
                        }
                    }
                }
                return reclamos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar los reclamos: " + ex.Message, ex);
            }
        }

        // Solo actualiza si sigue Pendiente: evita que dos usuarios respondan el mismo reclamo
        public bool Responder(string idReclamo, string respuesta)
        {
            string query = "UPDATE Queja SET Respuesta = @Respuesta, Fec_Respuesta = GETDATE(), Estado = 'Atendido' " +
                           "WHERE ID_Queja = @ID_Queja AND Estado = 'Pendiente'";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Respuesta", respuesta);
                        cmd.Parameters.AddWithValue("@ID_Queja", idReclamo);
                        connection.Open();
                        return cmd.ExecuteNonQuery() == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al responder el reclamo: " + ex.Message, ex);
            }
        }
    }
}
