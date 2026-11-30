using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datSilo
    {
        #region singleton
        private static readonly datSilo _instancia = new datSilo();
        public static datSilo Instancia
        {
            get { return datSilo._instancia; }
        }
        #endregion

        public List<entSilo> Listar(bool incluirInactivos = false)
        {
            List<entSilo> lista = new List<entSilo>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Silo_Listar", cn))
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

        public List<entSilo> Buscar(string texto, string estadoOperativo = null, bool incluirInactivos = false)
        {
            List<entSilo> lista = new List<entSilo>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Silo_Buscar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Texto", string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());
                cmd.Parameters.AddWithValue("@EstadoOperativo", string.IsNullOrWhiteSpace(estadoOperativo) ? (object)DBNull.Value : estadoOperativo.Trim());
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

        public bool Insertar(entSilo ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Silo_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@CapacidadToneladas", ent.CapacidadToneladas);
                cmd.Parameters.AddWithValue("@EstadoOperativo", ent.EstadoOperativo.Trim());

                SqlParameter paramId = new SqlParameter("@IdSilo", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdSilo = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdSilo > 0;
            }
        }

        public bool Actualizar(entSilo ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Silo_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSilo", ent.IdSilo);
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@CapacidadToneladas", ent.CapacidadToneladas);
                cmd.Parameters.AddWithValue("@EstadoOperativo", ent.EstadoOperativo.Trim());
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idSilo)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Silo_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSilo", idSilo);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entSilo Mapear(SqlDataReader dr)
        {
            return new entSilo
            {
                IdSilo = Convert.ToInt32(dr["IdSilo"]),
                Codigo = Convert.ToString(dr["Codigo"]),
                Nombre = Convert.ToString(dr["Nombre"]),
                CapacidadToneladas = Convert.ToDecimal(dr["CapacidadToneladas"]),
                StockActualToneladas = Convert.ToDecimal(dr["StockActualToneladas"]),
                CapacidadDisponibleToneladas = Convert.ToDecimal(dr["CapacidadDisponibleToneladas"]),
                EstadoOperativo = Convert.ToString(dr["EstadoOperativo"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
