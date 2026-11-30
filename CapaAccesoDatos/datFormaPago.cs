using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datFormaPago
    {
        #region singleton
        private static readonly datFormaPago _instancia = new datFormaPago();
        public static datFormaPago Instancia
        {
            get { return datFormaPago._instancia; }
        }
        #endregion

        public List<entFormaPago> Listar(bool incluirInactivos = false)
        {
            List<entFormaPago> lista = new List<entFormaPago>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormaPago_Listar", cn))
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

        public List<entFormaPago> Buscar(string texto, bool incluirInactivos = false)
        {
            List<entFormaPago> lista = new List<entFormaPago>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormaPago_Buscar", cn))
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

        public bool Insertar(entFormaPago ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormaPago_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Descripcion", ent.Descripcion.Trim());
                cmd.Parameters.AddWithValue("@DiasCredito", ent.DiasCredito);

                SqlParameter paramId = new SqlParameter("@IdFormaPago", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdFormaPago = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdFormaPago > 0;
            }
        }

        public bool Actualizar(entFormaPago ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormaPago_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdFormaPago", ent.IdFormaPago);
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Descripcion", ent.Descripcion.Trim());
                cmd.Parameters.AddWithValue("@DiasCredito", ent.DiasCredito);
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idFormaPago)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormaPago_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdFormaPago", idFormaPago);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entFormaPago Mapear(SqlDataReader dr)
        {
            return new entFormaPago
            {
                IdFormaPago = Convert.ToInt32(dr["IdFormaPago"]),
                Codigo = Convert.ToString(dr["Codigo"]),
                Descripcion = Convert.ToString(dr["Descripcion"]),
                DiasCredito = Convert.ToInt32(dr["DiasCredito"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
