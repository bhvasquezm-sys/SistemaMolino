using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaAccesoDatos
{
    public class datFormulaNutricional
    {
        #region singleton
        private static readonly datFormulaNutricional _instancia = new datFormulaNutricional();
        public static datFormulaNutricional Instancia
        {
            get { return datFormulaNutricional._instancia; }
        }
        #endregion

        public List<entFormulaNutricional> Listar(bool incluirInactivos = false)
        {
            List<entFormulaNutricional> lista = new List<entFormulaNutricional>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormulaNutricional_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IncluirInactivos", incluirInactivos);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(MapearCabecera(dr));
                    }
                }
            }
            return lista;
        }

        public List<entFormulaDetalle> ListarDetalle(int idFormula)
        {
            List<entFormulaDetalle> lista = new List<entFormulaDetalle>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormulaNutricional_ListarDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdFormula", idFormula);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entFormulaDetalle
                        {
                            IdFormulaDetalle = Convert.ToInt32(dr["IdFormulaDetalle"]),
                            IdFormula = Convert.ToInt32(dr["IdFormula"]),
                            IdMateriaPrima = Convert.ToInt32(dr["IdMateriaPrima"]),
                            CodigoMateriaPrima = Convert.ToString(dr["CodigoMateriaPrima"]),
                            NombreMateriaPrima = Convert.ToString(dr["NombreMateriaPrima"]),
                            UnidadMedida = Convert.ToString(dr["UnidadMedida"]),
                            Porcentaje = Convert.ToDecimal(dr["Porcentaje"]),
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<entFormulaNutricional> Buscar(string texto, int? idProducto = null, bool incluirInactivos = false)
        {
            List<entFormulaNutricional> lista = new List<entFormulaNutricional>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormulaNutricional_Buscar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Texto", string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());
                cmd.Parameters.AddWithValue("@IdProducto", idProducto.HasValue && idProducto.Value > 0 ? (object)idProducto.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@IncluirInactivos", incluirInactivos);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(MapearCabecera(dr));
                    }
                }
            }
            return lista;
        }

        public bool Insertar(entFormulaNutricional ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormulaNutricional_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@IdProducto", ent.IdProducto);
                cmd.Parameters.AddWithValue("@Observacion", string.IsNullOrWhiteSpace(ent.Observacion) ? (object)DBNull.Value : ent.Observacion.Trim());

                SqlParameter paramDetalles = new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoFormulaDetalle",
                    Value = ConstruirTablaDetalles(ent.Detalles)
                };
                cmd.Parameters.Add(paramDetalles);

                SqlParameter paramId = new SqlParameter("@IdFormula", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramId);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                if (paramId.Value != DBNull.Value)
                {
                    ent.IdFormula = Convert.ToInt32(paramId.Value);
                }
                return filas > 0 || ent.IdFormula > 0;
            }
        }

        public bool Actualizar(entFormulaNutricional ent)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormulaNutricional_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdFormula", ent.IdFormula);
                cmd.Parameters.AddWithValue("@Codigo", ent.Codigo.Trim());
                cmd.Parameters.AddWithValue("@Nombre", ent.Nombre.Trim());
                cmd.Parameters.AddWithValue("@IdProducto", ent.IdProducto);
                cmd.Parameters.AddWithValue("@Observacion", string.IsNullOrWhiteSpace(ent.Observacion) ? (object)DBNull.Value : ent.Observacion.Trim());
                cmd.Parameters.AddWithValue("@Estado", ent.Estado);

                SqlParameter paramDetalles = new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoFormulaDetalle",
                    Value = ConstruirTablaDetalles(ent.Detalles)
                };
                cmd.Parameters.Add(paramDetalles);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Inhabilitar(int idFormula)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_FormulaNutricional_Inhabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdFormula", idFormula);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static DataTable ConstruirTablaDetalles(List<entFormulaDetalle> detalles)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdMateriaPrima", typeof(int));
            dt.Columns.Add("Porcentaje", typeof(decimal));

            if (detalles != null)
            {
                foreach (entFormulaDetalle item in detalles)
                {
                    dt.Rows.Add(item.IdMateriaPrima, item.Porcentaje);
                }
            }
            return dt;
        }

        private static entFormulaNutricional MapearCabecera(SqlDataReader dr)
        {
            return new entFormulaNutricional
            {
                IdFormula = Convert.ToInt32(dr["IdFormula"]),
                Codigo = Convert.ToString(dr["Codigo"]),
                Nombre = Convert.ToString(dr["Nombre"]),
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                CodigoProducto = Convert.ToString(dr["CodigoProducto"]),
                NombreProducto = Convert.ToString(dr["NombreProducto"]),
                EtapaNutricional = Convert.ToString(dr["EtapaNutricional"]),
                Observacion = dr["Observacion"] == DBNull.Value ? string.Empty : Convert.ToString(dr["Observacion"]),
                SumaPorcentaje = Convert.ToDecimal(dr["SumaPorcentaje"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}
