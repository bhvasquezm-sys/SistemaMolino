using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datProductoBalanceado
    {
        #region singleton
        private static readonly datProductoBalanceado _instancia = new datProductoBalanceado();
        public static datProductoBalanceado Instancia
        {
            get { return datProductoBalanceado._instancia; }
        }
        #endregion

        public List<entProductoBalanceado> Listar(bool incluirInactivos = false)
        {
            List<entProductoBalanceado> lista = new List<entProductoBalanceado>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ProductoBalanceado_Listar", cn))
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

        public List<entProductoBalanceado> Buscar(string texto, string etapaNutricional = null, bool incluirInactivos = false)
        {
            List<entProductoBalanceado> lista = new List<entProductoBalanceado>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ProductoBalanceado_Buscar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Texto", string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());
                cmd.Parameters.AddWithValue("@EtapaNutricional", string.IsNullOrWhiteSpace(etapaNutricional) ? (object)DBNull.Value : etapaNutricional.Trim());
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

        public bool Insertar(entProductoBalanceado ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ProductoBalanceado_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@EtapaNutricional", ent.EtapaNutricional.Trim());
                cmd.Parameters.AddWithValue("@PesoSacoKg", ent.PesoSacoKg);
                cmd.Parameters.AddWithValue("@PrecioPorTonelada", ent.PrecioPorTonelada);

                SqlParameter paramId = new SqlParameter("@IdProducto", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdProducto = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdProducto > 0;
            }
        }

        public bool Actualizar(entProductoBalanceado ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ProductoBalanceado_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", ent.IdProducto);
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@EtapaNutricional", ent.EtapaNutricional.Trim());
                cmd.Parameters.AddWithValue("@PesoSacoKg", ent.PesoSacoKg);
                cmd.Parameters.AddWithValue("@PrecioPorTonelada", ent.PrecioPorTonelada);
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idProducto)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ProductoBalanceado_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static entProductoBalanceado Mapear(SqlDataReader dr)
        {
            return new entProductoBalanceado
            {
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Codigo = Convert.ToString(dr["Codigo"]),
                Nombre = Convert.ToString(dr["Nombre"]),
                EtapaNutricional = Convert.ToString(dr["EtapaNutricional"]),
                PesoSacoKg = Convert.ToInt32(dr["PesoSacoKg"]),
                PrecioPorTonelada = Convert.ToDecimal(dr["PrecioPorTonelada"]),
                PrecioPorSacoReferencial = Convert.ToDecimal(dr["PrecioPorSacoReferencial"]),
                StockSacos = Convert.ToInt32(dr["StockSacos"]),
                StockToneladasEquivalente = Convert.ToDecimal(dr["StockToneladasEquivalente"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
