using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datOrdenEnvio
    {
        #region singleton
        private static readonly datOrdenEnvio _instancia = new datOrdenEnvio();
        public static datOrdenEnvio Instancia
        {
            get { return datOrdenEnvio._instancia; }
        }
        #endregion

        public List<entOrdenEnvio> Listar()
        {
            List<entOrdenEnvio> lista = new List<entOrdenEnvio>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenEnvio_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entOrdenEnvio
                        {
                            IdOrdenEnvio = Convert.ToInt32(dr["IdOrdenEnvio"]),
                            NumeroOrdenEnvio = Convert.ToString(dr["NumeroOrdenEnvio"]),
                            IdPedidoVenta = Convert.ToInt32(dr["IdPedidoVenta"]),
                            NumeroPedido = Convert.ToString(dr["NumeroPedido"]),
                            RazonSocialCliente = Convert.ToString(dr["RazonSocialCliente"]),
                            IdConstancia = dr["IdConstancia"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IdConstancia"]),
                            NumeroConstancia = dr["NumeroConstancia"] == DBNull.Value ? string.Empty : Convert.ToString(dr["NumeroConstancia"]),
                            CantidadSacos = dr["CantidadSacos"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["CantidadSacos"]),
                            IdTransportista = dr["IdTransportista"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IdTransportista"]),
                            RazonSocialTransportista = dr["RazonSocialTransportista"] == DBNull.Value ? string.Empty : Convert.ToString(dr["RazonSocialTransportista"]),
                            IdUnidadVehicular = dr["IdUnidadVehicular"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IdUnidadVehicular"]),
                            Placa = dr["Placa"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Placa"]),
                            TarifaFlete = Convert.ToDecimal(dr["TarifaFlete"]),
                            FechaProgramacion = Convert.ToDateTime(dr["FechaProgramacion"]),
                            MotivoPostergacion = dr["MotivoPostergacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["MotivoPostergacion"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entOrdenEnvio ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenEnvio_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPedidoVenta", ent.IdPedidoVenta);
                cmd.Parameters.AddWithValue("@IdConstancia", ent.IdConstancia.HasValue && ent.IdConstancia.Value > 0 ? (object)ent.IdConstancia.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@IdTransportista", ent.IdTransportista.HasValue && ent.IdTransportista.Value > 0 ? (object)ent.IdTransportista.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@IdUnidadVehicular", ent.IdUnidadVehicular.HasValue && ent.IdUnidadVehicular.Value > 0 ? (object)ent.IdUnidadVehicular.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TarifaFlete", ent.TarifaFlete);
                cmd.Parameters.AddWithValue("@MotivoPostergacion", string.IsNullOrWhiteSpace(ent.MotivoPostergacion) ? (object)DBNull.Value : ent.MotivoPostergacion.Trim());
                cmd.Parameters.AddWithValue("@NumeroOrdenEnvio", string.IsNullOrWhiteSpace(ent.NumeroOrdenEnvio) ? (object)DBNull.Value : ent.NumeroOrdenEnvio.Trim());

                SqlParameter paramId = new SqlParameter("@IdOrdenEnvio", SqlDbType.Int)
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
                    ent.IdOrdenEnvio = Convert.ToInt32(paramId.Value);
                }
                if (paramEstado.Value != DBNull.Value)
                {
                    ent.Estado = Convert.ToString(paramEstado.Value);
                }
                return filas != 0 || ent.IdOrdenEnvio > 0;
            }
        }

        public bool Anular(int idOrdenEnvio)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenEnvio_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenEnvio", idOrdenEnvio);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }
    }
}
