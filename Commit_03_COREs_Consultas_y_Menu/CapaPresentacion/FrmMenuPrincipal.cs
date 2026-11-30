using System;
using System.Windows.Forms;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            ActualizarEstadoConexion(false);
        }

        private void ActualizarEstadoConexion(bool mostrarMensaje)
        {
            string mensaje;
            bool conectado = logConexion.Instancia.ProbarConexion(out mensaje);
            lblEstadoConexion.Text = "Estado: " + mensaje;

            if (mostrarMensaje)
            {
                MessageBox.Show(
                    mensaje,
                    "Prueba de Conexión - BD_MolinoBalanceados",
                    MessageBoxButtons.OK,
                    conectado ? MessageBoxIcon.Information : MessageBoxIcon.Error
                );
            }
        }

        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            ActualizarEstadoConexion(true);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            using (T frm = new T())
            {
                frm.ShowDialog(this);
            }
        }

        private void MostrarModuloPendiente()
        {
            MessageBox.Show("Módulo pendiente de integración en esta rama.", "Menú Principal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuMantProveedor_Click(object sender, EventArgs e) { AbrirFormulario<FrmProveedor>(); }
        private void mnuMantFormaPago_Click(object sender, EventArgs e) { AbrirFormulario<FrmFormaPago>(); }
        private void mnuMantMateriaPrima_Click(object sender, EventArgs e) { AbrirFormulario<FrmMateriaPrima>(); }
        private void mnuMantSilo_Click(object sender, EventArgs e) { AbrirFormulario<FrmSilo>(); }
        private void mnuMantUbicacionAlmacen_Click(object sender, EventArgs e) { AbrirFormulario<FrmUbicacionAlmacen>(); }
        private void mnuMantCliente_Click(object sender, EventArgs e) { AbrirFormulario<FrmCliente>(); }
        private void mnuMantProductoBalanceado_Click(object sender, EventArgs e) { AbrirFormulario<FrmProductoBalanceado>(); }
        private void mnuMantTransportista_Click(object sender, EventArgs e) { AbrirFormulario<FrmTransportista>(); }
        private void mnuMantUnidadVehicular_Click(object sender, EventArgs e) { AbrirFormulario<FrmUnidadVehicular>(); }
        private void mnuMantFormulaNutricional_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }
        private void mnuMantOperarioProduccion_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }

        private void mnuOpOrdenCompra_Click(object sender, EventArgs e) { AbrirFormulario<FrmOrdenCompra>(); }
        private void mnuOpNotaIngreso_Click(object sender, EventArgs e) { AbrirFormulario<FrmNotaIngreso>(); }
        private void mnuOpSalidaAbastecimiento_Click(object sender, EventArgs e) { AbrirFormulario<FrmSalidaAbastecimiento>(); }
        private void mnuOpConstanciaInternamiento_Click(object sender, EventArgs e) { AbrirFormulario<FrmConstanciaInternamiento>(); }
        private void mnuOpGuiaRemision_Click(object sender, EventArgs e) { AbrirFormulario<FrmGuiaRemision>(); }

        private void mnuOpPedidoVenta_Click(object sender, EventArgs e) { AbrirFormulario<FrmPedidoVenta>(); }
        private void mnuOpOrdenFabricacion_Click(object sender, EventArgs e) { AbrirFormulario<FrmOrdenFabricacion>(); }
        private void mnuOpOrdenEnvio_Click(object sender, EventArgs e) { AbrirFormulario<FrmOrdenEnvio>(); }

        private void mnuOpSolicitudMateriaPrima_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }
        private void mnuOpLoteProducto_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }
        private void mnuOpNotaTransferencia_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }

        private void mnuConsOrdenesCompra_Click(object sender, EventArgs e) { AbrirFormulario<FrmConsultaOrdenesCompra>(); }
        private void mnuConsExistenciasSilo_Click(object sender, EventArgs e) { AbrirFormulario<FrmConsultaExistenciasSilo>(); }
        private void mnuConsMovimientosAlmacen_Click(object sender, EventArgs e) { AbrirFormulario<FrmConsultaMovimientosAlmacen>(); }

        private void mnuConsPedidosVenta_Click(object sender, EventArgs e) { AbrirFormulario<FrmConsultaPedidosVenta>(); }
        private void mnuConsConstanciasDisponibles_Click(object sender, EventArgs e) { AbrirFormulario<FrmConsultaConstanciasDisponibles>(); }
        private void mnuConsOrdenesEnvio_Click(object sender, EventArgs e) { AbrirFormulario<FrmConsultaOrdenesEnvio>(); }

        private void mnuConsOrdenesFabricacion_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }
        private void mnuConsLotesProducto_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }
        private void mnuConsNotasTransferencia_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }

        private void btnFase1OrdenCompra_Click(object sender, EventArgs e) { AbrirFormulario<FrmOrdenCompra>(); }
        private void btnFase1NotaIngreso_Click(object sender, EventArgs e) { AbrirFormulario<FrmNotaIngreso>(); }

        private void btnFase2PedidoVenta_Click(object sender, EventArgs e) { AbrirFormulario<FrmPedidoVenta>(); }
        private void btnFase2OrdenFabricacion_Click(object sender, EventArgs e) { AbrirFormulario<FrmOrdenFabricacion>(); }
        private void btnFase2SolicitudMP_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }
        private void btnFase2SalidaAbastecimiento_Click(object sender, EventArgs e) { AbrirFormulario<FrmSalidaAbastecimiento>(); }
        private void btnFase2LoteProducto_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }
        private void btnFase2NotaTransferencia_Click(object sender, EventArgs e) { MostrarModuloPendiente(); }

        private void btnFase3ConstanciaInternamiento_Click(object sender, EventArgs e) { AbrirFormulario<FrmConstanciaInternamiento>(); }
        private void btnFase3OrdenEnvio_Click(object sender, EventArgs e) { AbrirFormulario<FrmOrdenEnvio>(); }
        private void btnFase3GuiaRemision_Click(object sender, EventArgs e) { AbrirFormulario<FrmGuiaRemision>(); }
    }
}
