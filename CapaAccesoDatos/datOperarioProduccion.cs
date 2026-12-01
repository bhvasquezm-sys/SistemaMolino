using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datOperarioProduccion
    {
        #region singleton
        private static readonly datOperarioProduccion _instancia = new datOperarioProduccion();
        public static datOperarioProduccion Instancia
        {
            get { return datOperarioProduccion._instancia; }
        }
        #endregion

        public List<entOperarioProduccion> Listar(bool incluirInactivos = false)
        {
            List<entOperarioProduccion> lista = new List<entOperarioProduccion>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OperarioProduccion_Listar", cn))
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

        public List<entOperarioProduccion> Buscar(string texto, string turnoHabitual = null, bool incluirInactivos = false)
        {
            List<entOperarioProduccion> lista = new List<entOperarioProduccion>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OperarioProduccion_Buscar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Texto", string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());
                cmd.Parameters.AddWithValue("@TurnoHabitual", string.IsNullOrWhiteSpace(turnoHabitual) ? (object)DBNull.Value : turnoHabitual.Trim());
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

        public bool Insertar(entOperarioProduccion ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OperarioProduccion_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Dni", ent.Dni.Trim());
                cmd.Parameters.AddWithValue("@Nombres", ent.Nombres.Trim());
                cmd.Parameters.AddWithValue("@Apellidos", ent.Apellidos.Trim());
                cmd.Parameters.AddWithValue("@TurnoHabitual", ent.TurnoHabitual.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());

                SqlParameter paramId = new SqlParameter("@IdOperario", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdOperario = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdOperario > 0;
            }
        }

        public bool Actualizar(entOperarioProduccion ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OperarioProduccion_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOperario", ent.IdOperario);
                cmd.Parameters.AddWithValue("@Dni", ent.Dni.Trim());
                cmd.Parameters.AddWithValue("@Nombres", ent.Nombres.Trim());
                cmd.Parameters.AddWithValue("@Apellidos", ent.Apellidos.Trim());
                cmd.Parameters.AddWithValue("@TurnoHabitual", ent.TurnoHabitual.Trim());
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(ent.Telefono) ? (object)DBNull.Value : ent.Telefono.Trim());
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idOperario)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OperarioProduccion_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOperario", idOperario);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entOperarioProduccion Mapear(SqlDataReader dr)
        {
            return new entOperarioProduccion
            {
                IdOperario = Convert.ToInt32(dr["IdOperario"]),
                Dni = Convert.ToString(dr["Dni"]),
                Nombres = Convert.ToString(dr["Nombres"]),
                Apellidos = Convert.ToString(dr["Apellidos"]),
                NombreCompleto = Convert.ToString(dr["NombreCompleto"]),
                TurnoHabitual = Convert.ToString(dr["TurnoHabitual"]),
                Telefono = dr["Telefono"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Telefono"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
