using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaMovimientosAlmacen : Form
    {
        public FrmConsultaMovimientosAlmacen()
        {
            InitializeComponent();
        }

        private void FrmConsultaMovimientosAlmacen_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            LimpiarFiltros();
            Consultar();
        }

        private void CargarFiltros()
        {
            cboTipoMovimiento.Items.Clear();
            cboTipoMovimiento.Items.Add("Todos");
            cboTipoMovimiento.Items.Add("INGRESO");
            cboTipoMovimiento.Items.Add("ABASTECIMIENTO");
            cboTipoMovimiento.Items.Add("INTERNAMIENTO");
            cboTipoMovimiento.Items.Add("DESPACHO");
            cboTipoMovimiento.SelectedIndex = 0;
        }

        private void LimpiarFiltros()
        {
            dtpFechaInicio.Value = DateTime.Today.AddDays(-30);
            dtpFechaInicio.Checked = false;
            dtpFechaFin.Value = DateTime.Today;
            dtpFechaFin.Checked = false;
            if (cboTipoMovimiento.Items.Count > 0) cboTipoMovimiento.SelectedIndex = 0;
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                string tipo = cboTipoMovimiento.SelectedItem != null ? cboTipoMovimiento.SelectedItem.ToString() : "Todos";

                List<entConsultaMovimientoAlmacen> lista = logConsultas.Instancia.ConsultarMovimientosAlmacen(
                    fechaInicio, fechaFin, tipo);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                lblResumen.Text = "Movimientos encontrados: " + lista.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de movimientos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["TipoMovimiento"] != null) dgvResultados.Columns["TipoMovimiento"].HeaderText = "Tipo Movimiento";
            if (dgvResultados.Columns["NumeroDocumento"] != null) dgvResultados.Columns["NumeroDocumento"].HeaderText = "N° Documento";
            if (dgvResultados.Columns["FechaMovimiento"] != null)
            {
                dgvResultados.Columns["FechaMovimiento"].HeaderText = "Fecha";
                dgvResultados.Columns["FechaMovimiento"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvResultados.Columns["DescripcionItem"] != null) dgvResultados.Columns["DescripcionItem"].HeaderText = "Ítem / Cliente";
            if (dgvResultados.Columns["UbicacionOrigenDestino"] != null) dgvResultados.Columns["UbicacionOrigenDestino"].HeaderText = "Ubicación / Destino";
            if (dgvResultados.Columns["Cantidad"] != null)
            {
                dgvResultados.Columns["Cantidad"].HeaderText = "Cantidad";
                dgvResultados.Columns["Cantidad"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["Unidad"] != null) dgvResultados.Columns["Unidad"].HeaderText = "Unidad";
            if (dgvResultados.Columns["DocumentoReferencia"] != null) dgvResultados.Columns["DocumentoReferencia"].HeaderText = "Referencia";
            if (dgvResultados.Columns["Estado"] != null) dgvResultados.Columns["Estado"].HeaderText = "Estado";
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
