using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datMateriaPrima
    {
        #region singleton
        private static readonly datMateriaPrima _instancia = new datMateriaPrima();
        public static datMateriaPrima Instancia
        {
            get { return datMateriaPrima._instancia; }
        }
        #endregion

        public List<entMateriaPrima> Listar(bool incluirInactivos = false)
        {
            List<entMateriaPrima> lista = new List<entMateriaPrima>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_MateriaPrima_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IncluirInactivos", incluirInactivos);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(Mapear(dr));
                    }
                }
            }
            return lista;
        }

        public List<entMateriaPrima> Buscar(string texto, bool incluirInactivos = false)
        {
            List<entMateriaPrima> lista = new List<entMateriaPrima>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_MateriaPrima_Buscar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Texto", string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());
                cmd.Parameters.AddWithValue("@IncluirInactivos", incluirInactivos);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(Mapear(dr));
                    }
                }
            }
            return lista;
        }

        public bool Insertar(entMateriaPrima ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_MateriaPrima_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@UnidadMedida", ent.UnidadMedida.Trim());
                cmd.Parameters.AddWithValue("@StockMinimo", ent.StockMinimo);

                SqlParameter paramId = new SqlParameter("@IdMateriaPrima", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdMateriaPrima = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdMateriaPrima > 0;
            }
        }

        public bool Actualizar(entMateriaPrima ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_MateriaPrima_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMateriaPrima", ent.IdMateriaPrima);
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@UnidadMedida", ent.UnidadMedida.Trim());
                cmd.Parameters.AddWithValue("@StockMinimo", ent.StockMinimo);
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idMateriaPrima)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_MateriaPrima_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMateriaPrima", idMateriaPrima);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entMateriaPrima Mapear(SqlDataReader dr)
        {
            return new entMateriaPrima
            {
                IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                Codigo = Convert.ToString(dr["Codigo"]),
                Nombre = Convert.ToString(dr["Nombre"]),
                UnidadMedida = Convert.ToString(dr["UnidadMedida"]),
                StockMinimo = Convert.ToDecimal(dr["StockMinimo"]),
                StockActual = Convert.ToDecimal(dr["StockActual"]),
                RequiereReposicion = Convert.ToBoolean(dr["RequiereReposicion"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
