using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmNotaTransferencia : Form
    {
        private List<entLoteProducto> _lotesDisponibles = new List<entLoteProducto>();
        private List<entLoteProducto> _lotesAgrupados = new List<entLoteProducto>();
        private entNotaTransferencia _notaSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmNotaTransferencia()
        {
            InitializeComponent();
        }

        private void FrmNotaTransferencia_Load(object sender, EventArgs e)
        {
            CargarLotesDisponibles();
            ConfigurarEstadoInicial();
            ListarNotasTransferencia();
        }

        private void CargarLotesDisponibles()
        {
            try
            {
                _lotesDisponibles = logNotaTransferencia.Instancia.ListarLotesDisponibles();
                cboLoteDisponible.DataSource = null;
                cboLoteDisponible.DisplayMember = "DescripcionSelector";
                cboLoteDisponible.ValueMember = "IdLoteProducto";
                cboLoteDisponible.DataSource = _lotesDisponibles;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar lotes disponibles", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _notaSeleccionada = null;
            grpEmision.Enabled = false;
            btnAgregarLote.Enabled = false;
            btnQuitarLote.Enabled = false;
            grpRecepcionAlmacen.Enabled = false;
            btnConformidad.Enabled = false;
            btnDisconformidad.Enabled = false;
            btnRegistrar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _notaSeleccionada = null;
            txtIdNota.Clear();
            txtNumeroNota.Clear();
            txtEstado.Clear();
            txtEstadoRecepcion.Clear();
            txtObservacionAlmacen.Clear();
            _lotesAgrupados = new List<entLoteProducto>();
            RefrescarDetalleEmision();
        }

        private void ListarNotasTransferencia()
        {
            try
            {
                List<entNotaTransferencia> lista = logNotaTransferencia.Instancia.Listar();
                dgvNotas.DataSource = null;
                dgvNotas.DataSource = lista;

                if (dgvNotas.Columns["IdNotaTransferencia"] != null) dgvNotas.Columns["IdNotaTransferencia"].Visible = false;

                if (dgvNotas.Columns["NumeroNota"] != null) dgvNotas.Columns["NumeroNota"].HeaderText = "N° Nota Transf.";
                if (dgvNotas.Columns["FechaEmision"] != null)
                {
                    dgvNotas.Columns["FechaEmision"].HeaderText = "Emisión";
                    dgvNotas.Columns["FechaEmision"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvNotas.Columns["CantidadTotalSacos"] != null) dgvNotas.Columns["CantidadTotalSacos"].HeaderText = "Total Sacos";
                if (dgvNotas.Columns["EstadoRecepcionAlmacen"] != null) dgvNotas.Columns["EstadoRecepcionAlmacen"].HeaderText = "Recepción Almacén";
                if (dgvNotas.Columns["ObservacionAlmacen"] != null) dgvNotas.Columns["ObservacionAlmacen"].HeaderText = "Obs. Almacén";
                if (dgvNotas.Columns["FechaRecepcionAlmacen"] != null)
                {
                    dgvNotas.Columns["FechaRecepcionAlmacen"].HeaderText = "Fecha Recepción";
                    dgvNotas.Columns["FechaRecepcionAlmacen"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvNotas.Columns["Estado"] != null) dgvNotas.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar notas de transferencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDetalleEmision()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = new List<entLoteProducto>(_lotesAgrupados);

            if (dgvDetalle.Columns["IdLoteProducto"] != null) dgvDetalle.Columns["IdLoteProducto"].Visible = false;
            if (dgvDetalle.Columns["IdOrdenFabricacion"] != null) dgvDetalle.Columns["IdOrdenFabricacion"].Visible = false;
            if (dgvDetalle.Columns["IdSalida"] != null) dgvDetalle.Columns["IdSalida"].Visible = false;
            if (dgvDetalle.Columns["NumeroSalida"] != null) dgvDetalle.Columns["NumeroSalida"].Visible = false;
            if (dgvDetalle.Columns["IdProducto"] != null) dgvDetalle.Columns["IdProducto"].Visible = false;
            if (dgvDetalle.Columns["IdOperario"] != null) dgvDetalle.Columns["IdOperario"].Visible = false;
            if (dgvDetalle.Columns["OperarioResponsable"] != null) dgvDetalle.Columns["OperarioResponsable"].Visible = false;
            if (dgvDetalle.Columns["InsumosCompletos"] != null) dgvDetalle.Columns["InsumosCompletos"].Visible = false;
            if (dgvDetalle.Columns["FechaElaboracion"] != null) dgvDetalle.Columns["FechaElaboracion"].Visible = false;
            if (dgvDetalle.Columns["Estado"] != null) dgvDetalle.Columns["Estado"].Visible = false;

            if (dgvDetalle.Columns["CodigoLote"] != null) dgvDetalle.Columns["CodigoLote"].HeaderText = "Cód. Lote";
            if (dgvDetalle.Columns["NumeroOrdenFab"] != null) dgvDetalle.Columns["NumeroOrdenFab"].HeaderText = "Orden Fab.";
            if (dgvDetalle.Columns["CodigoProducto"] != null) dgvDetalle.Columns["CodigoProducto"].HeaderText = "Cód. Prod.";
            if (dgvDetalle.Columns["NombreProducto"] != null) dgvDetalle.Columns["NombreProducto"].HeaderText = "Producto Balanceado";
            if (dgvDetalle.Columns["CantidadSacos"] != null) dgvDetalle.Columns["CantidadSacos"].HeaderText = "Sacos";
            if (dgvDetalle.Columns["PesoTotalToneladas"] != null)
            {
                dgvDetalle.Columns["PesoTotalToneladas"].HeaderText = "Peso (TM)";
                dgvDetalle.Columns["PesoTotalToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["TemperaturaPeletizado"] != null)
            {
                dgvDetalle.Columns["TemperaturaPeletizado"].HeaderText = "Temp. (°C)";
                dgvDetalle.Columns["TemperaturaPeletizado"].DefaultCellStyle.Format = "N2";
            }

            lblTotalSacos.Text = "Total Sacos Agrupados: " + _lotesAgrupados.Sum(l => l.CantidadSacos);
        }

        private void CargarDetalleNotaPersistida(int idNotaTransferencia)
        {
            List<entDetalleNotaTransferencia> detalle = logNotaTransferencia.Instancia.ListarDetalle(idNotaTransferencia);
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = detalle;

            if (dgvDetalle.Columns["IdDetalleNT"] != null) dgvDetalle.Columns["IdDetalleNT"].Visible = false;
            if (dgvDetalle.Columns["IdNotaTransferencia"] != null) dgvDetalle.Columns["IdNotaTransferencia"].Visible = false;
            if (dgvDetalle.Columns["IdLoteProducto"] != null) dgvDetalle.Columns["IdLoteProducto"].Visible = false;

            if (dgvDetalle.Columns["CodigoLote"] != null) dgvDetalle.Columns["CodigoLote"].HeaderText = "Cód. Lote";
            if (dgvDetalle.Columns["CodigoProducto"] != null) dgvDetalle.Columns["CodigoProducto"].HeaderText = "Cód. Prod.";
            if (dgvDetalle.Columns["NombreProducto"] != null) dgvDetalle.Columns["NombreProducto"].HeaderText = "Producto Balanceado";
            if (dgvDetalle.Columns["CantidadSacos"] != null) dgvDetalle.Columns["CantidadSacos"].HeaderText = "Sacos";
            if (dgvDetalle.Columns["PesoTotalToneladas"] != null)
            {
                dgvDetalle.Columns["PesoTotalToneladas"].HeaderText = "Peso (TM)";
                dgvDetalle.Columns["PesoTotalToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["TemperaturaPeletizado"] != null)
            {
                dgvDetalle.Columns["TemperaturaPeletizado"].HeaderText = "Temp. (°C)";
                dgvDetalle.Columns["TemperaturaPeletizado"].DefaultCellStyle.Format = "N2";
            }

            lblTotalSacos.Text = "Total Sacos Nota: " + detalle.Sum(d => d.CantidadSacos);
        }

        private void SeleccionarNotaPorId(int idNota)
        {
            foreach (DataGridViewRow row in dgvNotas.Rows)
            {
                if (row.DataBoundItem is entNotaTransferencia item && item.IdNotaTransferencia == idNota)
                {
                    row.Selected = true;
                    dgvNotas.CurrentCell = row.Cells["NumeroNota"];
                    MostrarNotaSeleccionada(item);
                    break;
                }
            }
        }

        private void MostrarNotaSeleccionada(entNotaTransferencia item)
        {
            _modoNuevo = false;
            _notaSeleccionada = item;
            grpEmision.Enabled = false;
            btnAgregarLote.Enabled = false;
            btnQuitarLote.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdNota.Text = item.IdNotaTransferencia.ToString();
            txtNumeroNota.Text = item.NumeroNota;
            txtEstado.Text = item.Estado;
            txtEstadoRecepcion.Text = item.EstadoRecepcionAlmacen;
            txtObservacionAlmacen.Text = item.ObservacionAlmacen;

            try
            {
                CargarDetalleNotaPersistida(item.IdNotaTransferencia);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al consultar lotes de la nota", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            bool editableRecepcion = item.Estado != "ANULADO" && item.Estado != "INTERNADO";
            grpRecepcionAlmacen.Enabled = editableRecepcion;
            btnConformidad.Enabled = editableRecepcion;
            btnDisconformidad.Enabled = editableRecepcion;
            btnAnular.Enabled = editableRecepcion;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            _modoNuevo = true;
            CargarLotesDisponibles();
            grpEmision.Enabled = true;
            grpRecepcionAlmacen.Enabled = false;
            btnAgregarLote.Enabled = _lotesDisponibles.Count > 0;
            btnQuitarLote.Enabled = _lotesDisponibles.Count > 0;
            btnRegistrar.Enabled = _lotesDisponibles.Count > 0;
            btnConformidad.Enabled = false;
            btnDisconformidad.Enabled = false;
            btnAnular.Enabled = false;
            txtEstado.Text = "PENDIENTE (Nueva)";
            txtEstadoRecepcion.Text = "PENDIENTE";
            cboLoteDisponible.Focus();
        }

        private void btnAgregarLote_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;

            if (!(cboLoteDisponible.SelectedItem is entLoteProducto lote))
            {
                MessageBox.Show("Seleccione un lote de producto cerrado disponible.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<entLoteProducto> prueba = new List<entLoteProducto>(_lotesAgrupados) { lote };
            try
            {
                logNotaTransferencia.Instancia.ValidarAgrupacionParcial(prueba);
                _lotesAgrupados = prueba;
                RefrescarDetalleEmision();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación de Agrupación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnQuitarLote_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            if (dgvDetalle.CurrentRow == null || !(dgvDetalle.CurrentRow.DataBoundItem is entLoteProducto item))
            {
                MessageBox.Show("Seleccione un lote del detalle para quitar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _lotesAgrupados.RemoveAll(l => l.IdLoteProducto == item.IdLoteProducto);
            RefrescarDetalleEmision();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                entNotaTransferencia ent = new entNotaTransferencia
                {
                    NumeroNota = txtNumeroNota.Text.Trim()
                };

                logNotaTransferencia.Instancia.Registrar(ent, _lotesAgrupados);
                MessageBox.Show("Nota de Transferencia Interna emitida (ID: " + ent.IdNotaTransferencia + "). Queda pendiente de recepción en Almacén.", "Nota de Transferencia", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idNueva = ent.IdNotaTransferencia;
                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarLotesDisponibles();
                ListarNotasTransferencia();
                SeleccionarNotaPorId(idNueva);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar nota de transferencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConformidad_Click(object sender, EventArgs e)
        {
            if (_notaSeleccionada == null) return;

            try
            {
                logNotaTransferencia.Instancia.ValidarRecepcion(
                    _notaSeleccionada.IdNotaTransferencia,
                    true,
                    txtObservacionAlmacen.Text.Trim());

                MessageBox.Show("Recepción marcada como CONFORME. La Nota de Transferencia ya puede internarse en Almacén.", "Conformidad de Almacén", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idActual = _notaSeleccionada.IdNotaTransferencia;
                ConfigurarEstadoInicial();
                ListarNotasTransferencia();
                SeleccionarNotaPorId(idActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar conformidad", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconformidad_Click(object sender, EventArgs e)
        {
            if (_notaSeleccionada == null) return;

            try
            {
                logNotaTransferencia.Instancia.ValidarRecepcion(
                    _notaSeleccionada.IdNotaTransferencia,
                    false,
                    txtObservacionAlmacen.Text.Trim());

                MessageBox.Show("Recepción marcada como DISCONFORME con observación de Almacén.", "Disconformidad de Almacén", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                int idActual = _notaSeleccionada.IdNotaTransferencia;
                ConfigurarEstadoInicial();
                ListarNotasTransferencia();
                SeleccionarNotaPorId(idActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación de Disconformidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_notaSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la nota de transferencia '" + _notaSeleccionada.NumeroNota + "'?\nSolo se permite anular antes de emitirse la Constancia de Internamiento.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logNotaTransferencia.Instancia.Anular(_notaSeleccionada.IdNotaTransferencia);
                    MessageBox.Show("Nota de transferencia anulada correctamente.", "Nota de Transferencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarLotesDisponibles();
                    ListarNotasTransferencia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la nota", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            LimpiarFormulario();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarLotesDisponibles();
            ListarNotasTransferencia();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvNotas.Rows.Count) return;
            if (!(dgvNotas.Rows[e.RowIndex].DataBoundItem is entNotaTransferencia item)) return;

            MostrarNotaSeleccionada(item);
        }
    }
}
