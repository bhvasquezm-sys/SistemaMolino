using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmLoteProducto : Form
    {
        private List<entOrdenFabricacion> _ordenesHabilitadas = new List<entOrdenFabricacion>();
        private List<entSalidaAbastecimiento> _salidasDisponibles = new List<entSalidaAbastecimiento>();
        private List<entOperarioProduccion> _operariosActivos = new List<entOperarioProduccion>();
        private List<entFormulaDetalle> _insumosFormulaActual = new List<entFormulaDetalle>();
        private int _idFormulaActual = 0;
        private entLoteProducto _loteSeleccionado = null;
        private bool _modoNuevo = false;

        public FrmLoteProducto()
        {
            InitializeComponent();
        }

        private void FrmLoteProducto_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            ConfigurarEstadoInicial();
            ListarLotes();
        }

        private void CargarCatalogos()
        {
            try
            {
                _ordenesHabilitadas = logLoteProducto.Instancia.ListarOrdenesParaElaboracion();
                cboOrdenFabricacion.DataSource = null;
                cboOrdenFabricacion.DisplayMember = "DescripcionSelector";
                cboOrdenFabricacion.ValueMember = "IdOrdenFabricacion";
                cboOrdenFabricacion.DataSource = _ordenesHabilitadas;

                _operariosActivos = logOperarioProduccion.Instancia.Listar(false);
                cboOperario.DataSource = null;
                cboOperario.DisplayMember = "NombreCompleto";
                cboOperario.ValueMember = "IdOperario";
                cboOperario.DataSource = _operariosActivos;

                CargarSalidasDeOrden();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarSalidasDeOrden()
        {
            if (cboOrdenFabricacion.SelectedItem is entOrdenFabricacion orden)
            {
                _salidasDisponibles = logLoteProducto.Instancia.ListarSalidasDisponiblesPorOrden(orden.IdOrdenFabricacion);
                cboSalida.DataSource = null;
                cboSalida.DisplayMember = "DescripcionSelector";
                cboSalida.ValueMember = "IdSalida";
                cboSalida.DataSource = _salidasDisponibles;

                EvaluarCoberturaYSugerir();
            }
            else
            {
                _salidasDisponibles = new List<entSalidaAbastecimiento>();
                cboSalida.DataSource = null;
                _insumosFormulaActual = new List<entFormulaDetalle>();
                cboInsumoFaltante.DataSource = null;
                _idFormulaActual = 0;
                txtCobertura.Clear();
            }
        }

        private void EvaluarCoberturaYSugerir()
        {
            if (!_modoNuevo)
                return;

            if (!(cboOrdenFabricacion.SelectedItem is entOrdenFabricacion orden) ||
                !(cboSalida.SelectedItem is entSalidaAbastecimiento salida))
            {
                txtCobertura.Text = "Sin salida de abastecimiento COMPLETADA disponible.";
                chkInsumosCompletos.Checked = false;
                _insumosFormulaActual = new List<entFormulaDetalle>();
                cboInsumoFaltante.DataSource = null;
                _idFormulaActual = 0;
                grpComplementaria.Enabled = false;
                return;
            }

            int sacosEsperados;
            decimal tonReq;
            decimal tonAbast;
            bool cubre100 = logLoteProducto.Instancia.EvaluarCoberturaInsumos(
                orden.IdOrdenFabricacion,
                salida.IdSalida,
                out _idFormulaActual,
                out sacosEsperados,
                out tonReq,
                out tonAbast,
                out _insumosFormulaActual);

            txtCobertura.Text = string.Format("Abastecido: {0:N2} TM / Requerido: {1:N2} TM ({2})", tonAbast, tonReq, cubre100 ? "100 % Completo" : "Incompleto");
            chkInsumosCompletos.Checked = cubre100;
            if (string.IsNullOrWhiteSpace(txtCantidadSacos.Text) && sacosEsperados > 0)
            {
                txtCantidadSacos.Text = sacosEsperados.ToString();
            }

            cboInsumoFaltante.DataSource = null;
            cboInsumoFaltante.DisplayMember = "NombreMateriaPrima";
            cboInsumoFaltante.ValueMember = "IdMateriaPrima";
            cboInsumoFaltante.DataSource = _insumosFormulaActual;

            ActualizarEstadoComplementaria();
        }

        private void ActualizarEstadoComplementaria()
        {
            if (!_modoNuevo)
            {
                grpComplementaria.Enabled = false;
                return;
            }

            bool falta = !chkInsumosCompletos.Checked && _idFormulaActual > 0 && _insumosFormulaActual.Count > 0;
            grpComplementaria.Enabled = falta;
            btnGenerarComplementaria.Enabled = falta;
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _loteSeleccionado = null;
            grpDatos.Enabled = false;
            grpComplementaria.Enabled = false;
            btnRegistrar.Enabled = false;
            btnGenerarComplementaria.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _loteSeleccionado = null;
            txtIdLote.Clear();
            txtCodigoLote.Clear();
            txtEstado.Clear();
            txtCobertura.Clear();
            chkInsumosCompletos.Checked = false;
            txtTemperatura.Clear();
            txtCantidadSacos.Clear();
            txtToneladasFaltantes.Clear();
            dgvConsumos.DataSource = null;
        }

        private void ListarLotes()
        {
            try
            {
                List<entLoteProducto> lista = logLoteProducto.Instancia.Listar();
                dgvLotes.DataSource = null;
                dgvLotes.DataSource = lista;

                if (dgvLotes.Columns["IdLoteProducto"] != null) dgvLotes.Columns["IdLoteProducto"].Visible = false;
                if (dgvLotes.Columns["IdOrdenFabricacion"] != null) dgvLotes.Columns["IdOrdenFabricacion"].Visible = false;
                if (dgvLotes.Columns["IdSalida"] != null) dgvLotes.Columns["IdSalida"].Visible = false;
                if (dgvLotes.Columns["IdProducto"] != null) dgvLotes.Columns["IdProducto"].Visible = false;
                if (dgvLotes.Columns["IdOperario"] != null) dgvLotes.Columns["IdOperario"].Visible = false;
                if (dgvLotes.Columns["CodigoProducto"] != null) dgvLotes.Columns["CodigoProducto"].Visible = false;

                if (dgvLotes.Columns["CodigoLote"] != null) dgvLotes.Columns["CodigoLote"].HeaderText = "Cód. Lote";
                if (dgvLotes.Columns["NumeroOrdenFab"] != null) dgvLotes.Columns["NumeroOrdenFab"].HeaderText = "Orden Fab.";
                if (dgvLotes.Columns["NumeroSalida"] != null) dgvLotes.Columns["NumeroSalida"].HeaderText = "Salida MP";
                if (dgvLotes.Columns["NombreProducto"] != null) dgvLotes.Columns["NombreProducto"].HeaderText = "Producto Balanceado";
                if (dgvLotes.Columns["OperarioResponsable"] != null) dgvLotes.Columns["OperarioResponsable"].HeaderText = "Operario";
                if (dgvLotes.Columns["InsumosCompletos"] != null) dgvLotes.Columns["InsumosCompletos"].HeaderText = "Insumos 100%";
                if (dgvLotes.Columns["TemperaturaPeletizado"] != null)
                {
                    dgvLotes.Columns["TemperaturaPeletizado"].HeaderText = "Temp. (°C)";
                    dgvLotes.Columns["TemperaturaPeletizado"].DefaultCellStyle.Format = "N2";
                }
                if (dgvLotes.Columns["CantidadSacos"] != null) dgvLotes.Columns["CantidadSacos"].HeaderText = "Sacos";
                if (dgvLotes.Columns["PesoTotalToneladas"] != null)
                {
                    dgvLotes.Columns["PesoTotalToneladas"].HeaderText = "Peso (TM)";
                    dgvLotes.Columns["PesoTotalToneladas"].DefaultCellStyle.Format = "N2";
                }
                if (dgvLotes.Columns["FechaElaboracion"] != null)
                {
                    dgvLotes.Columns["FechaElaboracion"].HeaderText = "Elaboración";
                    dgvLotes.Columns["FechaElaboracion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvLotes.Columns["Estado"] != null) dgvLotes.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar lotes de producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarConsumos(int idLoteProducto)
        {
            List<entConsumoInsumoLote> consumos = logLoteProducto.Instancia.ListarConsumo(idLoteProducto);
            dgvConsumos.DataSource = null;
            dgvConsumos.DataSource = consumos;

            if (dgvConsumos.Columns["IdConsumoLote"] != null) dgvConsumos.Columns["IdConsumoLote"].Visible = false;
            if (dgvConsumos.Columns["IdLoteProducto"] != null) dgvConsumos.Columns["IdLoteProducto"].Visible = false;
            if (dgvConsumos.Columns["IdDetalleSalida"] != null) dgvConsumos.Columns["IdDetalleSalida"].Visible = false;
            if (dgvConsumos.Columns["IdLoteMP"] != null) dgvConsumos.Columns["IdLoteMP"].Visible = false;
            if (dgvConsumos.Columns["IdMateriaPrima"] != null) dgvConsumos.Columns["IdMateriaPrima"].Visible = false;

            if (dgvConsumos.Columns["CodigoLoteMP"] != null) dgvConsumos.Columns["CodigoLoteMP"].HeaderText = "Lote Grano";
            if (dgvConsumos.Columns["GuiaProveedor"] != null) dgvConsumos.Columns["GuiaProveedor"].HeaderText = "Guía Proveedor";
            if (dgvConsumos.Columns["FechaIngresoGrano"] != null)
            {
                dgvConsumos.Columns["FechaIngresoGrano"].HeaderText = "Ingreso Grano";
                dgvConsumos.Columns["FechaIngresoGrano"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvConsumos.Columns["NombreMateriaPrima"] != null) dgvConsumos.Columns["NombreMateriaPrima"].HeaderText = "Materia Prima";
            if (dgvConsumos.Columns["CantidadConsumidaToneladas"] != null)
            {
                dgvConsumos.Columns["CantidadConsumidaToneladas"].HeaderText = "Consumido (TM)";
                dgvConsumos.Columns["CantidadConsumidaToneladas"].DefaultCellStyle.Format = "N2";
            }
        }

        private void SeleccionarLotePorId(int idLote)
        {
            foreach (DataGridViewRow row in dgvLotes.Rows)
            {
                if (row.DataBoundItem is entLoteProducto item && item.IdLoteProducto == idLote)
                {
                    row.Selected = true;
                    dgvLotes.CurrentCell = row.Cells["CodigoLote"];
                    MostrarLoteSeleccionado(item);
                    break;
                }
            }
        }

        private void MostrarLoteSeleccionado(entLoteProducto item)
        {
            _modoNuevo = false;
            _loteSeleccionado = item;
            grpDatos.Enabled = false;
            grpComplementaria.Enabled = false;
            btnRegistrar.Enabled = false;
            btnGenerarComplementaria.Enabled = false;

            txtIdLote.Text = item.IdLoteProducto.ToString();
            txtCodigoLote.Text = item.CodigoLote;
            txtEstado.Text = item.Estado;
            txtCobertura.Text = item.NumeroOrdenFab + " | Salida: " + item.NumeroSalida + " | " + item.NombreProducto;
            chkInsumosCompletos.Checked = item.InsumosCompletos;
            txtTemperatura.Text = item.TemperaturaPeletizado.ToString("N2");
            txtCantidadSacos.Text = item.CantidadSacos.ToString();

            try
            {
                CargarConsumos(item.IdLoteProducto);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar trazabilidad de granos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnAnular.Enabled = item.Estado != "ANULADO";
        }

        private void cboOrdenFabricacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            txtCantidadSacos.Clear();
            CargarSalidasDeOrden();
        }

        private void cboSalida_SelectedIndexChanged(object sender, EventArgs e)
        {
            EvaluarCoberturaYSugerir();
        }

        private void chkInsumosCompletos_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstadoComplementaria();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            _modoNuevo = true;
            CargarCatalogos();
            grpDatos.Enabled = true;
            btnRegistrar.Enabled = _ordenesHabilitadas.Count > 0 && _salidasDisponibles.Count > 0 && _operariosActivos.Count > 0;
            btnAnular.Enabled = false;
            txtEstado.Text = "NUEVO LOTE";
            EvaluarCoberturaYSugerir();
            txtTemperatura.Focus();
        }

        private void btnGenerarComplementaria_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cboOrdenFabricacion.SelectedItem is entOrdenFabricacion orden))
                {
                    MessageBox.Show("Seleccione una orden de fabricación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_idFormulaActual <= 0)
                {
                    MessageBox.Show("Seleccione una salida de abastecimiento válida para identificar la fórmula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!(cboInsumoFaltante.SelectedItem is entFormulaDetalle fd))
                {
                    MessageBox.Show("Seleccione la materia prima faltante de la fórmula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal cantFaltante;
                if (!UtilidadesUI.IntentarDecimal(txtToneladasFaltantes.Text, out cantFaltante) || cantFaltante <= 0)
                {
                    MessageBox.Show("Ingrese las toneladas faltantes mayores a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtToneladasFaltantes.Focus();
                    return;
                }

                entSolicitudMateriaPrima solComp = new entSolicitudMateriaPrima
                {
                    IdOrdenFabricacion = orden.IdOrdenFabricacion,
                    IdFormula = _idFormulaActual,
                    EsComplementaria = true,
                    Observacion = "Solicitud complementaria generada desde cierre de LoteProducto",
                    Detalles = new List<entDetalleSolicitudMateriaPrima>
                    {
                        new entDetalleSolicitudMateriaPrima
                        {
                            IdMateriaPrima = fd.IdMateriaPrima,
                            CantidadRequeridaToneladas = Math.Round(cantFaltante, 2)
                        }
                    }
                };

                logSolicitudMateriaPrima.Instancia.Registrar(solComp);
                MessageBox.Show(
                    "Solicitud complementaria de materia prima registrada (ID: " + solComp.IdSolicitudMP + ").\nSolicite el despacho en Almacén (Salidas de Abastecimiento) antes de cerrar el lote.",
                    "Solicitud Complementaria",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtToneladasFaltantes.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al generar solicitud complementaria", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cboOrdenFabricacion.SelectedItem is entOrdenFabricacion orden))
                {
                    MessageBox.Show("Debe seleccionar una orden de fabricación habilitada.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!(cboSalida.SelectedItem is entSalidaAbastecimiento salida))
                {
                    MessageBox.Show("Debe seleccionar una salida de abastecimiento completada.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!(cboOperario.SelectedItem is entOperarioProduccion operario))
                {
                    MessageBox.Show("Debe seleccionar un operario de producción responsable.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal temp;
                if (!UtilidadesUI.IntentarDecimal(txtTemperatura.Text, out temp))
                {
                    MessageBox.Show("Ingrese la temperatura de peletizado en grados Celsius (rango permitido: 80.00 °C - 85.00 °C).", "Validación Térmica", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTemperatura.Focus();
                    return;
                }

                int sacos;
                if (!UtilidadesUI.IntentarEntero(txtCantidadSacos.Text, out sacos) || sacos <= 0)
                {
                    MessageBox.Show("Ingrese una cantidad de sacos elaborados mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCantidadSacos.Focus();
                    return;
                }

                entLoteProducto ent = new entLoteProducto
                {
                    IdOrdenFabricacion = orden.IdOrdenFabricacion,
                    IdSalida = salida.IdSalida,
                    IdOperario = operario.IdOperario,
                    InsumosCompletos = chkInsumosCompletos.Checked,
                    TemperaturaPeletizado = Math.Round(temp, 2),
                    CantidadSacos = sacos,
                    CodigoLote = txtCodigoLote.Text.Trim()
                };

                logLoteProducto.Instancia.Registrar(ent);
                MessageBox.Show("Lote de producto terminado cerrado correctamente (ID: " + ent.IdLoteProducto + ").", "Lote de Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idNuevo = ent.IdLoteProducto;
                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarCatalogos();
                ListarLotes();
                SeleccionarLotePorId(idNuevo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cierre de Lote Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_loteSeleccionado == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular el lote '" + _loteSeleccionado.CodigoLote + "'?\nSolo se permite anular antes de incluirse en una Nota de Transferencia activa.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logLoteProducto.Instancia.Anular(_loteSeleccionado.IdLoteProducto);
                    MessageBox.Show("Lote de producto anulado correctamente.", "Lote de Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarCatalogos();
                    ListarLotes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular el lote", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            ListarLotes();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvLotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLotes.Rows.Count) return;
            if (!(dgvLotes.Rows[e.RowIndex].DataBoundItem is entLoteProducto item)) return;

            MostrarLoteSeleccionado(item);
        }
    }
}
