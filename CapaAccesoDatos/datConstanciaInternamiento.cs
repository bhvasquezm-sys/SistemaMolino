using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datConstanciaInternamiento
    {
        #region singleton
        private static readonly datConstanciaInternamiento _instancia = new datConstanciaInternamiento();
        public static datConstanciaInternamiento Instancia
        {
            get { return datConstanciaInternamiento._instancia; }
        }
        #endregion

        public List<entNotaTransferencia> ListarNotasTransferencia()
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

        public List<entDetalleNotaTransferencia> ListarDetalleNotaTransferencia(int idNotaTransferencia)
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

        public List<entConstanciaInternamiento> Listar()
        {
            List<entConstanciaInternamiento> lista = new List<entConstanciaInternamiento>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ConstanciaInternamiento_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConstanciaInternamiento
                        {
                            IdConstancia = Convert.ToInt32(dr["IdConstancia"]),
                            NumeroConstancia = Convert.ToString(dr["NumeroConstancia"]),
                            IdNotaTransferencia = Convert.ToInt32(dr["IdNotaTransferencia"]),
                            NumeroNota = Convert.ToString(dr["NumeroNota"]),
                            IdUbicacion = Convert.ToInt32(dr["IdUbicacion"]),
                            CodigoUbicacion = Convert.ToString(dr["CodigoUbicacion"]),
                            Zona = Convert.ToString(dr["Zona"]),
                            Pasillo = Convert.ToString(dr["Pasillo"]),
                            CantidadSacos = Convert.ToInt32(dr["CantidadSacos"]),
                            FechaInternamiento = Convert.ToDateTime(dr["FechaInternamiento"]),
                            Observacion = dr["Observacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Observacion"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entConstanciaInternamiento ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ConstanciaInternamiento_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNotaTransferencia", ent.IdNotaTransferencia);
                cmd.Parameters.AddWithValue("@IdUbicacion", ent.IdUbicacion);
                cmd.Parameters.AddWithValue("@CantidadSacos", ent.CantidadSacos);
                cmd.Parameters.AddWithValue("@Observacion", string.IsNullOrWhiteSpace(ent.Observacion) ? (object)DBNull.Value : ent.Observacion.Trim());
                cmd.Parameters.AddWithValue("@NumeroConstancia", string.IsNullOrWhiteSpace(ent.NumeroConstancia) ? (object)DBNull.Value : ent.NumeroConstancia.Trim());

                SqlParameter paramId = new SqlParameter("@IdConstancia", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdConstancia = Convert.ToInt32(paramId.Value);
                }
                return filas != 0 || ent.IdConstancia > 0;
            }
        }

        public bool Anular(int idConstancia)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ConstanciaInternamiento_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdConstancia", idConstancia);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }
    }
}
