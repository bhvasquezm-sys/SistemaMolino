using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaLotesProducto : Form
    {
        public FrmConsultaLotesProducto()
        {
            InitializeComponent();
        }

        private void FrmConsultaLotesProducto_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            LimpiarFiltros();
            Consultar();
        }

        private void CargarFiltros()
        {
            try
            {
                List<entProductoBalanceado> productos = logProductoBalanceado.Instancia.Listar(true);
                productos.Insert(0, new entProductoBalanceado { IdProducto = 0, Nombre = "Todos" });
                cboProducto.DataSource = null;
                cboProducto.DisplayMember = "Nombre";
                cboProducto.ValueMember = "IdProducto";
                cboProducto.DataSource = productos;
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
            if (cboProducto.Items.Count > 0) cboProducto.SelectedIndex = 0;
            txtTrazabilidadDetalle.Clear();
        }

        private void Consultar()
        {
            try
            {
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date : (DateTime?)null;
                int? idProducto = cboProducto.SelectedValue != null ? Convert.ToInt32(cboProducto.SelectedValue) : 0;

                List<entConsultaLoteProducto> lista = logConsultas.Instancia.ConsultarLotesProducto(
                    fechaInicio, fechaFin, idProducto);

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = lista;
                ConfigurarColumnas();

                txtTrazabilidadDetalle.Clear();
                if (lista.Count > 0)
                {
                    MostrarTrazabilidad(lista[0]);
                }

                int totalSacos = lista.Sum(x => x.CantidadSacos);
                decimal totalPeso = lista.Sum(x => x.PesoTotalToneladas);
                lblResumen.Text = string.Format("Lotes encontrados: {0}  |  Total Sacos: {1}  |  Peso Total: {2:N2} TM", lista.Count, totalSacos, totalPeso);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en consulta de lotes de producto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvResultados.Columns["IdLoteProducto"] != null) dgvResultados.Columns["IdLoteProducto"].Visible = false;
            if (dgvResultados.Columns["IdProducto"] != null) dgvResultados.Columns["IdProducto"].Visible = false;
            if (dgvResultados.Columns["CodigoProducto"] != null) dgvResultados.Columns["CodigoProducto"].Visible = false;
            if (dgvResultados.Columns["EtapaNutricional"] != null) dgvResultados.Columns["EtapaNutricional"].Visible = false;

            if (dgvResultados.Columns["CodigoLote"] != null) dgvResultados.Columns["CodigoLote"].HeaderText = "Cód. Lote";
            if (dgvResultados.Columns["FechaElaboracion"] != null)
            {
                dgvResultados.Columns["FechaElaboracion"].HeaderText = "Elaboración";
                dgvResultados.Columns["FechaElaboracion"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvResultados.Columns["NombreProducto"] != null) dgvResultados.Columns["NombreProducto"].HeaderText = "Producto";
            if (dgvResultados.Columns["NumeroOrdenFab"] != null) dgvResultados.Columns["NumeroOrdenFab"].HeaderText = "Orden Fab.";
            if (dgvResultados.Columns["NumeroPedido"] != null) dgvResultados.Columns["NumeroPedido"].HeaderText = "Pedido";
            if (dgvResultados.Columns["OperarioResponsable"] != null) dgvResultados.Columns["OperarioResponsable"].HeaderText = "Operario";
            if (dgvResultados.Columns["InsumosCompletos"] != null) dgvResultados.Columns["InsumosCompletos"].HeaderText = "Insumos 100%";
            if (dgvResultados.Columns["TemperaturaPeletizado"] != null)
            {
                dgvResultados.Columns["TemperaturaPeletizado"].HeaderText = "Temp. (°C)";
                dgvResultados.Columns["TemperaturaPeletizado"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["CantidadSacos"] != null) dgvResultados.Columns["CantidadSacos"].HeaderText = "Sacos";
            if (dgvResultados.Columns["PesoTotalToneladas"] != null)
            {
                dgvResultados.Columns["PesoTotalToneladas"].HeaderText = "Peso (TM)";
                dgvResultados.Columns["PesoTotalToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvResultados.Columns["TrazabilidadLotesInsumos"] != null) dgvResultados.Columns["TrazabilidadLotesInsumos"].HeaderText = "Trazabilidad de Insumos";
            if (dgvResultados.Columns["Estado"] != null) dgvResultados.Columns["Estado"].HeaderText = "Estado";
        }

        private void MostrarTrazabilidad(entConsultaLoteProducto lote)
        {
            if (lote == null)
            {
                txtTrazabilidadDetalle.Clear();
                return;
            }

            txtTrazabilidadDetalle.Text = string.Format(
                "Lote: {0} | Temperatura Peletizado: {1:N2} °C | Insumos: {2}",
                lote.CodigoLote,
                lote.TemperaturaPeletizado,
                lote.TrazabilidadLotesInsumos);
        }

        private void dgvResultados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvResultados.Rows.Count) return;
            if (dgvResultados.Rows[e.RowIndex].DataBoundItem is entConsultaLoteProducto item)
            {
                MostrarTrazabilidad(item);
            }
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
