using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datUbicacionAlmacen
    {
        #region singleton
        private static readonly datUbicacionAlmacen _instancia = new datUbicacionAlmacen();
        public static datUbicacionAlmacen Instancia
        {
            get { return datUbicacionAlmacen._instancia; }
        }
        #endregion

        public List<entUbicacionAlmacen> Listar(bool incluirInactivos = false)
        {
            List<entUbicacionAlmacen> lista = new List<entUbicacionAlmacen>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UbicacionAlmacen_Listar", cn))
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

        public List<entUbicacionAlmacen> Buscar(string texto, bool incluirInactivos = false)
        {
            List<entUbicacionAlmacen> lista = new List<entUbicacionAlmacen>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UbicacionAlmacen_Buscar", cn))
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

        public bool Insertar(entUbicacionAlmacen ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UbicacionAlmacen_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Zona", ent.Zona.Trim());
                cmd.Parameters.AddWithValue("@Pasillo", ent.Pasillo.Trim());
                cmd.Parameters.AddWithValue("@CapacidadSacos", ent.CapacidadSacos);

                SqlParameter paramId = new SqlParameter("@IdUbicacion", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdUbicacion = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdUbicacion > 0;
            }
        }

        public bool Actualizar(entUbicacionAlmacen ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UbicacionAlmacen_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUbicacion", ent.IdUbicacion);
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Zona", ent.Zona.Trim());
                cmd.Parameters.AddWithValue("@Pasillo", ent.Pasillo.Trim());
                cmd.Parameters.AddWithValue("@CapacidadSacos", ent.CapacidadSacos);
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idUbicacion)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_UbicacionAlmacen_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUbicacion", idUbicacion);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entUbicacionAlmacen Mapear(SqlDataReader dr)
        {
            return new entUbicacionAlmacen
            {
                IdUbicacion = Convert.ToInt32(dr["IdUbicacion"]),
                Codigo = Convert.ToString(dr["Codigo"]),
                Zona = Convert.ToString(dr["Zona"]),
                Pasillo = Convert.ToString(dr["Pasillo"]),
                CapacidadSacos = Convert.ToInt32(dr["CapacidadSacos"]),
                SacosOcupados = Convert.ToInt32(dr["SacosOcupados"]),
                SacosDisponibles = Convert.ToInt32(dr["SacosDisponibles"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
