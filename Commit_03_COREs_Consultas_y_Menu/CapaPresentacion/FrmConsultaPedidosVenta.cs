using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaPedidosVenta : Form
    {
        public FrmConsultaPedidosVenta()
        {
            InitializeComponent();
        }

        private void FrmConsultaPedidosVenta_Load(object sender, EventArgs e)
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

                cboEstado.Items.Clear();
                cboEstado.Items.Add("Todos");
                cboEstado.Items.Add("CONFIRMADO");
                cboEstado.Items.Add("COMPLETADO");
                cboEstado.Items.Add("RECHAZADO");
                cboEstado.Items.Add("ANULADO");
                cboEstado.SelectedIndex = 0;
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
            if (cboEstado.Items.Count > 0) cboEstado.SelectedIndex = 0;
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                int? idCliente = cboCliente.SelectedValue != null ? Convert.ToInt32(cboCliente.SelectedValue) : 0;
                string estado = cboEstado.SelectedItem != null ? cboEstado.SelectedItem.ToString() : "Todos";

                List<entConsultaPedidoVenta> lista = logConsultas.Instancia.ConsultarPedidosVenta(
                    fechaInicio, fechaFin, idCliente, estado);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                decimal totalImporte = lista.Sum(x => x.ImporteTotal);
                decimal totalVolumen = lista.Sum(x => x.VolumenTotalToneladas);
                lblResumen.Text = string.Format("Pedidos encontrados: {0}  |  Volumen Total: {1:N2} TM  |  Importe Total: S/ {2:N2}", lista.Count, totalVolumen, totalImporte);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de pedidos de venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdPedidoVenta"] != null) dgvResultados.Columns["IdPedidoVenta"].Visible = false;
            if (dgvResultados.Columns["IdCliente"] != null) dgvResultados.Columns["IdCliente"].Visible = false;
            if (dgvResultados.Columns["DocumentoCliente"] != null) dgvResultados.Columns["DocumentoCliente"].Visible = false;
            if (dgvResultados.Columns["IdOrdenFabricacion"] != null) dgvResultados.Columns["IdOrdenFabricacion"].Visible = false;

            if (dgvResultados.Columns["NumeroPedido"] != null) dgvResultados.Columns["NumeroPedido"].HeaderText = "N° Pedido";
            if (dgvResultados.Columns["FechaPedido"] != null)
            {
                dgvResultados.Columns["FechaPedido"].HeaderText = "Fecha";
                dgvResultados.Columns["FechaPedido"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["FechaLimiteEntrega"] != null)
            {
                dgvResultados.Columns["FechaLimiteEntrega"].HeaderText = "Límite Entrega";
                dgvResultados.Columns["FechaLimiteEntrega"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["RazonSocialCliente"] != null) dgvResultados.Columns["RazonSocialCliente"].HeaderText = "Cliente";
            if (dgvResultados.Columns["DetalleProductos"] != null) dgvResultados.Columns["DetalleProductos"].HeaderText = "Productos";
            if (dgvResultados.Columns["CantidadTotalSacos"] != null) dgvResultados.Columns["CantidadTotalSacos"].HeaderText = "Sacos";
            if (dgvResultados.Columns["VolumenTotalToneladas"] != null)
            {
                dgvResultados.Columns["VolumenTotalToneladas"].HeaderText = "Vol. (TM)";
                dgvResultados.Columns["VolumenTotalToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["ImporteTotal"] != null)
            {
                dgvResultados.Columns["ImporteTotal"].HeaderText = "Importe (S/)";
                dgvResultados.Columns["ImporteTotal"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["Estado"] != null) dgvResultados.Columns["Estado"].HeaderText = "Estado PV";
            if (dgvResultados.Columns["MotivoRechazo"] != null) dgvResultados.Columns["MotivoRechazo"].HeaderText = "Motivo Rechazo";
            if (dgvResultados.Columns["NumeroOrdenFab"] != null) dgvResultados.Columns["NumeroOrdenFab"].HeaderText = "Orden Fab.";
            if (dgvResultados.Columns["EstadoOrdenFabricacion"] != null) dgvResultados.Columns["EstadoOrdenFabricacion"].HeaderText = "Est. OF";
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
