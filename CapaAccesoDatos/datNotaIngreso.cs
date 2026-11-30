using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datNotaIngreso
    {
        #region singleton
        private static readonly datNotaIngreso _instancia = new datNotaIngreso();
        public static datNotaIngreso Instancia
        {
            get { return datNotaIngreso._instancia; }
        }
        #endregion

        public List<entNotaIngreso> Listar()
        {
            List<entNotaIngreso> lista = new List<entNotaIngreso>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaIngreso_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entNotaIngreso
                        {
                            IdNotaIngreso = Convert.ToInt32(dr["IdNotaIngreso"]),
                            NumeroNotaIngreso = Convert.ToString(dr["NumeroNotaIngreso"]),
                            IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                            NumeroOrden = Convert.ToString(dr["NumeroOrden"]),
                            RazonSocialProveedor = Convert.ToString(dr["RazonSocialProveedor"]),
                            GuiaProveedor = Convert.ToString(dr["GuiaProveedor"]),
                            PorcentajeHumedad = Convert.ToDecimal(dr["PorcentajeHumedad"]),
                            FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                            ObservacionRechazo = dr["ObservacionRechazo"] == DBNull.Value ? string.Empty : Convert.ToString(dr["ObservacionRechazo"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entLoteMateriaPrima> ListarDetalle(int idNotaIngreso)
        {
            List<entLoteMateriaPrima> lista = new List<entLoteMateriaPrima>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaIngreso_ListarDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNotaIngreso", idNotaIngreso);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entLoteMateriaPrima
                        {
                            IdLoteMP = Convert.ToInt32(dr["IdLoteMP"]),
                            CodigoLoteMP = Convert.ToString(dr["CodigoLoteMP"]),
                            IdNotaIngreso = Convert.ToInt32(dr["IdNotaIngreso"]),
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            CodigoMateriaPrima = Convert.ToString(dr["CodigoMateriaPrima"]),
                            NombreMateriaPrima = Convert.ToString(dr["NombreMateriaPrima"]),
                            IdSilo = Convert.ToInt32(dr["IdSilo"]),
                            CodigoSilo = Convert.ToString(dr["CodigoSilo"]),
                            NombreSilo = Convert.ToString(dr["NombreSilo"]),
                            GuiaProveedor = Convert.ToString(dr["GuiaProveedor"]),
                            PorcentajeHumedad = Convert.ToDecimal(dr["PorcentajeHumedad"]),
                            CantidadToneladas = Convert.ToDecimal(dr["CantidadToneladas"]),
                            SaldoDisponibleToneladas = Convert.ToDecimal(dr["SaldoDisponibleToneladas"]),
                            FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entNotaIngreso ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaIngreso_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenCompra", ent.IdOrdenCompra);
                cmd.Parameters.AddWithValue("@GuiaProveedor", ent.GuiaProveedor.Trim());
                cmd.Parameters.AddWithValue("@FechaIngreso", ent.FechaIngreso == default(DateTime) ? (object)DBNull.Value : ent.FechaIngreso);
                cmd.Parameters.AddWithValue("@DiscrepanciaGuia", ent.DiscrepanciaGuia);
                cmd.Parameters.AddWithValue("@ObservacionRechazo", string.IsNullOrWhiteSpace(ent.ObservacionRechazo) ? (object)DBNull.Value : ent.ObservacionRechazo.Trim());
                cmd.Parameters.AddWithValue("@NumeroNotaIngreso", string.IsNullOrWhiteSpace(ent.NumeroNotaIngreso) ? (object)DBNull.Value : ent.NumeroNotaIngreso.Trim());

                SqlParameter paramDetalles = new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoDetalleNotaIngreso",
                    Value = ConstruirTablaDetalles(ent.Detalles)
                };
                cmd.Parameters.Add(paramDetalles);

                SqlParameter paramId = new SqlParameter("@IdNotaIngreso", SqlDbType.Int)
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
                    ent.IdNotaIngreso = Convert.ToInt32(paramId.Value);
                }
                if (paramEstado.Value != DBNull.Value)
                {
                    ent.Estado = Convert.ToString(paramEstado.Value);
                }
                return filas != 0 || ent.IdNotaIngreso > 0;
            }
        }

        public bool Anular(int idNotaIngreso)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_NotaIngreso_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNotaIngreso", idNotaIngreso);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        private static DataTable ConstruirTablaDetalles(List<entLoteMateriaPrima> detalles)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdMateriaPrima", typeof(int));
            dt.Columns.Add("IdSilo", typeof(int));
            dt.Columns.Add("CantidadToneladas", typeof(decimal));
            dt.Columns.Add("PorcentajeHumedad", typeof(decimal));

            if (detalles != null)
            {
                foreach (entLoteMateriaPrima item in detalles)
                {
                    dt.Rows.Add(item.IdMateriaPrima, item.IdSilo, item.CantidadToneladas, item.PorcentajeHumedad);
                }
            }
            return dt;
        }
    }
}
