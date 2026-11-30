using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaOrdenesEnvio : Form
    {
        public FrmConsultaOrdenesEnvio()
        {
            InitializeComponent();
        }

        private void FrmConsultaOrdenesEnvio_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            LimpiarFiltros();
            Consultar();
        }

        private void CargarFiltros()
        {
            try
            {
                List<entCliente> clientes = logCliente.Instancia.Listar(true);
                clientes.Insert(0, new entCliente { IdCliente = 0, RazonSocial = "Todos" });
                cboCliente.DataSource = null;
                cboCliente.DisplayMember = "RazonSocial";
                cboCliente.ValueMember = "IdCliente";
                cboCliente.DataSource = clientes;

                List<entTransportista> transportistas = logTransportista.Instancia.Listar(true);
                transportistas.Insert(0, new entTransportista { IdTransportista = 0, RazonSocial = "Todos" });
                cboTransportista.DataSource = null;
                cboTransportista.DisplayMember = "RazonSocial";
                cboTransportista.ValueMember = "IdTransportista";
                cboTransportista.DataSource = transportistas;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar filtros", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFiltros()
        {
            dtpFechaInicio.Value = DateTime.Today.AddDays(-30);
            dtpFechaInicio.Checked = false;
            dtpFechaFin.Value = DateTime.Today;
            dtpFechaFin.Checked = false;
            if (cboCliente.Items.Count > 0) cboCliente.SelectedIndex = 0;
            if (cboTransportista.Items.Count > 0) cboTransportista.SelectedIndex = 0;
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                int? idCliente = cboCliente.SelectedValue != null ? Convert.ToInt32(cboCliente.SelectedValue) : 0;
                int? idTransportista = cboTransportista.SelectedValue != null ? Convert.ToInt32(cboTransportista.SelectedValue) : 0;

                List<entConsultaOrdenEnvio> lista = logConsultas.Instancia.ConsultarOrdenesEnvio(
                    fechaInicio, fechaFin, idCliente, idTransportista);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                decimal totalFlete = lista.Sum(x => x.TarifaFlete);
                lblResumen.Text = string.Format("Órdenes de envío encontradas: {0}  |  Flete Total: S/ {1:N2}", lista.Count, totalFlete);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de órdenes de envío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdOrdenEnvio"] != null) dgvResultados.Columns["IdOrdenEnvio"].Visible = false;
            if (dgvResultados.Columns["IdPedidoVenta"] != null) dgvResultados.Columns["IdPedidoVenta"].Visible = false;
            if (dgvResultados.Columns["IdCliente"] != null) dgvResultados.Columns["IdCliente"].Visible = false;
            if (dgvResultados.Columns["IdConstancia"] != null) dgvResultados.Columns["IdConstancia"].Visible = false;
            if (dgvResultados.Columns["IdTransportista"] != null) dgvResultados.Columns["IdTransportista"].Visible = false;

            if (dgvResultados.Columns["NumeroOrdenEnvio"] != null) dgvResultados.Columns["NumeroOrdenEnvio"].HeaderText = "Orden Envío";
            if (dgvResultados.Columns["FechaProgramacion"] != null)
            {
                dgvResultados.Columns["FechaProgramacion"].HeaderText = "Fecha Prog.";
                dgvResultados.Columns["FechaProgramacion"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["NumeroPedido"] != null) dgvResultados.Columns["NumeroPedido"].HeaderText = "Pedido";
            if (dgvResultados.Columns["RazonSocialCliente"] != null) dgvResultados.Columns["RazonSocialCliente"].HeaderText = "Cliente";
            if (dgvResultados.Columns["NumeroConstancia"] != null) dgvResultados.Columns["NumeroConstancia"].HeaderText = "Constancia";
            if (dgvResultados.Columns["CantidadSacos"] != null) dgvResultados.Columns["CantidadSacos"].HeaderText = "Sacos";
            if (dgvResultados.Columns["RazonSocialTransportista"] != null) dgvResultados.Columns["RazonSocialTransportista"].HeaderText = "Transportista";
            if (dgvResultados.Columns["PlacaVehiculo"] != null) dgvResultados.Columns["PlacaVehiculo"].HeaderText = "Placa";
            if (dgvResultados.Columns["TarifaFlete"] != null)
            {
                dgvResultados.Columns["TarifaFlete"].HeaderText = "Flete (S/)";
                dgvResultados.Columns["TarifaFlete"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["EstadoOrdenEnvio"] != null) dgvResultados.Columns["EstadoOrdenEnvio"].HeaderText = "Estado OE";
            if (dgvResultados.Columns["MotivoPostergacion"] != null) dgvResultados.Columns["MotivoPostergacion"].HeaderText = "Motivo Post.";
            if (dgvResultados.Columns["NumeroGuiaRemision"] != null) dgvResultados.Columns["NumeroGuiaRemision"].HeaderText = "N° Guía";
            if (dgvResultados.Columns["EstadoDespacho"] != null) dgvResultados.Columns["EstadoDespacho"].HeaderText = "Est. Despacho";
            if (dgvResultados.Columns["SalidaAutorizada"] != null) dgvResultados.Columns["SalidaAutorizada"].HeaderText = "Salida Aut.";
            if (dgvResultados.Columns["CodigoCargoEntrega"] != null) dgvResultados.Columns["CodigoCargoEntrega"].HeaderText = "Cargo";
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFiltros();
            Consultar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
