using CapaAccesoDatos;

namespace CapaLogicaNegocio
{
    public class logConexion
    {
        #region singleton
        private static readonly logConexion _instancia = new logConexion();
        public static logConexion Instancia
        {
            get { return logConexion._instancia; }
        }
        #endregion

        public bool ProbarConexion(out string mensaje)
        {
            return Conexion.Instancia.ProbarConexion(out mensaje);
        }
    }
}
