using System;
using System.Data.SqlClient;

namespace CapaAccesoDatos
{
    public class Conexion
    {
        #region singleton
        private static readonly Conexion _instancia = new Conexion();
        public static Conexion Instancia
        {
            get { return Conexion._instancia; }
        }
        #endregion

        private const string CadenaConexion =
            "Data Source=localhost; Initial Catalog=BD_MolinoBalanceados; Integrated Security=True;";

        public SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = CadenaConexion;
            return cn;
        }

        public bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (SqlConnection cn = Conectar())
                using (SqlCommand cmd = new SqlCommand("SELECT DB_NAME();", cn))
                {
                    cn.Open();
                    string nombreBaseDatos = Convert.ToString(cmd.ExecuteScalar());
                    mensaje = "Conexión exitosa a la base de datos: " + nombreBaseDatos + " (Servidor: " + cn.DataSource + ").";
                    return string.Equals(nombreBaseDatos, "BD_MolinoBalanceados", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception ex)
            {
                mensaje = "No se pudo conectar a BD_MolinoBalanceados: " + ex.Message;
                return false;
            }
        }
    }
}
