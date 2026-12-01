using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datNotaTransferencia
    {
        #region singleton
        private static readonly datNotaTransferencia _instancia = new datNotaTransferencia();
        public static datNotaTransferencia Instancia
        {
            get { return datNotaTransferencia._instancia; }
        }
        #endregion

        public List<entNotaTransferencia> Listar()
        {
            List<entNotaTransferencia> lista = new List<entNotaTransferencia>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaTransferencia_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entNotaTransferencia
                        {
                            IdNotaTransferencia = Convert.ToInt32(dr["IdNotaTransferencia"]),
                            NumeroNota = Convert.ToString(dr["NumeroNota"]),
                            FechaEmision = Convert.ToDateTime(dr["FechaEmision"]),
                            CantidadTotalSacos = Convert.ToInt32(dr["CantidadTotalSacos"]),
                            EstadoRecepcionAlmacen = Convert.ToString(dr["EstadoRecepcionAlmacen"]),
                            ObservacionAlmacen = dr["ObservacionAlmacen"] == DBNull.Value ? string.Empty : Convert.ToString(dr["ObservacionAlmacen"]),
                            FechaRecepcionAlmacen = dr["FechaRecepcionAlmacen"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaRecepcionAlmacen"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entDetalleNotaTransferencia> ListarDetalle(int idNotaTransferencia)
        {
            List<entDetalleNotaTransferencia> lista = new List<entDetalleNotaTransferencia>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaTransferencia_ListarDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNotaTransferencia", idNotaTransferencia);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entDetalleNotaTransferencia
                        {
                            IdDetalleNT = Convert.ToInt32(dr["IdDetalleNT"]),
                            IdNotaTransferencia = Convert.ToInt32(dr["IdNotaTransferencia"]),
                            IdLoteProducto = Convert.ToInt32(dr["IdLoteProducto"]),
                            CodigoLote = Convert.ToString(dr["CodigoLote"]),
                            CodigoProducto = Convert.ToString(dr["CodigoProducto"]),
                            NombreProducto = Convert.ToString(dr["NombreProducto"]),
                            CantidadSacos = Convert.ToInt32(dr["CantidadSacos"]),
                            PesoTotalToneladas = Convert.ToDecimal(dr["PesoTotalToneladas"]),
                            TemperaturaPeletizado = Convert.ToDecimal(dr["TemperaturaPeletizado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entNotaTransferencia ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaTransferencia_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NumeroNota", string.IsNullOrWhiteSpace(ent.NumeroNota) ? (object)DBNull.Value : ent.NumeroNota.Trim());

                SqlParameter paramDetalles = new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoDetalleNotaTransferencia",
                    Value = ConstruirTablaDetalles(ent.Detalles)
                };
                cmd.Parameters.Add(paramDetalles);

                SqlParameter paramId = new SqlParameter("@IdNotaTransferencia", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdNotaTransferencia = Convert.ToInt32(paramId.Value);
                }
                return filas != 0 || ent.IdNotaTransferencia > 0;
            }
        }

        public bool ValidarRecepcion(int idNotaTransferencia, bool conforme, string observacionAlmacen)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaTransferencia_ValidarRecepcion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNotaTransferencia", idNotaTransferencia);
                cmd.Parameters.AddWithValue("@Conforme", conforme);
                cmd.Parameters.AddWithValue("@ObservacionAlmacen", string.IsNullOrWhiteSpace(observacionAlmacen) ? (object)DBNull.Value : observacionAlmacen.Trim());
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        public bool Anular(int idNotaTransferencia)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaTransferencia_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNotaTransferencia", idNotaTransferencia);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        private static DataTable ConstruirTablaDetalles(List<entDetalleNotaTransferencia> detalles)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdLoteProducto", typeof(int));
            dt.Columns.Add("CantidadSacos", typeof(int));

            if (detalles != null)
            {
                foreach (entDetalleNotaTransferencia item in detalles)
                {
                    dt.Rows.Add(item.IdLoteProducto, item.CantidadSacos);
                }
            }
            return dt;
        }
    }
}
