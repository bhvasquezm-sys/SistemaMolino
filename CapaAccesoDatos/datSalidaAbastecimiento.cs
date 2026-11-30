using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datSalidaAbastecimiento
    {
        #region singleton
        private static readonly datSalidaAbastecimiento _instancia = new datSalidaAbastecimiento();
        public static datSalidaAbastecimiento Instancia
        {
            get { return datSalidaAbastecimiento._instancia; }
        }
        #endregion

        public List<entSolicitudMateriaPrima> ListarSolicitudes()
        {
            List<entSolicitudMateriaPrima> lista = new List<entSolicitudMateriaPrima>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SolicitudMateriaPrima_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entSolicitudMateriaPrima
                        {
                            IdSolicitudMP = Convert.ToInt32(dr["IdSolicitudMP"]),
                            NumeroSolicitud = Convert.ToString(dr["NumeroSolicitud"]),
                            IdOrdenFabricacion = Convert.ToInt32(dr["IdOrdenFabricacion"]),
                            NumeroOrdenFab = Convert.ToString(dr["NumeroOrdenFab"]),
                            IdFormula = Convert.ToInt32(dr["IdFormula"]),
                            CodigoFormula = Convert.ToString(dr["CodigoFormula"]),
                            NombreFormula = Convert.ToString(dr["NombreFormula"]),
                            NombreProducto = Convert.ToString(dr["NombreProducto"]),
                            EsComplementaria = Convert.ToBoolean(dr["EsComplementaria"]),
                            VolumenObjetivoToneladas = Convert.ToDecimal(dr["VolumenObjetivoToneladas"]),
                            FechaSolicitud = Convert.ToDateTime(dr["FechaSolicitud"]),
                            Observacion = dr["Observacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Observacion"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entDetalleSolicitudMateriaPrima> ListarDetalleSolicitud(int idSolicitudMP)
        {
            List<entDetalleSolicitudMateriaPrima> lista = new List<entDetalleSolicitudMateriaPrima>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SolicitudMateriaPrima_ListarDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSolicitudMP", idSolicitudMP);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entDetalleSolicitudMateriaPrima
                        {
                            IdDetalleSMP = Convert.ToInt32(dr["IdDetalleSMP"]),
                            IdSolicitudMP = Convert.ToInt32(dr["IdSolicitudMP"]),
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            CodigoMateriaPrima = Convert.ToString(dr["CodigoMateriaPrima"]),
                            NombreMateriaPrima = Convert.ToString(dr["NombreMateriaPrima"]),
                            UnidadMedida = Convert.ToString(dr["UnidadMedida"]),
                            PorcentajeFormula = Convert.ToDecimal(dr["PorcentajeFormula"]),
                            CantidadRequeridaToneladas = Convert.ToDecimal(dr["CantidadRequeridaToneladas"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entSalidaAbastecimiento> Listar()
        {
            List<entSalidaAbastecimiento> lista = new List<entSalidaAbastecimiento>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SalidaAbastecimiento_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entSalidaAbastecimiento
                        {
                            IdSalida = Convert.ToInt32(dr["IdSalida"]),
                            NumeroSalida = Convert.ToString(dr["NumeroSalida"]),
                            IdSolicitudMP = Convert.ToInt32(dr["IdSolicitudMP"]),
                            NumeroSolicitud = Convert.ToString(dr["NumeroSolicitud"]),
                            NumeroOrdenFab = Convert.ToString(dr["NumeroOrdenFab"]),
                            FechaSalida = Convert.ToDateTime(dr["FechaSalida"]),
                            TotalExtraidoToneladas = Convert.ToDecimal(dr["TotalExtraidoToneladas"]),
                            ObservacionAlerta = dr["ObservacionAlerta"] == DBNull.Value ? string.Empty : Convert.ToString(dr["ObservacionAlerta"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entDetalleSalidaAbastecimiento> ListarDetalle(int idSalida)
        {
            List<entDetalleSalidaAbastecimiento> lista = new List<entDetalleSalidaAbastecimiento>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SalidaAbastecimiento_ListarDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSalida", idSalida);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entDetalleSalidaAbastecimiento
                        {
                            IdDetalleSalida = Convert.ToInt32(dr["IdDetalleSalida"]),
                            IdSalida = Convert.ToInt32(dr["IdSalida"]),
                            IdLoteMP = Convert.ToInt32(dr["IdLoteMP"]),
                            CodigoLoteMP = Convert.ToString(dr["CodigoLoteMP"]),
                            FechaIngresoLote = Convert.ToDateTime(dr["FechaIngresoLote"]),
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            CodigoMateriaPrima = Convert.ToString(dr["CodigoMateriaPrima"]),
                            NombreMateriaPrima = Convert.ToString(dr["NombreMateriaPrima"]),
                            IdSilo = Convert.ToInt32(dr["IdSilo"]),
                            CodigoSilo = Convert.ToString(dr["CodigoSilo"]),
                            NombreSilo = Convert.ToString(dr["NombreSilo"]),
                            CantidadExtraidaToneladas = Convert.ToDecimal(dr["CantidadExtraidaToneladas"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entSalidaAbastecimiento ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SalidaAbastecimiento_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSolicitudMP", ent.IdSolicitudMP);
                cmd.Parameters.AddWithValue("@NumeroSalida", string.IsNullOrWhiteSpace(ent.NumeroSalida) ? (object)DBNull.Value : ent.NumeroSalida.Trim());

                SqlParameter paramId = new SqlParameter("@IdSalida", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                SqlParameter paramEstado = new SqlParameter("@EstadoRegistrado", SqlDbType.NVarChar, 30)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramEstado);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdSalida = Convert.ToInt32(paramId.Value);
                }
                if (paramEstado.Value != DBNull.Value)
                {
                    ent.Estado = Convert.ToString(paramEstado.Value);
                }
                return filas != 0 || ent.IdSalida > 0;
            }
        }

        public bool Anular(int idSalida)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SalidaAbastecimiento_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSalida", idSalida);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }
    }
}
