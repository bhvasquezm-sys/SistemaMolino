using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmSolicitudMateriaPrima : Form
    {
        private List<entOrdenFabricacion> _ordenesConfirmadas = new List<entOrdenFabricacion>();
        private List<entFormulaNutricional> _formulasOrden = new List<entFormulaNutricional>();
        private List<entFormulaDetalle> _insumosFormula = new List<entFormulaDetalle>();
        private List<entDetalleSolicitudMateriaPrima> _detalleCalculado = new List<entDetalleSolicitudMateriaPrima>();
        private entSolicitudMateriaPrima _solicitudSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmSolicitudMateriaPrima()
        {
            InitializeComponent();
        }

        private void FrmSolicitudMateriaPrima_Load(object sender, EventArgs e)
        {
            CargarOrdenesConfirmadas();
            ConfigurarEstadoInicial();
            ListarSolicitudes();
        }

        private void CargarOrdenesConfirmadas()
        {
            try
            {
                _ordenesConfirmadas = logSolicitudMateriaPrima.Instancia.ListarOrdenesConfirmadas();
                cboOrdenFabricacion.DataSource = null;
                cboOrdenFabricacion.DisplayMember = "DescripcionSelector";
                cboOrdenFabricacion.ValueMember = "IdOrdenFabricacion";
                cboOrdenFabricacion.DataSource = _ordenesConfirmadas;

                CargarFormulasDeOrden();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar órdenes de fabricación confirmadas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarFormulasDeOrden()
        {
            if (cboOrdenFabricacion.SelectedItem is entOrdenFabricacion orden)
            {
                _formulasOrden = logSolicitudMateriaPrima.Instancia.ListarFormulasVigentesDeOrden(orden);
                cboFormula.DataSource = null;
                cboFormula.DisplayMember = "DescripcionSelector";
                cboFormula.ValueMember = "IdFormula";
                cboFormula.DataSource = _formulasOrden;

                if (_modoNuevo && !chkEsComplementaria.Checked && _formulasOrden.Count > 1)
                {
                    HashSet<int> formulasYaSolicitadas = new HashSet<int>(
                        logSolicitudMateriaPrima.Instancia.Listar()
                            .Where(s => s.IdOrdenFabricacion == orden.IdOrdenFabricacion && !s.EsComplementaria && s.Estado != "ANULADO")
                            .Select(s => s.IdFormula));

                    entFormulaNutricional pendiente = _formulasOrden.FirstOrDefault(f => !formulasYaSolicitadas.Contains(f.IdFormula));
                    if (pendiente != null)
                    {
                        cboFormula.SelectedValue = pendiente.IdFormula;
                    }
                }

                CargarInsumosDeFormulaSeleccionada();
            }
            else
            {
                _formulasOrden = new List<entFormulaNutricional>();
                cboFormula.DataSource = null;
                _insumosFormula = new List<entFormulaDetalle>();
                cboInsumoComp.DataSource = null;
            }
        }

        private void CargarInsumosDeFormulaSeleccionada()
        {
            if (cboFormula.SelectedItem is entFormulaNutricional fn)
            {
                _insumosFormula = logFormulaNutricional.Instancia.ListarDetalle(fn.IdFormula)
                    .Where(d => d.Estado)
                    .ToList();
                cboInsumoComp.DataSource = null;
                cboInsumoComp.DisplayMember = "NombreMateriaPrima";
                cboInsumoComp.ValueMember = "IdMateriaPrima";
                cboInsumoComp.DataSource = _insumosFormula;

                if (_modoNuevo && !chkEsComplementaria.Checked)
                {
                    CalcularDosificacionAutomatica(false);
                }
            }
            else
            {
                _insumosFormula = new List<entFormulaDetalle>();
                cboInsumoComp.DataSource = null;
                txtVolumenObjetivo.Clear();
                if (_modoNuevo)
                {
                    _detalleCalculado = new List<entDetalleSolicitudMateriaPrima>();
                    RefrescarDetalle();
                }
            }
        }

        private void CalcularDosificacionAutomatica(bool mostrarErrores)
        {
            if (!(cboOrdenFabricacion.SelectedItem is entOrdenFabricacion orden) ||
                !(cboFormula.SelectedItem is entFormulaNutricional fn))
            {
                return;
            }

            try
            {
                decimal volumenObjetivo;
                _detalleCalculado = logSolicitudMateriaPrima.Instancia.CalcularDosificacionPrevia(
                    orden.IdOrdenFabricacion,
                    fn.IdFormula,
                    out volumenObjetivo);
                txtVolumenObjetivo.Text = volumenObjetivo.ToString("N2");
                RefrescarDetalle();
            }
            catch (Exception ex)
            {
                if (mostrarErrores)
                {
                    MessageBox.Show(ex.Message, "Error al calcular dosificación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _solicitudSeleccionada = null;
            grpDatos.Enabled = false;
            grpComplementaria.Enabled = false;
            btnCalcularDosificacion.Enabled = false;
            btnRegistrar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _solicitudSeleccionada = null;
            txtIdSolicitud.Clear();
            txtNumeroSolicitud.Clear();
            txtEstado.Clear();
            txtVolumenObjetivo.Clear();
            chkEsComplementaria.Checked = false;
            txtObservacion.Clear();
            txtCantidadComp.Clear();
            _detalleCalculado = new List<entDetalleSolicitudMateriaPrima>();
            RefrescarDetalle();
        }

        private void ListarSolicitudes()
        {
            try
            {
                List<entSolicitudMateriaPrima> lista = logSolicitudMateriaPrima.Instancia.Listar();
                dgvSolicitudes.DataSource = null;
                dgvSolicitudes.DataSource = lista;

                if (dgvSolicitudes.Columns["IdSolicitudMP"] != null) dgvSolicitudes.Columns["IdSolicitudMP"].Visible = false;
                if (dgvSolicitudes.Columns["IdOrdenFabricacion"] != null) dgvSolicitudes.Columns["IdOrdenFabricacion"].Visible = false;
                if (dgvSolicitudes.Columns["IdFormula"] != null) dgvSolicitudes.Columns["IdFormula"].Visible = false;
                if (dgvSolicitudes.Columns["CodigoFormula"] != null) dgvSolicitudes.Columns["CodigoFormula"].Visible = false;

                if (dgvSolicitudes.Columns["NumeroSolicitud"] != null) dgvSolicitudes.Columns["NumeroSolicitud"].HeaderText = "N° Solicitud";
                if (dgvSolicitudes.Columns["NumeroOrdenFab"] != null) dgvSolicitudes.Columns["NumeroOrdenFab"].HeaderText = "Orden Fab.";
                if (dgvSolicitudes.Columns["NombreProducto"] != null) dgvSolicitudes.Columns["NombreProducto"].HeaderText = "Producto";
                if (dgvSolicitudes.Columns["NombreFormula"] != null) dgvSolicitudes.Columns["NombreFormula"].HeaderText = "Fórmula";
                if (dgvSolicitudes.Columns["EsComplementaria"] != null) dgvSolicitudes.Columns["EsComplementaria"].HeaderText = "Complem.";
                if (dgvSolicitudes.Columns["VolumenObjetivoToneladas"] != null)
                {
                    dgvSolicitudes.Columns["VolumenObjetivoToneladas"].HeaderText = "Obj. (TM)";
                    dgvSolicitudes.Columns["VolumenObjetivoToneladas"].DefaultCellStyle.Format = "N2";
                }
                if (dgvSolicitudes.Columns["FechaSolicitud"] != null)
                {
                    dgvSolicitudes.Columns["FechaSolicitud"].HeaderText = "Fecha";
                    dgvSolicitudes.Columns["FechaSolicitud"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvSolicitudes.Columns["Observacion"] != null) dgvSolicitudes.Columns["Observacion"].HeaderText = "Observación";
                if (dgvSolicitudes.Columns["Estado"] != null) dgvSolicitudes.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar solicitudes de materia prima", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDetalle()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = new List<entDetalleSolicitudMateriaPrima>(_detalleCalculado);

            if (dgvDetalle.Columns["IdDetalleSMP"] != null) dgvDetalle.Columns["IdDetalleSMP"].Visible = false;
            if (dgvDetalle.Columns["IdSolicitudMP"] != null) dgvDetalle.Columns["IdSolicitudMP"].Visible = false;
            if (dgvDetalle.Columns["IdMateriaPrima"] != null) dgvDetalle.Columns["IdMateriaPrima"].Visible = false;

            if (dgvDetalle.Columns["CodigoMateriaPrima"] != null) dgvDetalle.Columns["CodigoMateriaPrima"].HeaderText = "Cód.";
            if (dgvDetalle.Columns["NombreMateriaPrima"] != null) dgvDetalle.Columns["NombreMateriaPrima"].HeaderText = "Grano / Insumo";
            if (dgvDetalle.Columns["UnidadMedida"] != null) dgvDetalle.Columns["UnidadMedida"].HeaderText = "UM";
            if (dgvDetalle.Columns["PorcentajeFormula"] != null)
            {
                dgvDetalle.Columns["PorcentajeFormula"].HeaderText = "% Fórmula";
                dgvDetalle.Columns["PorcentajeFormula"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["CantidadRequeridaToneladas"] != null)
            {
                dgvDetalle.Columns["CantidadRequeridaToneladas"].HeaderText = "Cant. Req. (TM)";
                dgvDetalle.Columns["CantidadRequeridaToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["CantidadRequeridaKilogramos"] != null)
            {
                dgvDetalle.Columns["CantidadRequeridaKilogramos"].HeaderText = "Cant. Req. (Kg)";
                dgvDetalle.Columns["CantidadRequeridaKilogramos"].DefaultCellStyle.Format = "N2";
            }
        }

        private void cboOrdenFabricacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            CargarFormulasDeOrden();
        }

        private void cboFormula_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            CargarInsumosDeFormulaSeleccionada();
        }

        private void chkEsComplementaria_CheckedChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;

            bool comp = chkEsComplementaria.Checked;
            grpComplementaria.Enabled = comp;
            btnCalcularDosificacion.Enabled = !comp;

            if (comp)
            {
                _detalleCalculado = new List<entDetalleSolicitudMateriaPrima>();
                txtVolumenObjetivo.Text = "0.00";
                RefrescarDetalle();
            }
            else
            {
                CalcularDosificacionAutomatica(false);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            _modoNuevo = true;
            CargarOrdenesConfirmadas();
            grpDatos.Enabled = true;
            grpComplementaria.Enabled = false;
            btnCalcularDosificacion.Enabled = _ordenesConfirmadas.Count > 0 && _formulasOrden.Count > 0;
            btnRegistrar.Enabled = _ordenesConfirmadas.Count > 0 && _formulasOrden.Count > 0;
            btnAnular.Enabled = false;
            txtEstado.Text = "PENDIENTE (Nueva)";
            CalcularDosificacionAutomatica(false);
            cboOrdenFabricacion.Focus();
        }

        private void btnCalcularDosificacion_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            CalcularDosificacionAutomatica(true);
        }

        private void btnAgregarInsumo_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo || !chkEsComplementaria.Checked) return;

            if (!(cboInsumoComp.SelectedItem is entFormulaDetalle fd))
            {
                MessageBox.Show("Seleccione un insumo perteneciente a la fórmula vigente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal cantTm;
            if (!UtilidadesUI.IntentarDecimal(txtCantidadComp.Text, out cantTm) || cantTm <= 0)
            {
                MessageBox.Show("Ingrese la cantidad faltante en toneladas mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidadComp.Focus();
                return;
            }

            if (_detalleCalculado.Any(d => d.IdMateriaPrima == fd.IdMateriaPrima))
            {
                MessageBox.Show("El insumo ya fue agregado a la solicitud complementaria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _detalleCalculado.Add(new entDetalleSolicitudMateriaPrima
            {
                IdMateriaPrima = fd.IdMateriaPrima,
                CodigoMateriaPrima = fd.CodigoMateriaPrima,
                NombreMateriaPrima = fd.NombreMateriaPrima,
                UnidadMedida = fd.UnidadMedida,
                PorcentajeFormula = fd.Porcentaje,
                CantidadRequeridaToneladas = Math.Round(cantTm, 2)
            });

            txtVolumenObjetivo.Text = _detalleCalculado.Sum(d => d.CantidadRequeridaToneladas).ToString("N2");
            txtCantidadComp.Clear();
            RefrescarDetalle();
        }

        private void btnQuitarInsumo_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo || !chkEsComplementaria.Checked) return;
            if (dgvDetalle.CurrentRow == null || !(dgvDetalle.CurrentRow.DataBoundItem is entDetalleSolicitudMateriaPrima item))
                return;

            _detalleCalculado.RemoveAll(d => d.IdMateriaPrima == item.IdMateriaPrima);
            txtVolumenObjetivo.Text = _detalleCalculado.Sum(d => d.CantidadRequeridaToneladas).ToString("N2");
            RefrescarDetalle();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboOrdenFabricacion.SelectedValue == null || cboFormula.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar una orden de fabricación confirmada y una fórmula vigente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entSolicitudMateriaPrima ent = new entSolicitudMateriaPrima
                {
                    IdOrdenFabricacion = Convert.ToInt32(cboOrdenFabricacion.SelectedValue),
                    IdFormula = Convert.ToInt32(cboFormula.SelectedValue),
                    EsComplementaria = chkEsComplementaria.Checked,
                    NumeroSolicitud = txtNumeroSolicitud.Text.Trim(),
                    Observacion = txtObservacion.Text.Trim(),
                    Detalles = new List<entDetalleSolicitudMateriaPrima>(_detalleCalculado)
                };

                logSolicitudMateriaPrima.Instancia.Registrar(ent);
                MessageBox.Show("Solicitud de Materia Prima registrada correctamente (ID: " + ent.IdSolicitudMP + ").", "Solicitud de Materia Prima", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarOrdenesConfirmadas();
                ListarSolicitudes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar solicitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_solicitudSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la solicitud '" + _solicitudSeleccionada.NumeroSolicitud + "'?\nSolo se permite anular antes de ejecutarse una Salida de Abastecimiento completada.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logSolicitudMateriaPrima.Instancia.Anular(_solicitudSeleccionada.IdSolicitudMP);
                    MessageBox.Show("Solicitud de materia prima anulada correctamente.", "Solicitud de Materia Prima", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarOrdenesConfirmadas();
                    ListarSolicitudes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la solicitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            LimpiarFormulario();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarOrdenesConfirmadas();
            ListarSolicitudes();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvSolicitudes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSolicitudes.Rows.Count) return;
            if (!(dgvSolicitudes.Rows[e.RowIndex].DataBoundItem is entSolicitudMateriaPrima item)) return;

            _modoNuevo = false;
            _solicitudSeleccionada = item;
            grpDatos.Enabled = false;
            grpComplementaria.Enabled = false;
            btnCalcularDosificacion.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdSolicitud.Text = item.IdSolicitudMP.ToString();
            txtNumeroSolicitud.Text = item.NumeroSolicitud;
            txtEstado.Text = item.Estado;
            txtVolumenObjetivo.Text = item.VolumenObjetivoToneladas.ToString("N2");
            chkEsComplementaria.Checked = item.EsComplementaria;
            txtObservacion.Text = item.Observacion;

            try
            {
                _detalleCalculado = logSolicitudMateriaPrima.Instancia.ListarDetalle(item.IdSolicitudMP);
                RefrescarDetalle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al consultar dosificación de la solicitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnAnular.Enabled = item.Estado != "ANULADO";
        }
    }
}
