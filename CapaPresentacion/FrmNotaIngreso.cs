using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmNotaIngreso : Form
    {
        private List<entOrdenCompra> _ordenesPendientes = new List<entOrdenCompra>();
        private List<entDetalleOrdenCompra> _detallesOrdenActual = new List<entDetalleOrdenCompra>();
        private List<entSilo> _silosOperativos = new List<entSilo>();
        private List<entLoteMateriaPrima> _lotesDetalle = new List<entLoteMateriaPrima>();
        private entNotaIngreso _notaSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmNotaIngreso()
        {
            InitializeComponent();
        }

        private void FrmNotaIngreso_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            ConfigurarEstadoInicial();
            ListarNotasIngreso();
        }

        private void CargarCatalogos()
        {
            try
            {
                _ordenesPendientes = logNotaIngreso.Instancia.ListarOrdenesCompraPendientes();
                cboOrdenCompra.DataSource = null;
                cboOrdenCompra.DisplayMember = "DescripcionSelector";
                cboOrdenCompra.ValueMember = "IdOrdenCompra";
                cboOrdenCompra.DataSource = _ordenesPendientes;

                _silosOperativos = logSilo.Instancia.Buscar(string.Empty, "OPERATIVO", false);
                cboSilo.DataSource = null;
                cboSilo.DisplayMember = "DescripcionSelector";
                cboSilo.ValueMember = "IdSilo";
                cboSilo.DataSource = _silosOperativos;

                CargarInsumosDeOrdenSeleccionada();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarInsumosDeOrdenSeleccionada()
        {
            if (cboOrdenCompra.SelectedItem is entOrdenCompra oc)
            {
                _detallesOrdenActual = logNotaIngreso.Instancia.ListarDetalleOrdenCompra(oc.IdOrdenCompra);
                List<entDetalleOrdenCompra> disponibles = _detallesOrdenActual
                    .Where(d => d.SaldoPendienteToneladas > 0)
                    .ToList();

                if (disponibles.Count == 0)
                    disponibles = _detallesOrdenActual;

                cboMateriaPrima.DataSource = null;
                cboMateriaPrima.DisplayMember = "NombreMateriaPrima";
                cboMateriaPrima.ValueMember = "IdMateriaPrima";
                cboMateriaPrima.DataSource = disponibles;

                SugerirCantidadDeInsumo();
            }
            else
            {
                _detallesOrdenActual = new List<entDetalleOrdenCompra>();
                cboMateriaPrima.DataSource = null;
                txtCantidadToneladas.Clear();
            }
        }

        private void SugerirCantidadDeInsumo()
        {
            if (_modoNuevo && cboMateriaPrima.SelectedItem is entDetalleOrdenCompra det)
            {
                decimal yaEnGrilla = _lotesDetalle
                    .Where(x => x.IdMateriaPrima == det.IdMateriaPrima)
                    .Sum(x => x.CantidadToneladas);
                decimal restante = det.SaldoPendienteToneladas - yaEnGrilla;
                decimal sugerido = restante > 0m
                    ? restante
                    : (det.SaldoPendienteToneladas > 0m ? det.SaldoPendienteToneladas : det.CantidadToneladas);
                txtCantidadToneladas.Text = sugerido.ToString("0.##");
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _notaSeleccionada = null;
            grpCabecera.Enabled = false;
            grpDetalleIngreso.Enabled = false;
            btnAgregarLote.Enabled = false;
            btnQuitarLote.Enabled = false;
            btnRegistrar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _notaSeleccionada = null;
            txtIdNotaIngreso.Clear();
            txtNumeroNotaIngreso.Clear();
            txtEstado.Clear();
            txtGuiaProveedor.Clear();
            dtpFechaIngreso.Value = DateTime.Now;
            chkDiscrepanciaGuia.Checked = false;
            txtObservacionRechazo.Clear();
            txtCantidadToneladas.Clear();
            txtPorcentajeHumedad.Clear();
            _lotesDetalle = new List<entLoteMateriaPrima>();
            RefrescarDetalle();
        }

        private void ListarNotasIngreso()
        {
            try
            {
                List<entNotaIngreso> lista = logNotaIngreso.Instancia.Listar();
                dgvNotasIngreso.DataSource = null;
                dgvNotasIngreso.DataSource = lista;

                if (dgvNotasIngreso.Columns["IdNotaIngreso"] != null) dgvNotasIngreso.Columns["IdNotaIngreso"].Visible = false;
                if (dgvNotasIngreso.Columns["IdOrdenCompra"] != null) dgvNotasIngreso.Columns["IdOrdenCompra"].Visible = false;

                if (dgvNotasIngreso.Columns["NumeroNotaIngreso"] != null) dgvNotasIngreso.Columns["NumeroNotaIngreso"].HeaderText = "N° Nota";
                if (dgvNotasIngreso.Columns["NumeroOrden"] != null) dgvNotasIngreso.Columns["NumeroOrden"].HeaderText = "N° Orden Compra";
                if (dgvNotasIngreso.Columns["RazonSocialProveedor"] != null) dgvNotasIngreso.Columns["RazonSocialProveedor"].HeaderText = "Proveedor";
                if (dgvNotasIngreso.Columns["GuiaProveedor"] != null) dgvNotasIngreso.Columns["GuiaProveedor"].HeaderText = "Guía Proveedor";
                if (dgvNotasIngreso.Columns["PorcentajeHumedad"] != null)
                {
                    dgvNotasIngreso.Columns["PorcentajeHumedad"].HeaderText = "Humedad (%)";
                    dgvNotasIngreso.Columns["PorcentajeHumedad"].DefaultCellStyle.Format = "N2";
                }
                if (dgvNotasIngreso.Columns["FechaIngreso"] != null)
                {
                    dgvNotasIngreso.Columns["FechaIngreso"].HeaderText = "Fecha Ingreso";
                    dgvNotasIngreso.Columns["FechaIngreso"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvNotasIngreso.Columns["ObservacionRechazo"] != null) dgvNotasIngreso.Columns["ObservacionRechazo"].HeaderText = "Obs. Rechazo";
                if (dgvNotasIngreso.Columns["Estado"] != null) dgvNotasIngreso.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar notas de ingreso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDetalle()
        {
            dgvDetalleLotes.DataSource = null;
            dgvDetalleLotes.DataSource = new List<entLoteMateriaPrima>(_lotesDetalle);

            if (dgvDetalleLotes.Columns["IdLoteMP"] != null) dgvDetalleLotes.Columns["IdLoteMP"].Visible = false;
            if (dgvDetalleLotes.Columns["IdNotaIngreso"] != null) dgvDetalleLotes.Columns["IdNotaIngreso"].Visible = false;
            if (dgvDetalleLotes.Columns["IdMateriaPrima"] != null) dgvDetalleLotes.Columns["IdMateriaPrima"].Visible = false;
            if (dgvDetalleLotes.Columns["IdSilo"] != null) dgvDetalleLotes.Columns["IdSilo"].Visible = false;
            if (dgvDetalleLotes.Columns["GuiaProveedor"] != null) dgvDetalleLotes.Columns["GuiaProveedor"].Visible = false;

            if (dgvDetalleLotes.Columns["CodigoLoteMP"] != null)
            {
                dgvDetalleLotes.Columns["CodigoLoteMP"].HeaderText = "Cód. Lote";
                dgvDetalleLotes.Columns["CodigoLoteMP"].Visible = !_modoNuevo;
            }
            if (dgvDetalleLotes.Columns["CodigoMateriaPrima"] != null) dgvDetalleLotes.Columns["CodigoMateriaPrima"].HeaderText = "Cód. MP";
            if (dgvDetalleLotes.Columns["NombreMateriaPrima"] != null) dgvDetalleLotes.Columns["NombreMateriaPrima"].HeaderText = "Materia Prima";
            if (dgvDetalleLotes.Columns["CodigoSilo"] != null) dgvDetalleLotes.Columns["CodigoSilo"].HeaderText = "Cód. Silo";
            if (dgvDetalleLotes.Columns["NombreSilo"] != null) dgvDetalleLotes.Columns["NombreSilo"].HeaderText = "Silo Destino";
            if (dgvDetalleLotes.Columns["PorcentajeHumedad"] != null)
            {
                dgvDetalleLotes.Columns["PorcentajeHumedad"].HeaderText = "Humedad (%)";
                dgvDetalleLotes.Columns["PorcentajeHumedad"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalleLotes.Columns["CantidadToneladas"] != null)
            {
                dgvDetalleLotes.Columns["CantidadToneladas"].HeaderText = "Cant. (TM)";
                dgvDetalleLotes.Columns["CantidadToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalleLotes.Columns["SaldoDisponibleToneladas"] != null)
            {
                dgvDetalleLotes.Columns["SaldoDisponibleToneladas"].HeaderText = "Saldo Disp. (TM)";
                dgvDetalleLotes.Columns["SaldoDisponibleToneladas"].DefaultCellStyle.Format = "N2";
                dgvDetalleLotes.Columns["SaldoDisponibleToneladas"].Visible = !_modoNuevo;
            }
            if (dgvDetalleLotes.Columns["FechaIngreso"] != null)
            {
                dgvDetalleLotes.Columns["FechaIngreso"].HeaderText = "Fecha";
                dgvDetalleLotes.Columns["FechaIngreso"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvDetalleLotes.Columns["FechaIngreso"].Visible = !_modoNuevo;
            }
            if (dgvDetalleLotes.Columns["Estado"] != null)
            {
                dgvDetalleLotes.Columns["Estado"].HeaderText = "Estado Lote";
                dgvDetalleLotes.Columns["Estado"].Visible = !_modoNuevo;
            }
        }

        private void cboOrdenCompra_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            CargarInsumosDeOrdenSeleccionada();
            _lotesDetalle = new List<entLoteMateriaPrima>();
            RefrescarDetalle();
        }

        private void cboMateriaPrima_SelectedIndexChanged(object sender, EventArgs e)
        {
            SugerirCantidadDeInsumo();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarCatalogos();
            _modoNuevo = true;
            grpCabecera.Enabled = true;
            grpDetalleIngreso.Enabled = true;
            btnAgregarLote.Enabled = true;
            btnQuitarLote.Enabled = true;
            btnRegistrar.Enabled = true;
            btnAnular.Enabled = false;
            txtEstado.Text = "NUEVO INGRESO";
            SugerirCantidadDeInsumo();
            txtGuiaProveedor.Focus();
        }

        private void btnAgregarLote_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;

            if (!(cboMateriaPrima.SelectedItem is entDetalleOrdenCompra detOc))
            {
                MessageBox.Show("Seleccione la materia prima de la orden de compra.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!(cboSilo.SelectedItem is entSilo silo))
            {
                MessageBox.Show("Seleccione un silo operativo destino.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal cantidad;
            if (!UtilidadesUI.IntentarDecimal(txtCantidadToneladas.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad en toneladas mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidadToneladas.Focus();
                return;
            }

            decimal humedad;
            if (!UtilidadesUI.IntentarDecimal(txtPorcentajeHumedad.Text, out humedad) || humedad < 0 || humedad > 100)
            {
                MessageBox.Show("Ingrese un porcentaje de humedad válido (0.00 % a 100.00 %).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPorcentajeHumedad.Focus();
                return;
            }

            decimal yaAsignadoSilo = _lotesDetalle
                .Where(x => x.IdSilo == silo.IdSilo && x.PorcentajeHumedad <= logNotaIngreso.HumedadMaximaPermitida)
                .Sum(x => x.CantidadToneladas);

            if (humedad <= logNotaIngreso.HumedadMaximaPermitida && (yaAsignadoSilo + cantidad) > silo.CapacidadDisponibleToneladas)
            {
                MessageBox.Show(
                    string.Format("El volumen acumulado a descargar en {0} ({1:N2} TM) supera su capacidad disponible ({2:N2} TM).", silo.Nombre, yaAsignadoSilo + cantidad, silo.CapacidadDisponibleToneladas),
                    "Capacidad de Silo Insuficiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (humedad > logNotaIngreso.HumedadMaximaPermitida)
            {
                MessageBox.Show(
                    string.Format("Advertencia de Control de Calidad: la humedad ingresada ({0:N2} %) supera el límite permitido de {1:N2} %. Al registrar la nota se grabará como RECHAZADO sin sumar stock.", humedad, logNotaIngreso.HumedadMaximaPermitida),
                    "Exceso de Humedad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            _lotesDetalle.Add(new entLoteMateriaPrima
            {
                IdMateriaPrima = detOc.IdMateriaPrima,
                CodigoMateriaPrima = detOc.CodigoMateriaPrima,
                NombreMateriaPrima = detOc.NombreMateriaPrima,
                IdSilo = silo.IdSilo,
                CodigoSilo = silo.Codigo,
                NombreSilo = silo.Nombre,
                CantidadToneladas = Math.Round(cantidad, 2),
                PorcentajeHumedad = Math.Round(humedad, 2)
            });

            txtPorcentajeHumedad.Clear();
            RefrescarDetalle();
            SugerirCantidadDeInsumo();
        }

        private void btnQuitarLote_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            if (dgvDetalleLotes.CurrentRow == null || !(dgvDetalleLotes.CurrentRow.DataBoundItem is entLoteMateriaPrima item))
            {
                MessageBox.Show("Seleccione un ítem del detalle para quitar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _lotesDetalle.Remove(item);
            RefrescarDetalle();
            SugerirCantidadDeInsumo();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboOrdenCompra.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar una orden de compra pendiente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entNotaIngreso ent = new entNotaIngreso
                {
                    IdOrdenCompra = Convert.ToInt32(cboOrdenCompra.SelectedValue),
                    NumeroNotaIngreso = txtNumeroNotaIngreso.Text.Trim(),
                    GuiaProveedor = txtGuiaProveedor.Text.Trim(),
                    FechaIngreso = dtpFechaIngreso.Value,
                    DiscrepanciaGuia = chkDiscrepanciaGuia.Checked,
                    ObservacionRechazo = txtObservacionRechazo.Text.Trim(),
                    Detalles = new List<entLoteMateriaPrima>(_lotesDetalle)
                };

                string motivosRechazo = logNotaIngreso.Instancia.EvaluarMotivosRechazo(ent);
                if (!string.IsNullOrEmpty(motivosRechazo))
                {
                    DialogResult respuesta = MessageBox.Show(
                        motivosRechazo + Environment.NewLine + Environment.NewLine +
                        "La Nota de Ingreso será registrada en estado RECHAZADO y NO incrementará el stock ni ocupará el silo." + Environment.NewLine +
                        "¿Desea continuar con el registro del rechazo?",
                        "Advertencia de Calidad / Discrepancia",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (respuesta != DialogResult.Yes)
                        return;

                    if (string.IsNullOrWhiteSpace(ent.ObservacionRechazo))
                    {
                        ent.ObservacionRechazo = motivosRechazo;
                        txtObservacionRechazo.Text = motivosRechazo;
                    }
                }

                logNotaIngreso.Instancia.Registrar(ent);

                string mensaje = ent.Estado == "RECHAZADO"
                    ? "Nota de Ingreso registrada como RECHAZADO (ID: " + ent.IdNotaIngreso + "). No se modificó el stock."
                    : "Nota de Ingreso CONFIRMADA correctamente (ID: " + ent.IdNotaIngreso + "). Stock y silos actualizados.";

                MessageBox.Show(mensaje, "Nota de Ingreso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarCatalogos();
                ListarNotasIngreso();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar nota de ingreso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_notaSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la nota de ingreso '" + _notaSeleccionada.NumeroNotaIngreso + "'?\nSolo se permite anular si ninguno de sus lotes registra consumos.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logNotaIngreso.Instancia.Anular(_notaSeleccionada.IdNotaIngreso);
                    MessageBox.Show("Nota de ingreso anulada correctamente.", "Nota de Ingreso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarCatalogos();
                    ListarNotasIngreso();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la nota de ingreso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            LimpiarFormulario();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarCatalogos();
            ListarNotasIngreso();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvNotasIngreso_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvNotasIngreso.Rows.Count) return;
            if (!(dgvNotasIngreso.Rows[e.RowIndex].DataBoundItem is entNotaIngreso item)) return;

            _modoNuevo = false;
            _notaSeleccionada = item;
            grpCabecera.Enabled = false;
            grpDetalleIngreso.Enabled = false;
            btnAgregarLote.Enabled = false;
            btnQuitarLote.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdNotaIngreso.Text = item.IdNotaIngreso.ToString();
            txtNumeroNotaIngreso.Text = item.NumeroNotaIngreso;
            txtEstado.Text = item.Estado;
            txtGuiaProveedor.Text = item.GuiaProveedor;
            dtpFechaIngreso.Value = item.FechaIngreso;
            txtObservacionRechazo.Text = item.ObservacionRechazo;
            chkDiscrepanciaGuia.Checked = item.Estado == "RECHAZADO" && !string.IsNullOrEmpty(item.ObservacionRechazo);

            try
            {
                _lotesDetalle = logNotaIngreso.Instancia.ListarDetalle(item.IdNotaIngreso);
                RefrescarDetalle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar detalle de lotes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnAnular.Enabled = item.Estado != "ANULADO";
        }
    }
}
