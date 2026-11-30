using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datProveedor
    {
        #region singleton
        private static readonly datProveedor _instancia = new datProveedor();
        public static datProveedor Instancia
        {
            get { return datProveedor._instancia; }
        }
        #endregion

        public List<entProveedor> Listar(bool incluirInactivos = false)
        {
            List<entProveedor> lista = new List<entProveedor>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Proveedor_Listar", cn))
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

        public List<entProveedor> Buscar(string texto, bool incluirInactivos = false)
        {
            List<entProveedor> lista = new List<entProveedor>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Proveedor_Buscar", cn))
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

        public bool Insertar(entProveedor ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Proveedor_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Ruc", ent.Ruc.Trim());
                cmd.Parameters.AddWithValue("@RazonSocial", ent.RazonSocial.Trim());
                cmd.Parameters.AddWithValue("@Direccion", ent.Direccion.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(ent.Correo) ? (object)DBNull.Value : ent.Correo.Trim());

                SqlParameter paramId = new SqlParameter("@IdProveedor", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdProveedor = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdProveedor > 0;
            }
        }

        public bool Actualizar(entProveedor ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Proveedor_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProveedor", ent.IdProveedor);
                cmd.Parameters.AddWithValue("@Ruc", ent.Ruc.Trim());
                cmd.Parameters.AddWithValue("@RazonSocial", ent.RazonSocial.Trim());
                cmd.Parameters.AddWithValue("@Direccion", ent.Direccion.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(ent.Correo) ? (object)DBNull.Value : ent.Correo.Trim());
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idProveedor)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Proveedor_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProveedor", idProveedor);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entProveedor Mapear(SqlDataReader dr)
        {
            return new entProveedor
            {
                IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                Ruc = Convert.ToString(dr["Ruc"]),
                RazonSocial = Convert.ToString(dr["RazonSocial"]),
                Direccion = Convert.ToString(dr["Direccion"]),
                Telefono = dr["Telefono"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Telefono"]),
                Correo = dr["Correo"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Correo"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
