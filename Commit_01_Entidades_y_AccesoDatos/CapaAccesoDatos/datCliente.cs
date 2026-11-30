using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datCliente
    {
        #region singleton
        private static readonly datCliente _instancia = new datCliente();
        public static datCliente Instancia
        {
            get { return datCliente._instancia; }
        }
        #endregion

        public List<entCliente> Listar(bool incluirInactivos = false)
        {
            List<entCliente> lista = new List<entCliente>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Cliente_Listar", cn))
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

        public List<entCliente> Buscar(string texto, bool incluirInactivos = false)
        {
            List<entCliente> lista = new List<entCliente>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Cliente_Buscar", cn))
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

        public bool Insertar(entCliente ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Cliente_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoDocumento", ent.TipoDocumento.Trim());
                cmd.Parameters.AddWithValue("@NumeroDocumento", ent.NumeroDocumento.Trim());
                cmd.Parameters.AddWithValue("@RazonSocial", ent.RazonSocial.Trim());
                cmd.Parameters.AddWithValue("@DireccionEntrega", ent.DireccionEntrega.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(ent.Correo) ? (object)DBNull.Value : ent.Correo.Trim());

                SqlParameter paramId = new SqlParameter("@IdCliente", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdCliente = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdCliente > 0;
            }
        }

        public bool Actualizar(entCliente ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Cliente_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", ent.IdCliente);
                cmd.Parameters.AddWithValue("@TipoDocumento", ent.TipoDocumento.Trim());
                cmd.Parameters.AddWithValue("@NumeroDocumento", ent.NumeroDocumento.Trim());
                cmd.Parameters.AddWithValue("@RazonSocial", ent.RazonSocial.Trim());
                cmd.Parameters.AddWithValue("@DireccionEntrega", ent.DireccionEntrega.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(ent.Correo) ? (object)DBNull.Value : ent.Correo.Trim());
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idCliente)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Cliente_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entCliente Mapear(SqlDataReader dr)
        {
            return new entCliente
            {
                IdCliente = Convert.ToInt32(dr["IdCliente"]),
                TipoDocumento = Convert.ToString(dr["TipoDocumento"]),
                NumeroDocumento = Convert.ToString(dr["NumeroDocumento"]),
                RazonSocial = Convert.ToString(dr["RazonSocial"]),
                DireccionEntrega = Convert.ToString(dr["DireccionEntrega"]),
                Telefono = dr["Telefono"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Telefono"]),
                Correo = dr["Correo"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Correo"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
