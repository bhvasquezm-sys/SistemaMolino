using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datPedidoVenta
    {
        #region singleton
        private static readonly datPedidoVenta _instancia = new datPedidoVenta();
        public static datPedidoVenta Instancia
        {
            get { return datPedidoVenta._instancia; }
        }
        #endregion

        public List<entPedidoVenta> Listar()
        {
            List<entPedidoVenta> lista = new List<entPedidoVenta>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_PedidoVenta_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entPedidoVenta
                        {
                            IdPedidoVenta = Convert.ToInt32(dr["IdPedidoVenta"]),
                            NumeroPedido = Convert.ToString(dr["NumeroPedido"]),
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            DocumentoCliente = Convert.ToString(dr["DocumentoCliente"]),
                            RazonSocialCliente = Convert.ToString(dr["RazonSocialCliente"]),
                            FechaPedido = Convert.ToDateTime(dr["FechaPedido"]),
                            FechaLimiteEntrega = Convert.ToDateTime(dr["FechaLimiteEntrega"]),
                            CantidadTotalSacos = Convert.ToInt32(dr["CantidadTotalSacos"]),
                            VolumenTotalToneladas = Convert.ToDecimal(dr["VolumenTotalToneladas"]),
                            ImporteTotal = Convert.ToDecimal(dr["ImporteTotal"]),
                            MotivoRechazo = dr["MotivoRechazo"] == DBNull.Value ? string.Empty : Convert.ToString(dr["MotivoRechazo"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entDetallePedidoVenta> ListarDetalle(int idPedidoVenta)
        {
            List<entDetallePedidoVenta> lista = new List<entDetallePedidoVenta>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_PedidoVenta_ListarDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPedidoVenta", idPedidoVenta);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entDetallePedidoVenta
                        {
                            IdDetallePV = Convert.ToInt32(dr["IdDetallePV"]),
                            IdPedidoVenta = Convert.ToInt32(dr["IdPedidoVenta"]),
                            IdProducto = Convert.ToInt32(dr["IdProducto"]),
                            CodigoProducto = Convert.ToString(dr["CodigoProducto"]),
                            NombreProducto = Convert.ToString(dr["NombreProducto"]),
                            EtapaNutricional = Convert.ToString(dr["EtapaNutricional"]),
                            CantidadSacos = Convert.ToInt32(dr["CantidadSacos"]),
                            PesoSacoKg = Convert.ToInt32(dr["PesoSacoKg"]),
                            CantidadToneladas = Convert.ToDecimal(dr["CantidadToneladas"]),
                            PrecioPorTonelada = Convert.ToDecimal(dr["PrecioPorTonelada"]),
                            Subtotal = Convert.ToDecimal(dr["Subtotal"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entPedidoVenta ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_PedidoVenta_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", ent.IdCliente);
                cmd.Parameters.AddWithValue("@FechaLimiteEntrega", ent.FechaLimiteEntrega);
                cmd.Parameters.AddWithValue("@PlazoViable", ent.PlazoViable);
                cmd.Parameters.AddWithValue("@MotivoRechazo", string.IsNullOrWhiteSpace(ent.MotivoRechazo) ? (object)DBNull.Value : ent.MotivoRechazo.Trim());
                cmd.Parameters.AddWithValue("@NumeroPedido", string.IsNullOrWhiteSpace(ent.NumeroPedido) ? (object)DBNull.Value : ent.NumeroPedido.Trim());

                SqlParameter paramDetalles = new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoDetallePedidoVenta",
                    Value = ConstruirTablaDetalles(ent.Detalles)
                };
                cmd.Parameters.Add(paramDetalles);

                SqlParameter paramId = new SqlParameter("@IdPedidoVenta", SqlDbType.Int)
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
                    ent.IdPedidoVenta = Convert.ToInt32(paramId.Value);
                }
                if (paramEstado.Value != DBNull.Value)
                {
                    ent.Estado = Convert.ToString(paramEstado.Value);
                }
                return filas != 0 || ent.IdPedidoVenta > 0;
            }
        }

        public bool Anular(int idPedidoVenta)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_PedidoVenta_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPedidoVenta", idPedidoVenta);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        private static DataTable ConstruirTablaDetalles(List<entDetallePedidoVenta> detalles)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdProducto", typeof(int));
            dt.Columns.Add("CantidadSacos", typeof(int));

            if (detalles != null)
            {
                foreach (entDetallePedidoVenta item in detalles)
                {
                    dt.Rows.Add(item.IdProducto, item.CantidadSacos);
                }
            }
            return dt;
        }
    }
}
