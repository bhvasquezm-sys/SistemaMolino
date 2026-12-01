using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datLoteProducto
    {
        #region singleton
        private static readonly datLoteProducto _instancia = new datLoteProducto();
        public static datLoteProducto Instancia
        {
            get { return datLoteProducto._instancia; }
        }
        #endregion

        public List<entLoteProducto> Listar()
        {
            List<entLoteProducto> lista = new List<entLoteProducto>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_LoteProducto_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entLoteProducto
                        {
                            IdLoteProducto = Convert.ToInt32(dr["IdLoteProducto"]),
                            CodigoLote = Convert.ToString(dr["CodigoLote"]),
                            IdOrdenFabricacion = Convert.ToInt32(dr["IdOrdenFabricacion"]),
                            NumeroOrdenFab = Convert.ToString(dr["NumeroOrdenFab"]),
                            IdSalida = Convert.ToInt32(dr["IdSalida"]),
                            NumeroSalida = Convert.ToString(dr["NumeroSalida"]),
                            IdProducto = Convert.ToInt32(dr["IdProducto"]),
                            CodigoProducto = Convert.ToString(dr["CodigoProducto"]),
                            NombreProducto = Convert.ToString(dr["NombreProducto"]),
                            IdOperario = Convert.ToInt32(dr["IdOperario"]),
                            OperarioResponsable = Convert.ToString(dr["OperarioResponsable"]),
                            InsumosCompletos = Convert.ToBoolean(dr["InsumosCompletos"]),
                            TemperaturaPeletizado = Convert.ToDecimal(dr["TemperaturaPeletizado"]),
                            CantidadSacos = Convert.ToInt32(dr["CantidadSacos"]),
                            PesoTotalToneladas = Convert.ToDecimal(dr["PesoTotalToneladas"]),
                            FechaElaboracion = Convert.ToDateTime(dr["FechaElaboracion"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entConsumoInsumoLote> ListarConsumo(int idLoteProducto)
        {
            List<entConsumoInsumoLote> lista = new List<entConsumoInsumoLote>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_LoteProducto_ListarConsumo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdLoteProducto", idLoteProducto);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConsumoInsumoLote
                        {
                            IdConsumoLote = Convert.ToInt32(dr["IdConsumoLote"]),
                            IdLoteProducto = Convert.ToInt32(dr["IdLoteProducto"]),
                            IdDetalleSalida = Convert.ToInt32(dr["IdDetalleSalida"]),
                            IdLoteMP = Convert.ToInt32(dr["IdLoteMP"]),
                            CodigoLoteMP = Convert.ToString(dr["CodigoLoteMP"]),
                            GuiaProveedor = Convert.ToString(dr["GuiaProveedor"]),
                            FechaIngresoGrano = Convert.ToDateTime(dr["FechaIngresoGrano"]),
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            NombreMateriaPrima = Convert.ToString(dr["NombreMateriaPrima"]),
                            CantidadConsumidaToneladas = Convert.ToDecimal(dr["CantidadConsumidaToneladas"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entLoteProducto ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_LoteProducto_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenFabricacion", ent.IdOrdenFabricacion);
                cmd.Parameters.AddWithValue("@IdSalida", ent.IdSalida);
                cmd.Parameters.AddWithValue("@IdOperario", ent.IdOperario);
                cmd.Parameters.AddWithValue("@InsumosCompletos", ent.InsumosCompletos);
                cmd.Parameters.AddWithValue("@TemperaturaPeletizado", ent.TemperaturaPeletizado);
                cmd.Parameters.AddWithValue("@CantidadSacos", ent.CantidadSacos);
                cmd.Parameters.AddWithValue("@CodigoLote", string.IsNullOrWhiteSpace(ent.CodigoLote) ? (object)DBNull.Value : ent.CodigoLote.Trim());

                SqlParameter paramId = new SqlParameter("@IdLoteProducto", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdLoteProducto = Convert.ToInt32(paramId.Value);
                }
                return filas != 0 || ent.IdLoteProducto > 0;
            }
        }

        public bool Anular(int idLoteProducto)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_LoteProducto_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdLoteProducto", idLoteProducto);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }
    }
}
