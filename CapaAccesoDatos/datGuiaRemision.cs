using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datGuiaRemision
    {
        #region singleton
        private static readonly datGuiaRemision _instancia = new datGuiaRemision();
        public static datGuiaRemision Instancia
        {
            get { return datGuiaRemision._instancia; }
        }
        #endregion

        public List<entOrdenEnvio> ListarOrdenesEnvio()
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

        public List<entGuiaRemision> Listar()
        {
            List<entGuiaRemision> lista = new List<entGuiaRemision>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GuiaRemision_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entGuiaRemision
                        {
                            IdGuiaRemision = Convert.ToInt32(dr["IdGuiaRemision"]),
                            NumeroGuia = Convert.ToString(dr["NumeroGuia"]),
                            IdOrdenEnvio = Convert.ToInt32(dr["IdOrdenEnvio"]),
                            NumeroOrdenEnvio = Convert.ToString(dr["NumeroOrdenEnvio"]),
                            NumeroPedido = Convert.ToString(dr["NumeroPedido"]),
                            RazonSocialCliente = Convert.ToString(dr["RazonSocialCliente"]),
                            RazonSocialTransportista = dr["RazonSocialTransportista"] == DBNull.Value ? string.Empty : Convert.ToString(dr["RazonSocialTransportista"]),
                            Placa = dr["Placa"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Placa"]),
                            PuntoPartida = Convert.ToString(dr["PuntoPartida"]),
                            PuntoLlegada = Convert.ToString(dr["PuntoLlegada"]),
                            CantidadSacosGuia = Convert.ToInt32(dr["CantidadSacosGuia"]),
                            CantidadFisicaValidada = Convert.ToInt32(dr["CantidadFisicaValidada"]),
                            SalidaAutorizada = Convert.ToBoolean(dr["SalidaAutorizada"]),
                            FechaEmision = Convert.ToDateTime(dr["FechaEmision"]),
                            FechaAutorizacionSalida = dr["FechaAutorizacionSalida"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaAutorizacionSalida"]),
                            CodigoCargoEntrega = dr["CodigoCargoEntrega"] == DBNull.Value ? string.Empty : Convert.ToString(dr["CodigoCargoEntrega"]),
                            FechaCierreDespacho = dr["FechaCierreDespacho"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaCierreDespacho"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entGuiaRemision ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GuiaRemision_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenEnvio", ent.IdOrdenEnvio);
                cmd.Parameters.AddWithValue("@PuntoPartida", string.IsNullOrWhiteSpace(ent.PuntoPartida) ? (object)DBNull.Value : ent.PuntoPartida.Trim());
                cmd.Parameters.AddWithValue("@PuntoLlegada", string.IsNullOrWhiteSpace(ent.PuntoLlegada) ? (object)DBNull.Value : ent.PuntoLlegada.Trim());
                cmd.Parameters.AddWithValue("@NumeroGuia", string.IsNullOrWhiteSpace(ent.NumeroGuia) ? (object)DBNull.Value : ent.NumeroGuia.Trim());

                SqlParameter paramId = new SqlParameter("@IdGuiaRemision", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdGuiaRemision = Convert.ToInt32(paramId.Value);
                }
                return filas != 0 || ent.IdGuiaRemision > 0;
            }
        }

        public bool AutorizarSalida(int idGuiaRemision, int cantidadFisicaValidada)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GuiaRemision_AutorizarSalida", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdGuiaRemision", idGuiaRemision);
                cmd.Parameters.AddWithValue("@CantidadFisicaValidada", cantidadFisicaValidada);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        public bool RegistrarCargoEntrega(int idGuiaRemision, string codigoCargoEntrega)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GuiaRemision_RegistrarCargoEntrega", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdGuiaRemision", idGuiaRemision);
                cmd.Parameters.AddWithValue("@CodigoCargoEntrega", codigoCargoEntrega.Trim());
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        public bool Anular(int idGuiaRemision)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GuiaRemision_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdGuiaRemision", idGuiaRemision);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }
    }
}
