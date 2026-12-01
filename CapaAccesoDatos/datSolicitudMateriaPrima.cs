using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datSolicitudMateriaPrima
    {
        #region singleton
        private static readonly datSolicitudMateriaPrima _instancia = new datSolicitudMateriaPrima();
        public static datSolicitudMateriaPrima Instancia
        {
            get { return datSolicitudMateriaPrima._instancia; }
        }
        #endregion

        public List<entSolicitudMateriaPrima> Listar()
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

        public List<entDetalleSolicitudMateriaPrima> ListarDetalle(int idSolicitudMP)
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

        public bool Registrar(entSolicitudMateriaPrima ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SolicitudMateriaPrima_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenFabricacion", ent.IdOrdenFabricacion);
                cmd.Parameters.AddWithValue("@IdFormula", ent.IdFormula > 0 ? (object)ent.IdFormula : DBNull.Value);
                cmd.Parameters.AddWithValue("@EsComplementaria", ent.EsComplementaria);
                cmd.Parameters.AddWithValue("@Observacion", string.IsNullOrWhiteSpace(ent.Observacion) ? (object)DBNull.Value : ent.Observacion.Trim());
                cmd.Parameters.AddWithValue("@NumeroSolicitud", string.IsNullOrWhiteSpace(ent.NumeroSolicitud) ? (object)DBNull.Value : ent.NumeroSolicitud.Trim());

                SqlParameter paramDetalles = new SqlParameter("@DetallesComplementarios", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoDetalleSolicitudMP",
                    Value = ConstruirTablaComplementarios(ent.EsComplementaria ? ent.Detalles : null)
                };
                cmd.Parameters.Add(paramDetalles);

                SqlParameter paramId = new SqlParameter("@IdSolicitudMP", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdSolicitudMP = Convert.ToInt32(paramId.Value);
                }
                return filas != 0 || ent.IdSolicitudMP > 0;
            }
        }

        public bool Anular(int idSolicitudMP)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_SolicitudMateriaPrima_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSolicitudMP", idSolicitudMP);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        private static DataTable ConstruirTablaComplementarios(List<entDetalleSolicitudMateriaPrima> detalles)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdMateriaPrima", typeof(int));
            dt.Columns.Add("CantidadRequeridaToneladas", typeof(decimal));

            if (detalles != null)
            {
                foreach (entDetalleSolicitudMateriaPrima item in detalles)
                {
                    dt.Rows.Add(item.IdMateriaPrima, item.CantidadRequeridaToneladas);
                }
            }
            return dt;
        }
    }
}
