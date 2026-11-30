using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datTransportista
    {
        #region singleton
        private static readonly datTransportista _instancia = new datTransportista();
        public static datTransportista Instancia
        {
            get { return datTransportista._instancia; }
        }
        #endregion

        public List<entTransportista> Listar(bool incluirInactivos = false)
        {
            List<entTransportista> lista = new List<entTransportista>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Transportista_Listar", cn))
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

        public List<entTransportista> Buscar(string texto, bool incluirInactivos = false)
        {
            List<entTransportista> lista = new List<entTransportista>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Transportista_Buscar", cn))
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

        public bool Insertar(entTransportista ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Transportista_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Ruc", ent.Ruc.Trim());
                cmd.Parameters.AddWithValue("@RazonSocial", ent.RazonSocial.Trim());
                cmd.Parameters.AddWithValue("@LicenciaConducir", ent.LicenciaConducir.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());

                SqlParameter paramId = new SqlParameter("@IdTransportista", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdTransportista = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdTransportista > 0;
            }
        }

        public bool Actualizar(entTransportista ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Transportista_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdTransportista", ent.IdTransportista);
                cmd.Parameters.AddWithValue("@Ruc", ent.Ruc.Trim());
                cmd.Parameters.AddWithValue("@RazonSocial", ent.RazonSocial.Trim());
                cmd.Parameters.AddWithValue("@LicenciaConducir", ent.LicenciaConducir.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idTransportista)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Transportista_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdTransportista", idTransportista);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entTransportista Mapear(SqlDataReader dr)
        {
            return new entTransportista
            {
                IdTransportista = Convert.ToInt32(dr["IdTransportista"]),
                Ruc = Convert.ToString(dr["Ruc"]),
                RazonSocial = Convert.ToString(dr["RazonSocial"]),
                LicenciaConducir = Convert.ToString(dr["LicenciaConducir"]),
                Telefono = dr["Telefono"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Telefono"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
