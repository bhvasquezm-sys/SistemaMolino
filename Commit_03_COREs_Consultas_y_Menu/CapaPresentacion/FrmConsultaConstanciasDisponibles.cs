using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaConstanciasDisponibles : Form
    {
        public FrmConsultaConstanciasDisponibles()
        {
            InitializeComponent();
        }

        private void FrmConsultaConstanciasDisponibles_Load(object sender, EventArgs e)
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
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                int? idCliente = cboCliente.SelectedValue != null ? Convert.ToInt32(cboCliente.SelectedValue) : 0;

                List<entConsultaConstanciaDisponible> lista = logConsultas.Instancia.ConsultarConstanciasDisponibles(
                    fechaInicio, fechaFin, idCliente);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                int totalSacos = lista.Sum(x => x.CantidadSacos);
                lblResumen.Text = string.Format("Constancias disponibles: {0}  |  Total Sacos en Almacén: {1}", lista.Count, totalSacos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de constancias disponibles", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdConstancia"] != null) dgvResultados.Columns["IdConstancia"].Visible = false;
            if (dgvResultados.Columns["IdPedidoVenta"] != null) dgvResultados.Columns["IdPedidoVenta"].Visible = false;
            if (dgvResultados.Columns["IdCliente"] != null) dgvResultados.Columns["IdCliente"].Visible = false;
            if (dgvResultados.Columns["DireccionEntrega"] != null) dgvResultados.Columns["DireccionEntrega"].Visible = false;
            if (dgvResultados.Columns["Zona"] != null) dgvResultados.Columns["Zona"].Visible = false;
            if (dgvResultados.Columns["Pasillo"] != null) dgvResultados.Columns["Pasillo"].Visible = false;

            if (dgvResultados.Columns["NumeroConstancia"] != null) dgvResultados.Columns["NumeroConstancia"].HeaderText = "Constancia";
            if (dgvResultados.Columns["FechaInternamiento"] != null)
            {
                dgvResultados.Columns["FechaInternamiento"].HeaderText = "Internamiento";
                dgvResultados.Columns["FechaInternamiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["NumeroPedido"] != null) dgvResultados.Columns["NumeroPedido"].HeaderText = "Pedido";
            if (dgvResultados.Columns["FechaLimiteEntrega"] != null)
            {
                dgvResultados.Columns["FechaLimiteEntrega"].HeaderText = "Límite Entrega";
                dgvResultados.Columns["FechaLimiteEntrega"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["RazonSocialCliente"] != null) dgvResultados.Columns["RazonSocialCliente"].HeaderText = "Cliente";
            if (dgvResultados.Columns["ProductosInternados"] != null) dgvResultados.Columns["ProductosInternados"].HeaderText = "Productos / Lotes";
            if (dgvResultados.Columns["CantidadSacos"] != null) dgvResultados.Columns["CantidadSacos"].HeaderText = "Sacos Int.";
            if (dgvResultados.Columns["SacosRequeridosPedido"] != null) dgvResultados.Columns["SacosRequeridosPedido"].HeaderText = "Sacos Req.";
            if (dgvResultados.Columns["VolumenTotalToneladas"] != null)
            {
                dgvResultados.Columns["VolumenTotalToneladas"].HeaderText = "Vol. (TM)";
                dgvResultados.Columns["VolumenTotalToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["LoteCompletoParaEnvio"] != null) dgvResultados.Columns["LoteCompletoParaEnvio"].HeaderText = "Lote Completo";
            if (dgvResultados.Columns["CodigoUbicacion"] != null) dgvResultados.Columns["CodigoUbicacion"].HeaderText = "Ubicación";
            if (dgvResultados.Columns["NumeroNotaTransferencia"] != null) dgvResultados.Columns["NumeroNotaTransferencia"].HeaderText = "Nota Transf.";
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
