using System;
using System.Data;
using System.Data.SqlClient;
using ENTIDADES;
using NEGOCIO;

namespace DATOS
{
    public class DATOS_PROVEEDOR : IProveedorRepositorio
    {
        public DataTable Cargar_Proveedores()
        {
            const string query =
                "SELECT ID_Proveedor, Nom_Proveedor, Dir_Proveedor, Tel_Proveedor, Email " +
                "FROM Proveedor ORDER BY Nom_Proveedor";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlDataAdapter da = new SqlDataAdapter(query, connection))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar los proveedores: " + ex.Message, ex);
            }
        }

        public void Insertar_Proveedor(ENTIDAD_PROVEEDOR proveedor)
        {
            using (SqlConnection connection = CONEXION.Crear())
            {
                connection.Open();
                SqlTransaction transaccion = connection.BeginTransaction();
                try
                {
                    string ultimo = CONEXION.Ultimo_Codigo(connection, transaccion, "Proveedor", "ID_Proveedor", "PR", 3);
                    string nuevoId = GeneradorCodigo.Siguiente(ultimo, "PR", 3);

                    const string query =
                        "INSERT INTO Proveedor (ID_Proveedor, Nom_Proveedor, Dir_Proveedor, Tel_Proveedor, Email) " +
                        "VALUES (@ID, @Nombre, @Direccion, @Telefono, @Email)";

                    using (SqlCommand cmd = new SqlCommand(query, connection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@ID", nuevoId);
                        cmd.Parameters.AddWithValue("@Nombre", proveedor.Nom_Proveedor);
                        cmd.Parameters.AddWithValue("@Direccion", (object)proveedor.Dir_Proveedor ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Telefono", (object)proveedor.Tel_Proveedor ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", (object)proveedor.Email ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    proveedor.ID_Proveedor = nuevoId;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("No se pudo registrar el proveedor: " + ex.Message, ex);
                }
            }
        }

        public void Actualizar_Proveedor(ENTIDAD_PROVEEDOR proveedor)
        {
            const string query =
                "UPDATE Proveedor " +
                "SET Nom_Proveedor = @Nombre, Dir_Proveedor = @Direccion, Tel_Proveedor = @Telefono, Email = @Email " +
                "WHERE ID_Proveedor = @ID";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ID", proveedor.ID_Proveedor);
                    cmd.Parameters.AddWithValue("@Nombre", proveedor.Nom_Proveedor);
                    cmd.Parameters.AddWithValue("@Direccion", (object)proveedor.Dir_Proveedor ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", (object)proveedor.Tel_Proveedor ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)proveedor.Email ?? DBNull.Value);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo actualizar el proveedor: " + ex.Message, ex);
            }
        }

        public void Eliminar_Proveedor(string idProveedor)
        {
            const string query = "DELETE FROM Proveedor WHERE ID_Proveedor = @ID";
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ID", idProveedor);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    throw new InvalidOperationException("No se puede eliminar el proveedor porque tiene órdenes de compra o abastecimientos asociados.");
                throw new Exception("No se pudo eliminar el proveedor: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo eliminar el proveedor: " + ex.Message, ex);
            }
        }
    }
}
