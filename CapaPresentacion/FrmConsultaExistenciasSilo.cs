using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaExistenciasSilo : Form
    {
        public FrmConsultaExistenciasSilo()
        {
            InitializeComponent();
        }

        private void FrmConsultaExistenciasSilo_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            LimpiarFiltros();
            Consultar();
        }

        private void CargarFiltros()
        {
            try
            {
                List<entMateriaPrima> materias = logMateriaPrima.Instancia.Listar(true);
                materias.Insert(0, new entMateriaPrima { IdMateriaPrima = 0, Nombre = "Todos" });
                cboMateriaPrima.DataSource = null;
                cboMateriaPrima.DisplayMember = "Nombre";
                cboMateriaPrima.ValueMember = "IdMateriaPrima";
                cboMateriaPrima.DataSource = materias;

                List<entSilo> silos = logSilo.Instancia.Listar(true);
                silos.Insert(0, new entSilo { IdSilo = 0, Nombre = "Todos" });
                cboSilo.DataSource = null;
                cboSilo.DisplayMember = "Nombre";
                cboSilo.ValueMember = "IdSilo";
                cboSilo.DataSource = silos;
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
            if (cboMateriaPrima.Items.Count > 0) cboMateriaPrima.SelectedIndex = 0;
            if (cboSilo.Items.Count > 0) cboSilo.SelectedIndex = 0;
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                int? idMateriaPrima = cboMateriaPrima.SelectedValue != null ? Convert.ToInt32(cboMateriaPrima.SelectedValue) : 0;
                int? idSilo = cboSilo.SelectedValue != null ? Convert.ToInt32(cboSilo.SelectedValue) : 0;

                List<entConsultaExistenciaSilo> lista = logConsultas.Instancia.ConsultarExistenciasSilo(
                    fechaInicio, fechaFin, idMateriaPrima, idSilo);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                decimal totalSaldo = lista.Sum(x => x.SaldoDisponibleToneladas);
                lblResumen.Text = string.Format("Lotes activos (orden FIFO desde el más antiguo): {0}  |  Saldo Disponible Total: {1:N2} TM", lista.Count, totalSaldo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de existencias por silo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdLoteMP"] != null) dgvResultados.Columns["IdLoteMP"].Visible = false;
            if (dgvResultados.Columns["IdSilo"] != null) dgvResultados.Columns["IdSilo"].Visible = false;
            if (dgvResultados.Columns["IdMateriaPrima"] != null) dgvResultados.Columns["IdMateriaPrima"].Visible = false;
            if (dgvResultados.Columns["CodigoSilo"] != null) dgvResultados.Columns["CodigoSilo"].Visible = false;
            if (dgvResultados.Columns["CodigoMateriaPrima"] != null) dgvResultados.Columns["CodigoMateriaPrima"].Visible = false;
            if (dgvResultados.Columns["CapacidadSiloToneladas"] != null) dgvResultados.Columns["CapacidadSiloToneladas"].Visible = false;
            if (dgvResultados.Columns["StockTotalSiloToneladas"] != null) dgvResultados.Columns["StockTotalSiloToneladas"].Visible = false;
            if (dgvResultados.Columns["GuiaProveedor"] != null) dgvResultados.Columns["GuiaProveedor"].Visible = false;

            if (dgvResultados.Columns["CodigoLoteMP"] != null) dgvResultados.Columns["CodigoLoteMP"].HeaderText = "Cód. Lote";
            if (dgvResultados.Columns["FechaIngreso"] != null)
            {
                dgvResultados.Columns["FechaIngreso"].HeaderText = "Fecha Ingreso";
                dgvResultados.Columns["FechaIngreso"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvResultados.Columns["DiasAntiguedad"] != null) dgvResultados.Columns["DiasAntiguedad"].HeaderText = "Días Antig.";
            if (dgvResultados.Columns["NombreSilo"] != null) dgvResultados.Columns["NombreSilo"].HeaderText = "Silo";
            if (dgvResultados.Columns["EstadoOperativo"] != null) dgvResultados.Columns["EstadoOperativo"].HeaderText = "Est. Silo";
            if (dgvResultados.Columns["NombreMateriaPrima"] != null) dgvResultados.Columns["NombreMateriaPrima"].HeaderText = "Materia Prima";
            if (dgvResultados.Columns["PorcentajeHumedad"] != null)
            {
                dgvResultados.Columns["PorcentajeHumedad"].HeaderText = "Hum. (%)";
                dgvResultados.Columns["PorcentajeHumedad"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["CantidadInicialToneladas"] != null)
            {
                dgvResultados.Columns["CantidadInicialToneladas"].HeaderText = "Inicial (TM)";
                dgvResultados.Columns["CantidadInicialToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["SaldoDisponibleToneladas"] != null)
            {
                dgvResultados.Columns["SaldoDisponibleToneladas"].HeaderText = "Saldo Disp. (TM)";
                dgvResultados.Columns["SaldoDisponibleToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["NumeroNotaIngreso"] != null) dgvResultados.Columns["NumeroNotaIngreso"].HeaderText = "Nota Ingreso";
            if (dgvResultados.Columns["Estado"] != null) dgvResultados.Columns["Estado"].HeaderText = "Estado Lote";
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
