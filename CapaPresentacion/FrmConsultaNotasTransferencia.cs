using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaNotasTransferencia : Form
    {
        public FrmConsultaNotasTransferencia()
        {
            InitializeComponent();
        }

        private void FrmConsultaNotasTransferencia_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            LimpiarFiltros();
            Consultar();
        }

        private void CargarFiltros()
        {
            cboEstadoRecepcion.Items.Clear();
            cboEstadoRecepcion.Items.Add("Todos");
            cboEstadoRecepcion.Items.Add("PENDIENTE");
            cboEstadoRecepcion.Items.Add("CONFORME");
            cboEstadoRecepcion.Items.Add("DISCONFORME");
            cboEstadoRecepcion.SelectedIndex = 0;
        }

        private void LimpiarFiltros()
        {
            dtpFechaInicio.Value = DateTime.Today.AddDays(-30);
            dtpFechaInicio.Checked = false;
            dtpFechaFin.Value = DateTime.Today;
            dtpFechaFin.Checked = false;
            if (cboEstadoRecepcion.Items.Count > 0) cboEstadoRecepcion.SelectedIndex = 0;
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                string estadoRecep = cboEstadoRecepcion.SelectedItem != null ? cboEstadoRecepcion.SelectedItem.ToString() : "Todos";

                List<entConsultaNotaTransferencia> lista = logConsultas.Instancia.ConsultarNotasTransferencia(
                    fechaInicio, fechaFin, estadoRecep);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                int totalSacos = lista.Sum(x => x.CantidadTotalSacos);
                lblResumen.Text = string.Format("Notas de transferencia encontradas: {0}  |  Total Sacos: {1}", lista.Count, totalSacos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de notas de transferencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdNotaTransferencia"] != null) dgvResultados.Columns["IdNotaTransferencia"].Visible = false;

            if (dgvResultados.Columns["NumeroNota"] != null) dgvResultados.Columns["NumeroNota"].HeaderText = "N° Nota";
            if (dgvResultados.Columns["FechaEmision"] != null)
            {
                dgvResultados.Columns["FechaEmision"].HeaderText = "Emisión";
                dgvResultados.Columns["FechaEmision"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvResultados.Columns["LotesIncluidos"] != null) dgvResultados.Columns["LotesIncluidos"].HeaderText = "Lotes Incluidos";
            if (dgvResultados.Columns["CantidadTotalSacos"] != null) dgvResultados.Columns["CantidadTotalSacos"].HeaderText = "Total Sacos";
            if (dgvResultados.Columns["EstadoRecepcionAlmacen"] != null) dgvResultados.Columns["EstadoRecepcionAlmacen"].HeaderText = "Recepción Almacén";
            if (dgvResultados.Columns["ObservacionAlmacen"] != null) dgvResultados.Columns["ObservacionAlmacen"].HeaderText = "Obs. Almacén";
            if (dgvResultados.Columns["FechaRecepcionAlmacen"] != null)
            {
                dgvResultados.Columns["FechaRecepcionAlmacen"].HeaderText = "Fecha Recepción";
                dgvResultados.Columns["FechaRecepcionAlmacen"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvResultados.Columns["Estado"] != null) dgvResultados.Columns["Estado"].HeaderText = "Estado";
            if (dgvResultados.Columns["NumeroConstanciaInternamiento"] != null) dgvResultados.Columns["NumeroConstanciaInternamiento"].HeaderText = "Constancia Int.";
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
