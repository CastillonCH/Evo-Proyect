using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ENTIDADES;
using NEGOCIO;

namespace DATOS
{
    public class DATOS_MERMA : IMermaRepositorio
    {
        public DataTable Cargar_Mermas(string idSede)
        {
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand("usp_Listar_Mermas", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID_Sede", string.IsNullOrWhiteSpace(idSede) ? (object)DBNull.Value : idSede);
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
                throw new Exception("Error al cargar el historial de mermas: " + ex.Message, ex);
            }
        }

        public List<ENTIDAD_MERMA> Listar_Mermas(string idSede)
        {
            List<ENTIDAD_MERMA> lista = new List<ENTIDAD_MERMA>();
            DataTable dt = Cargar_Mermas(idSede);

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new ENTIDAD_MERMA
                {
                    ID_Merma = row["ID_Merma"].ToString(),
                    Fecha_Merma = row["Fecha_Merma"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["Fecha_Merma"]),
                    ID_Sede = row["ID_Sede"].ToString(),
                    Nom_Sede = row["Nom_Sede"].ToString(),
                    ID_Insumo = row["ID_Insumo"].ToString(),
                    Nom_Insumo = row["Nom_Insumo"].ToString(),
                    Unidad = row["Unidad"] == DBNull.Value ? string.Empty : row["Unidad"].ToString(),
                    Cantidad = row["Cantidad"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Cantidad"]),
                    Motivo = row["Motivo"].ToString(),
                    Comentario = row["Comentario"] == DBNull.Value ? string.Empty : row["Comentario"].ToString(),
                    ID_Usuario = row["ID_Usuario"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ID_Usuario"])
                });
            }

            return lista;
        }

        public string Registrar_Merma(ENTIDAD_MERMA merma)
        {
            try
            {
                using (SqlConnection connection = CONEXION.Crear())
                {
                    using (SqlCommand cmd = new SqlCommand("usp_Registrar_Merma", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID_Sede", merma.ID_Sede);
                        cmd.Parameters.AddWithValue("@ID_Insumo", merma.ID_Insumo);
                        cmd.Parameters.AddWithValue("@Cantidad", merma.Cantidad);
                        cmd.Parameters.AddWithValue("@Motivo", merma.Motivo);
                        cmd.Parameters.AddWithValue("@Comentario", string.IsNullOrWhiteSpace(merma.Comentario) ? (object)DBNull.Value : merma.Comentario.Trim());
                        cmd.Parameters.AddWithValue("@ID_Usuario", merma.ID_Usuario.HasValue ? (object)merma.ID_Usuario.Value : DBNull.Value);

                        SqlParameter paramNuevoId = new SqlParameter("@Nuevo_ID", SqlDbType.VarChar, 20)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(paramNuevoId);

                        connection.Open();
                        cmd.ExecuteNonQuery();

                        string nuevoId = paramNuevoId.Value == null || paramNuevoId.Value == DBNull.Value
                            ? string.Empty
                            : paramNuevoId.Value.ToString();
                        merma.ID_Merma = nuevoId;
                        return nuevoId;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se registró la merma: " + ex.Message, ex);
            }
        }
    }
}