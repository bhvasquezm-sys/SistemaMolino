using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datUnidadVehicular
    {
        #region singleton
        private static readonly datUnidadVehicular _instancia = new datUnidadVehicular();
        public static datUnidadVehicular Instancia
        {
            get { return datUnidadVehicular._instancia; }
        }
        #endregion

        public List<entUnidadVehicular> Listar(bool incluirInactivos = false)
        {
            List<entUnidadVehicular> lista = new List<entUnidadVehicular>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UnidadVehicular_Listar", cn))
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

        public List<entUnidadVehicular> Buscar(string texto, int? idTransportista = null, bool incluirInactivos = false)
        {
            List<entUnidadVehicular> lista = new List<entUnidadVehicular>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UnidadVehicular_Buscar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Texto", string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());
                cmd.Parameters.AddWithValue("@IdTransportista", idTransportista.HasValue && idTransportista.Value > 0 ? (object)idTransportista.Value : DBNull.Value);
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

        public bool Insertar(entUnidadVehicular ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UnidadVehicular_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdTransportista", ent.IdTransportista);
                cmd.Parameters.AddWithValue("@Placa", ent.Placa.Trim());
                cmd.Parameters.AddWithValue("@Marca", ent.Marca.Trim());
                cmd.Parameters.AddWithValue("@CapacidadToneladas", ent.CapacidadToneladas);

                SqlParameter paramId = new SqlParameter("@IdUnidadVehicular", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdUnidadVehicular = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdUnidadVehicular > 0;
            }
        }

        public bool Actualizar(entUnidadVehicular ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UnidadVehicular_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUnidadVehicular", ent.IdUnidadVehicular);
                cmd.Parameters.AddWithValue("@IdTransportista", ent.IdTransportista);
                cmd.Parameters.AddWithValue("@Placa", ent.Placa.Trim());
                cmd.Parameters.AddWithValue("@Marca", ent.Marca.Trim());
                cmd.Parameters.AddWithValue("@CapacidadToneladas", ent.CapacidadToneladas);
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idUnidadVehicular)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UnidadVehicular_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUnidadVehicular", idUnidadVehicular);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entUnidadVehicular Mapear(SqlDataReader dr)
        {
            return new entUnidadVehicular
            {
                IdUnidadVehicular = Convert.ToInt32(dr["IdUnidadVehicular"]),
                IdTransportista = Convert.ToInt32(dr["IdTransportista"]),
                RucTransportista = Convert.ToString(dr["RucTransportista"]),
                RazonSocialTransportista = Convert.ToString(dr["RazonSocialTransportista"]),
                Placa = Convert.ToString(dr["Placa"]),
                Marca = Convert.ToString(dr["Marca"]),
                CapacidadToneladas = Convert.ToDecimal(dr["CapacidadToneladas"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
