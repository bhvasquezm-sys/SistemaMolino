using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datOrdenCompra
    {
        #region singleton
        private static readonly datOrdenCompra _instancia = new datOrdenCompra();
        public static datOrdenCompra Instancia
        {
            get { return datOrdenCompra._instancia; }
        }
        #endregion

        public List<entMateriaPrimaStockBajo> ListarStockBajo()
        {
            List<entMateriaPrimaStockBajo> lista = new List<entMateriaPrimaStockBajo>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenCompra_ListarStockBajo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entMateriaPrimaStockBajo
                        {
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            Codigo = Convert.ToString(dr["Codigo"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            UnidadMedida = Convert.ToString(dr["UnidadMedida"]),
                            StockMinimo = Convert.ToDecimal(dr["StockMinimo"]),
                            StockActual = Convert.ToDecimal(dr["StockActual"]),
                            DeficitToneladas = Convert.ToDecimal(dr["DeficitToneladas"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entOrdenCompra> Listar()
        {
            List<entOrdenCompra> lista = new List<entOrdenCompra>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenCompra_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entOrdenCompra
                        {
                            IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                            NumeroOrden = Convert.ToString(dr["NumeroOrden"]),
                            FechaEmision = Convert.ToDateTime(dr["FechaEmision"]),
                            FechaEnvio = dr["FechaEnvio"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaEnvio"]),
                            IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                            RucProveedor = Convert.ToString(dr["RucProveedor"]),
                            RazonSocialProveedor = Convert.ToString(dr["RazonSocialProveedor"]),
                            IdFormaPago = Convert.ToInt32(dr["IdFormaPago"]),
                            FormaPago = Convert.ToString(dr["FormaPago"]),
                            ImporteTotal = Convert.ToDecimal(dr["ImporteTotal"]),
                            Observacion = dr["Observacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Observacion"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entDetalleOrdenCompra> ListarDetalle(int idOrdenCompra)
        {
            List<entDetalleOrdenCompra> lista = new List<entDetalleOrdenCompra>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenCompra_ListarDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenCompra", idOrdenCompra);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entDetalleOrdenCompra
                        {
                            IdDetalleOC = Convert.ToInt32(dr["IdDetalleOC"]),
                            IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            CodigoMateriaPrima = Convert.ToString(dr["CodigoMateriaPrima"]),
                            NombreMateriaPrima = Convert.ToString(dr["NombreMateriaPrima"]),
                            UnidadMedida = Convert.ToString(dr["UnidadMedida"]),
                            CantidadToneladas = Convert.ToDecimal(dr["CantidadToneladas"]),
                            CantidadRecibidaToneladas = Convert.ToDecimal(dr["CantidadRecibidaToneladas"]),
                            SaldoPendienteToneladas = Convert.ToDecimal(dr["SaldoPendienteToneladas"]),
                            PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]),
                            Subtotal = Convert.ToDecimal(dr["Subtotal"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entOrdenCompra ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenCompra_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProveedor", ent.IdProveedor);
                cmd.Parameters.AddWithValue("@IdFormaPago", ent.IdFormaPago);
                cmd.Parameters.AddWithValue("@Observacion", string.IsNullOrWhiteSpace(ent.Observacion) ? (object)DBNull.Value : ent.Observacion.Trim());
                cmd.Parameters.AddWithValue("@NumeroOrden", string.IsNullOrWhiteSpace(ent.NumeroOrden) ? (object)DBNull.Value : ent.NumeroOrden.Trim());

                SqlParameter paramDetalles = new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoDetalleOrdenCompra",
                    Value = ConstruirTablaDetalles(ent.Detalles)
                };
                cmd.Parameters.Add(paramDetalles);

                SqlParameter paramId = new SqlParameter("@IdOrdenCompra", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdOrdenCompra = Convert.ToInt32(paramId.Value);
                }
                return filas != 0 || ent.IdOrdenCompra > 0;
            }
        }

        public bool EnviarProveedor(int idOrdenCompra)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenCompra_EnviarProveedor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenCompra", idOrdenCompra);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        public bool Anular(int idOrdenCompra)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenCompra_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenCompra", idOrdenCompra);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        private static DataTable ConstruirTablaDetalles(List<entDetalleOrdenCompra> detalles)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdMateriaPrima", typeof(int));
            dt.Columns.Add("CantidadToneladas", typeof(decimal));
            dt.Columns.Add("PrecioUnitario", typeof(decimal));

            if (detalles != null)
            {
                foreach (entDetalleOrdenCompra item in detalles)
                {
                    dt.Rows.Add(item.IdMateriaPrima, item.CantidadToneladas, item.PrecioUnitario);
                }
            }
            return dt;
        }
    }
}
