using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaOrdenesFabricacion : Form
    {
        public FrmConsultaOrdenesFabricacion()
        {
            InitializeComponent();
        }

        private void FrmConsultaOrdenesFabricacion_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            LimpiarFiltros();
            Consultar();
        }

        private void CargarFiltros()
        {
            cboEstado.Items.Clear();
            cboEstado.Items.Add("Todos");
            cboEstado.Items.Add("PENDIENTE");
            cboEstado.Items.Add("CONFIRMADO");
            cboEstado.Items.Add("EN_PROCESO");
            cboEstado.Items.Add("COMPLETADO");
            cboEstado.Items.Add("ANULADO");
            cboEstado.SelectedIndex = 0;
        }

        private void LimpiarFiltros()
        {
            dtpFechaLimiteHasta.Value = DateTime.Today.AddDays(15);
            dtpFechaLimiteHasta.Checked = false;
            if (cboEstado.Items.Count > 0) cboEstado.SelectedIndex = 0;
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaLimiteHasta = dtpFechaLimiteHasta.Checked ? dtpFechaLimiteHasta.Value.Date : (DateTime?)null;
                string estado = cboEstado.SelectedItem != null ? cboEstado.SelectedItem.ToString() : "Todos";

                List<entConsultaOrdenFabricacion> lista = logConsultas.Instancia.ConsultarOrdenesFabricacion(
                    fechaLimiteHasta, estado);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                decimal totalTon = lista.Sum(x => x.VolumenRequeridoToneladas);
                lblResumen.Text = string.Format("Órdenes de fabricación encontradas: {0}  |  Volumen Total: {1:N2} TM", lista.Count, totalTon);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de órdenes de fabricación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdOrdenFabricacion"] != null) dgvResultados.Columns["IdOrdenFabricacion"].Visible = false;
            if (dgvResultados.Columns["IdPedidoVenta"] != null) dgvResultados.Columns["IdPedidoVenta"].Visible = false;

            if (dgvResultados.Columns["NumeroOrdenFab"] != null) dgvResultados.Columns["NumeroOrdenFab"].HeaderText = "Orden Fab.";
            if (dgvResultados.Columns["FechaEmision"] != null)
            {
                dgvResultados.Columns["FechaEmision"].HeaderText = "Emisión";
                dgvResultados.Columns["FechaEmision"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["FechaConfirmacionProduccion"] != null)
            {
                dgvResultados.Columns["FechaConfirmacionProduccion"].HeaderText = "Confirmación";
                dgvResultados.Columns["FechaConfirmacionProduccion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvResultados.Columns["FechaLimiteEntrega"] != null)
            {
                dgvResultados.Columns["FechaLimiteEntrega"].HeaderText = "Límite Entrega";
                dgvResultados.Columns["FechaLimiteEntrega"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["NumeroPedido"] != null) dgvResultados.Columns["NumeroPedido"].HeaderText = "Pedido";
            if (dgvResultados.Columns["RazonSocialCliente"] != null) dgvResultados.Columns["RazonSocialCliente"].HeaderText = "Cliente";
            if (dgvResultados.Columns["ProductosRequeridos"] != null) dgvResultados.Columns["ProductosRequeridos"].HeaderText = "Productos";
            if (dgvResultados.Columns["CantidadTotalSacos"] != null) dgvResultados.Columns["CantidadTotalSacos"].HeaderText = "Sacos";
            if (dgvResultados.Columns["VolumenRequeridoToneladas"] != null)
            {
                dgvResultados.Columns["VolumenRequeridoToneladas"].HeaderText = "Vol. (TM)";
                dgvResultados.Columns["VolumenRequeridoToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["Estado"] != null) dgvResultados.Columns["Estado"].HeaderText = "Estado";
            if (dgvResultados.Columns["Observacion"] != null) dgvResultados.Columns["Observacion"].HeaderText = "Observación";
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
