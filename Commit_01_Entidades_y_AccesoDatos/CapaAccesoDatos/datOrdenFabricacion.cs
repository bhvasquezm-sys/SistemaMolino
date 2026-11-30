using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datOrdenFabricacion
    {
        #region singleton
        private static readonly datOrdenFabricacion _instancia = new datOrdenFabricacion();
        public static datOrdenFabricacion Instancia
        {
            get { return datOrdenFabricacion._instancia; }
        }
        #endregion

        public List<entOrdenFabricacion> Listar()
        {
            List<entOrdenFabricacion> lista = new List<entOrdenFabricacion>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenFabricacion_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entOrdenFabricacion
                        {
                            IdOrdenFabricacion = Convert.ToInt32(dr["IdOrdenFabricacion"]),
                            NumeroOrdenFab = Convert.ToString(dr["NumeroOrdenFab"]),
                            IdPedidoVenta = Convert.ToInt32(dr["IdPedidoVenta"]),
                            NumeroPedido = Convert.ToString(dr["NumeroPedido"]),
                            RazonSocialCliente = Convert.ToString(dr["RazonSocialCliente"]),
                            Productos = dr["Productos"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Productos"]),
                            FechaEmision = Convert.ToDateTime(dr["FechaEmision"]),
                            FechaLimiteEntrega = Convert.ToDateTime(dr["FechaLimiteEntrega"]),
                            VolumenRequeridoToneladas = Convert.ToDecimal(dr["VolumenRequeridoToneladas"]),
                            CantidadTotalSacos = Convert.ToInt32(dr["CantidadTotalSacos"]),
                            FechaConfirmacionProduccion = dr["FechaConfirmacionProduccion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaConfirmacionProduccion"]),
                            Observacion = dr["Observacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Observacion"]),
                            Estado = Convert.ToString(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Registrar(entOrdenFabricacion ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenFabricacion_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPedidoVenta", ent.IdPedidoVenta);
                cmd.Parameters.AddWithValue("@Observacion", string.IsNullOrWhiteSpace(ent.Observacion) ? (object)DBNull.Value : ent.Observacion.Trim());
                cmd.Parameters.AddWithValue("@NumeroOrdenFab", string.IsNullOrWhiteSpace(ent.NumeroOrdenFab) ? (object)DBNull.Value : ent.NumeroOrdenFab.Trim());

                SqlParameter paramId = new SqlParameter("@IdOrdenFabricacion", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdOrdenFabricacion = Convert.ToInt32(paramId.Value);
                }
                return filas != 0 || ent.IdOrdenFabricacion > 0;
            }
        }

        public bool ConfirmarRecepcion(int idOrdenFabricacion)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenFabricacion_ConfirmarRecepcion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenFabricacion", idOrdenFabricacion);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }

        public bool Anular(int idOrdenFabricacion)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_OrdenFabricacion_Anular", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdOrdenFabricacion", idOrdenFabricacion);
                cn.Open();
                return cmd.ExecuteNonQuery() != 0;
            }
        }
    }
}
