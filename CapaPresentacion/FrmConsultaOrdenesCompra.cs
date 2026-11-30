using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaOrdenesCompra : Form
    {
        public FrmConsultaOrdenesCompra()
        {
            InitializeComponent();
        }

        private void FrmConsultaOrdenesCompra_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            LimpiarFiltros();
            Consultar();
        }

        private void CargarFiltros()
        {
            try
            {
                List<entProveedor> proveedores = logProveedor.Instancia.Listar(true);
                proveedores.Insert(0, new entProveedor { IdProveedor = 0, RazonSocial = "Todos" });
                cboProveedor.DataSource = null;
                cboProveedor.DisplayMember = "RazonSocial";
                cboProveedor.ValueMember = "IdProveedor";
                cboProveedor.DataSource = proveedores;

                cboEstado.Items.Clear();
                cboEstado.Items.Add("Todos");
                cboEstado.Items.Add("PENDIENTE");
                cboEstado.Items.Add("ENVIADA");
                cboEstado.Items.Add("ATENDIDA_PARCIAL");
                cboEstado.Items.Add("COMPLETADO");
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
            if (cboProveedor.Items.Count > 0) cboProveedor.SelectedIndex = 0;
            if (cboEstado.Items.Count > 0) cboEstado.SelectedIndex = 0;
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                int? idProveedor = cboProveedor.SelectedValue != null ? Convert.ToInt32(cboProveedor.SelectedValue) : 0;
                string estado = cboEstado.SelectedItem != null ? cboEstado.SelectedItem.ToString() : "Todos";

                List<entConsultaOrdenCompra> lista = logConsultas.Instancia.ConsultarOrdenesCompra(
                    fechaInicio, fechaFin, idProveedor, estado);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                decimal totalImporte = lista.Sum(x => x.ImporteTotal);
                lblResumen.Text = string.Format("Registros encontrados: {0}  |  Importe Total: S/ {1:N2}", lista.Count, totalImporte);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de órdenes de compra", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdOrdenCompra"] != null) dgvResultados.Columns["IdOrdenCompra"].Visible = false;
            if (dgvResultados.Columns["IdProveedor"] != null) dgvResultados.Columns["IdProveedor"].Visible = false;
            if (dgvResultados.Columns["RucProveedor"] != null) dgvResultados.Columns["RucProveedor"].Visible = false;
            if (dgvResultados.Columns["FechaEnvio"] != null) dgvResultados.Columns["FechaEnvio"].Visible = false;

            if (dgvResultados.Columns["NumeroOrden"] != null) dgvResultados.Columns["NumeroOrden"].HeaderText = "N° Orden";
            if (dgvResultados.Columns["FechaEmision"] != null)
            {
                dgvResultados.Columns["FechaEmision"].HeaderText = "Emisión";
                dgvResultados.Columns["FechaEmision"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["RazonSocialProveedor"] != null) dgvResultados.Columns["RazonSocialProveedor"].HeaderText = "Proveedor";
            if (dgvResultados.Columns["FormaPago"] != null) dgvResultados.Columns["FormaPago"].HeaderText = "Forma Pago";
            if (dgvResultados.Columns["TotalToneladasSolicitadas"] != null)
            {
                dgvResultados.Columns["TotalToneladasSolicitadas"].HeaderText = "Solic. (TM)";
                dgvResultados.Columns["TotalToneladasSolicitadas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["TotalToneladasRecibidas"] != null)
            {
                dgvResultados.Columns["TotalToneladasRecibidas"].HeaderText = "Recib. (TM)";
                dgvResultados.Columns["TotalToneladasRecibidas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["ImporteTotal"] != null)
            {
                dgvResultados.Columns["ImporteTotal"].HeaderText = "Importe (S/)";
                dgvResultados.Columns["ImporteTotal"].DefaultCellStyle.Format = "N2";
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
