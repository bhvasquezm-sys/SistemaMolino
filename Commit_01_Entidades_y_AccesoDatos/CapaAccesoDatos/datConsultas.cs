using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datConsultas
    {
        #region singleton
        private static readonly datConsultas _instancia = new datConsultas();
        public static datConsultas Instancia
        {
            get { return datConsultas._instancia; }
        }
        #endregion

        public List<entConsultaOrdenCompra> ConsultarOrdenesCompra(DateTime? fechaInicio, DateTime? fechaFin, int? idProveedor, string estado)
        {
            List<entConsultaOrdenCompra> lista = new List<entConsultaOrdenCompra>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Consulta_OrdenesCompra", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.HasValue ? (object)fechaInicio.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin.HasValue ? (object)fechaFin.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@IdProveedor", idProveedor.HasValue && idProveedor.Value > 0 ? (object)idProveedor.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", string.IsNullOrWhiteSpace(estado) ? (object)DBNull.Value : estado.Trim());
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConsultaOrdenCompra
                        {
                            IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                            NumeroOrden = Convert.ToString(dr["NumeroOrden"]),
                            FechaEmision = Convert.ToDateTime(dr["FechaEmision"]),
                            FechaEnvio = dr["FechaEnvio"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaEnvio"]),
                            IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                            RucProveedor = Convert.ToString(dr["RucProveedor"]),
                            RazonSocialProveedor = Convert.ToString(dr["RazonSocialProveedor"]),
                            FormaPago = Convert.ToString(dr["FormaPago"]),
                            TotalToneladasSolicitadas = Convert.ToDecimal(dr["TotalToneladasSolicitadas"]),
                            TotalToneladasRecibidas = Convert.ToDecimal(dr["TotalToneladasRecibidas"]),
                            ImporteTotal = Convert.ToDecimal(dr["ImporteTotal"]),
                            Estado = Convert.ToString(dr["Estado"]),
                            Observacion = dr["Observacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Observacion"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entConsultaExistenciaSilo> ConsultarExistenciasSilo(int? idMateriaPrima, int? idSilo)
        {
            List<entConsultaExistenciaSilo> lista = new List<entConsultaExistenciaSilo>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Consulta_ExistenciasSilo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMateriaPrima", idMateriaPrima.HasValue && idMateriaPrima.Value > 0 ? (object)idMateriaPrima.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@IdSilo", idSilo.HasValue && idSilo.Value > 0 ? (object)idSilo.Value : DBNull.Value);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConsultaExistenciaSilo
                        {
                            IdLoteMP = Convert.ToInt32(dr["IdLoteMP"]),
                            CodigoLoteMP = Convert.ToString(dr["CodigoLoteMP"]),
                            FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                            DiasAntiguedad = Convert.ToInt32(dr["DiasAntiguedad"]),
                            IdSilo = Convert.ToInt32(dr["IdSilo"]),
                            CodigoSilo = Convert.ToString(dr["CodigoSilo"]),
                            NombreSilo = Convert.ToString(dr["NombreSilo"]),
                            EstadoOperativo = Convert.ToString(dr["EstadoOperativo"]),
                            CapacidadSiloToneladas = Convert.ToDecimal(dr["CapacidadSiloToneladas"]),
                            StockTotalSiloToneladas = Convert.ToDecimal(dr["StockTotalSiloToneladas"]),
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            CodigoMateriaPrima = Convert.ToString(dr["CodigoMateriaPrima"]),
                            NombreMateriaPrima = Convert.ToString(dr["NombreMateriaPrima"]),
                            PorcentajeHumedad = Convert.ToDecimal(dr["PorcentajeHumedad"]),
                            CantidadInicialToneladas = Convert.ToDecimal(dr["CantidadInicialToneladas"]),
                            SaldoDisponibleToneladas = Convert.ToDecimal(dr["SaldoDisponibleToneladas"]),
                            NumeroNotaIngreso = Convert.ToString(dr["NumeroNotaIngreso"]),
                            GuiaProveedor = Convert.ToString(dr["GuiaProveedor"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entConsultaMovimientoAlmacen> ConsultarMovimientosAlmacen(DateTime? fechaInicio, DateTime? fechaFin, string tipoMovimiento)
        {
            List<entConsultaMovimientoAlmacen> lista = new List<entConsultaMovimientoAlmacen>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Consulta_MovimientosAlmacen", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.HasValue ? (object)fechaInicio.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin.HasValue ? (object)fechaFin.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoMovimiento", string.IsNullOrWhiteSpace(tipoMovimiento) ? (object)DBNull.Value : tipoMovimiento.Trim());
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConsultaMovimientoAlmacen
                        {
                            TipoMovimiento = Convert.ToString(dr["TipoMovimiento"]),
                            NumeroDocumento = Convert.ToString(dr["NumeroDocumento"]),
                            FechaMovimiento = Convert.ToDateTime(dr["FechaMovimiento"]),
                            DescripcionItem = dr["DescripcionItem"] == DBNull.Value ? string.Empty : Convert.ToString(dr["DescripcionItem"]),
                            UbicacionOrigenDestino = dr["UbicacionOrigenDestino"] == DBNull.Value ? string.Empty : Convert.ToString(dr["UbicacionOrigenDestino"]),
                            Cantidad = Convert.ToDecimal(dr["Cantidad"]),
                            Unidad = Convert.ToString(dr["Unidad"]),
                            DocumentoReferencia = dr["DocumentoReferencia"] == DBNull.Value ? string.Empty : Convert.ToString(dr["DocumentoReferencia"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entConsultaPedidoVenta> ConsultarPedidosVenta(DateTime? fechaInicio, DateTime? fechaFin, int? idCliente, string estado)
        {
            List<entConsultaPedidoVenta> lista = new List<entConsultaPedidoVenta>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Consulta_PedidosVenta", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.HasValue ? (object)fechaInicio.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin.HasValue ? (object)fechaFin.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente.HasValue && idCliente.Value > 0 ? (object)idCliente.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", string.IsNullOrWhiteSpace(estado) ? (object)DBNull.Value : estado.Trim());
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConsultaPedidoVenta
                        {
                            IdPedidoVenta = Convert.ToInt32(dr["IdPedidoVenta"]),
                            NumeroPedido = Convert.ToString(dr["NumeroPedido"]),
                            FechaPedido = Convert.ToDateTime(dr["FechaPedido"]),
                            FechaLimiteEntrega = Convert.ToDateTime(dr["FechaLimiteEntrega"]),
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            DocumentoCliente = Convert.ToString(dr["DocumentoCliente"]),
                            RazonSocialCliente = Convert.ToString(dr["RazonSocialCliente"]),
                            DetalleProductos = dr["DetalleProductos"] == DBNull.Value ? string.Empty : Convert.ToString(dr["DetalleProductos"]),
                            CantidadTotalSacos = Convert.ToInt32(dr["CantidadTotalSacos"]),
                            VolumenTotalToneladas = Convert.ToDecimal(dr["VolumenTotalToneladas"]),
                            ImporteTotal = Convert.ToDecimal(dr["ImporteTotal"]),
                            Estado = Convert.ToString(dr["Estado"]),
                            MotivoRechazo = dr["MotivoRechazo"] == DBNull.Value ? string.Empty : Convert.ToString(dr["MotivoRechazo"]),
                            IdOrdenFabricacion = dr["IdOrdenFabricacion"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IdOrdenFabricacion"]),
                            NumeroOrdenFab = dr["NumeroOrdenFab"] == DBNull.Value ? string.Empty : Convert.ToString(dr["NumeroOrdenFab"]),
                            EstadoOrdenFabricacion = dr["EstadoOrdenFabricacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["EstadoOrdenFabricacion"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entConsultaConstanciaDisponible> ConsultarConstanciasDisponibles(int? idCliente)
        {
            List<entConsultaConstanciaDisponible> lista = new List<entConsultaConstanciaDisponible>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Consulta_ConstanciasDisponibles", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", idCliente.HasValue && idCliente.Value > 0 ? (object)idCliente.Value : DBNull.Value);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConsultaConstanciaDisponible
                        {
                            IdConstancia = Convert.ToInt32(dr["IdConstancia"]),
                            NumeroConstancia = Convert.ToString(dr["NumeroConstancia"]),
                            FechaInternamiento = Convert.ToDateTime(dr["FechaInternamiento"]),
                            IdPedidoVenta = Convert.ToInt32(dr["IdPedidoVenta"]),
                            NumeroPedido = Convert.ToString(dr["NumeroPedido"]),
                            FechaLimiteEntrega = Convert.ToDateTime(dr["FechaLimiteEntrega"]),
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            RazonSocialCliente = Convert.ToString(dr["RazonSocialCliente"]),
                            DireccionEntrega = dr["DireccionEntrega"] == DBNull.Value ? string.Empty : Convert.ToString(dr["DireccionEntrega"]),
                            ProductosInternados = dr["ProductosInternados"] == DBNull.Value ? string.Empty : Convert.ToString(dr["ProductosInternados"]),
                            CantidadSacos = Convert.ToInt32(dr["CantidadSacos"]),
                            SacosRequeridosPedido = Convert.ToInt32(dr["SacosRequeridosPedido"]),
                            VolumenTotalToneladas = Convert.ToDecimal(dr["VolumenTotalToneladas"]),
                            LoteCompletoParaEnvio = Convert.ToBoolean(dr["LoteCompletoParaEnvio"]),
                            CodigoUbicacion = Convert.ToString(dr["CodigoUbicacion"]),
                            Zona = Convert.ToString(dr["Zona"]),
                            Pasillo = Convert.ToString(dr["Pasillo"]),
                            NumeroNotaTransferencia = Convert.ToString(dr["NumeroNotaTransferencia"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entConsultaOrdenEnvio> ConsultarOrdenesEnvio(DateTime? fechaInicio, DateTime? fechaFin, int? idCliente, int? idTransportista)
        {
            List<entConsultaOrdenEnvio> lista = new List<entConsultaOrdenEnvio>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Consulta_OrdenesEnvio", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.HasValue ? (object)fechaInicio.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin.HasValue ? (object)fechaFin.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente.HasValue && idCliente.Value > 0 ? (object)idCliente.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@IdTransportista", idTransportista.HasValue && idTransportista.Value > 0 ? (object)idTransportista.Value : DBNull.Value);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entConsultaOrdenEnvio
                        {
                            IdOrdenEnvio = Convert.ToInt32(dr["IdOrdenEnvio"]),
                            NumeroOrdenEnvio = Convert.ToString(dr["NumeroOrdenEnvio"]),
                            FechaProgramacion = Convert.ToDateTime(dr["FechaProgramacion"]),
                            IdPedidoVenta = Convert.ToInt32(dr["IdPedidoVenta"]),
                            NumeroPedido = Convert.ToString(dr["NumeroPedido"]),
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            RazonSocialCliente = Convert.ToString(dr["RazonSocialCliente"]),
                            IdConstancia = dr["IdConstancia"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IdConstancia"]),
                            NumeroConstancia = dr["NumeroConstancia"] == DBNull.Value ? string.Empty : Convert.ToString(dr["NumeroConstancia"]),
                            CantidadSacos = dr["CantidadSacos"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["CantidadSacos"]),
                            IdTransportista = dr["IdTransportista"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IdTransportista"]),
                            RazonSocialTransportista = dr["RazonSocialTransportista"] == DBNull.Value ? string.Empty : Convert.ToString(dr["RazonSocialTransportista"]),
                            PlacaVehiculo = dr["PlacaVehiculo"] == DBNull.Value ? string.Empty : Convert.ToString(dr["PlacaVehiculo"]),
                            TarifaFlete = Convert.ToDecimal(dr["TarifaFlete"]),
                            EstadoOrdenEnvio = Convert.ToString(dr["EstadoOrdenEnvio"]),
                            MotivoPostergacion = dr["MotivoPostergacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["MotivoPostergacion"]),
                            NumeroGuiaRemision = dr["NumeroGuiaRemision"] == DBNull.Value ? string.Empty : Convert.ToString(dr["NumeroGuiaRemision"]),
                            EstadoDespacho = Convert.ToString(dr["EstadoDespacho"]),
                            SalidaAutorizada = dr["SalidaAutorizada"] != DBNull.Value && Convert.ToBoolean(dr["SalidaAutorizada"]),
                            CodigoCargoEntrega = dr["CodigoCargoEntrega"] == DBNull.Value ? string.Empty : Convert.ToString(dr["CodigoCargoEntrega"])
                        });
                    }
                }
            }
            return lista;
        }
    }
}