using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConstanciaInternamiento : Form
    {
        private List<entNotaTransferencia> _notasConformes = new List<entNotaTransferencia>();
        private List<entUbicacionAlmacen> _ubicacionesActivas = new List<entUbicacionAlmacen>();
        private entConstanciaInternamiento _constanciaSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmConstanciaInternamiento()
        {
            InitializeComponent();
        }

        private void FrmConstanciaInternamiento_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            ConfigurarEstadoInicial();
            ListarConstancias();
        }

        private void CargarCatalogos()
        {
            try
            {
                _notasConformes = logConstanciaInternamiento.Instancia.ListarNotasConformesDisponibles();
                cboNotaTransferencia.DataSource = null;
                cboNotaTransferencia.DisplayMember = "DescripcionSelector";
                cboNotaTransferencia.ValueMember = "IdNotaTransferencia";
                cboNotaTransferencia.DataSource = _notasConformes;

                _ubicacionesActivas = logUbicacionAlmacen.Instancia.Listar(false);
                cboUbicacion.DataSource = null;
                cboUbicacion.DisplayMember = "DescripcionSelector";
                cboUbicacion.ValueMember = "IdUbicacion";
                cboUbicacion.DataSource = _ubicacionesActivas;

                MostrarDetalleNotaSeleccionada();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarDetalleNotaSeleccionada()
        {
            if (cboNotaTransferencia.SelectedItem is entNotaTransferencia nota)
            {
                txtSacosNota.Text = nota.CantidadTotalSacos.ToString();
                if (_modoNuevo)
                {
                    txtCantidadSacos.Text = nota.CantidadTotalSacos.ToString();
                }

                List<entDetalleNotaTransferencia> detalle = logConstanciaInternamiento.Instancia.ListarDetalleNotaTransferencia(nota.IdNotaTransferencia);
                dgvDetalleNota.DataSource = null;
                dgvDetalleNota.DataSource = detalle;
                ConfigurarColumnasDetalleNota();
            }
            else
            {
                txtSacosNota.Clear();
                if (_modoNuevo) txtCantidadSacos.Clear();
                dgvDetalleNota.DataSource = null;
            }
        }

        private void ConfigurarColumnasDetalleNota()
        {
            if (dgvDetalleNota.Columns["IdDetalleNT"] != null) dgvDetalleNota.Columns["IdDetalleNT"].Visible = false;
            if (dgvDetalleNota.Columns["IdNotaTransferencia"] != null) dgvDetalleNota.Columns["IdNotaTransferencia"].Visible = false;
            if (dgvDetalleNota.Columns["IdLoteProducto"] != null) dgvDetalleNota.Columns["IdLoteProducto"].Visible = false;

            if (dgvDetalleNota.Columns["CodigoLote"] != null) dgvDetalleNota.Columns["CodigoLote"].HeaderText = "Cód. Lote";
            if (dgvDetalleNota.Columns["CodigoProducto"] != null) dgvDetalleNota.Columns["CodigoProducto"].HeaderText = "Cód. Prod.";
            if (dgvDetalleNota.Columns["NombreProducto"] != null) dgvDetalleNota.Columns["NombreProducto"].HeaderText = "Producto Balanceado";
            if (dgvDetalleNota.Columns["CantidadSacos"] != null) dgvDetalleNota.Columns["CantidadSacos"].HeaderText = "Sacos";
            if (dgvDetalleNota.Columns["PesoTotalToneladas"] != null)
            {
                dgvDetalleNota.Columns["PesoTotalToneladas"].HeaderText = "Peso (TM)";
                dgvDetalleNota.Columns["PesoTotalToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalleNota.Columns["TemperaturaPeletizado"] != null)
            {
                dgvDetalleNota.Columns["TemperaturaPeletizado"].HeaderText = "Temp. (°C)";
                dgvDetalleNota.Columns["TemperaturaPeletizado"].DefaultCellStyle.Format = "N2";
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _constanciaSeleccionada = null;
            grpDatos.Enabled = false;
            btnRegistrar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _constanciaSeleccionada = null;
            txtIdConstancia.Clear();
            txtNumeroConstancia.Clear();
            txtEstado.Clear();
            txtCantidadSacos.Clear();
            txtObservacion.Clear();
        }

        private void ListarConstancias()
        {
            try
            {
                List<entConstanciaInternamiento> lista = logConstanciaInternamiento.Instancia.Listar();
                dgvConstancias.DataSource = null;
                dgvConstancias.DataSource = lista;

                if (dgvConstancias.Columns["IdConstancia"] != null) dgvConstancias.Columns["IdConstancia"].Visible = false;
                if (dgvConstancias.Columns["IdNotaTransferencia"] != null) dgvConstancias.Columns["IdNotaTransferencia"].Visible = false;
                if (dgvConstancias.Columns["IdUbicacion"] != null) dgvConstancias.Columns["IdUbicacion"].Visible = false;

                if (dgvConstancias.Columns["NumeroConstancia"] != null) dgvConstancias.Columns["NumeroConstancia"].HeaderText = "N° Constancia";
                if (dgvConstancias.Columns["NumeroNota"] != null) dgvConstancias.Columns["NumeroNota"].HeaderText = "Nota Transf.";
                if (dgvConstancias.Columns["CodigoUbicacion"] != null) dgvConstancias.Columns["CodigoUbicacion"].HeaderText = "Ubicación";
                if (dgvConstancias.Columns["Zona"] != null) dgvConstancias.Columns["Zona"].HeaderText = "Zona";
                if (dgvConstancias.Columns["Pasillo"] != null) dgvConstancias.Columns["Pasillo"].HeaderText = "Pasillo";
                if (dgvConstancias.Columns["CantidadSacos"] != null) dgvConstancias.Columns["CantidadSacos"].HeaderText = "Sacos";
                if (dgvConstancias.Columns["FechaInternamiento"] != null)
                {
                    dgvConstancias.Columns["FechaInternamiento"].HeaderText = "Fecha";
                    dgvConstancias.Columns["FechaInternamiento"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvConstancias.Columns["Observacion"] != null) dgvConstancias.Columns["Observacion"].HeaderText = "Observación";
                if (dgvConstancias.Columns["Estado"] != null) dgvConstancias.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar constancias", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboNotaTransferencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            MostrarDetalleNotaSeleccionada();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarCatalogos();
            _modoNuevo = true;
            grpDatos.Enabled = true;
            btnRegistrar.Enabled = _notasConformes.Count > 0 && _ubicacionesActivas.Count > 0;
            btnAnular.Enabled = false;
            txtEstado.Text = "CONFIRMADO (Nueva)";
            MostrarDetalleNotaSeleccionada();
            txtCantidadSacos.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cboNotaTransferencia.SelectedItem is entNotaTransferencia nota))
                {
                    MessageBox.Show("Debe seleccionar una nota de transferencia interna en estado CONFORME.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!(cboUbicacion.SelectedItem is entUbicacionAlmacen ubicacion))
                {
                    MessageBox.Show("Debe seleccionar una ubicación de almacén activa.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int cantidadSacos;
                if (!UtilidadesUI.IntentarEntero(txtCantidadSacos.Text, out cantidadSacos) || cantidadSacos <= 0)
                {
                    MessageBox.Show("Ingrese una cantidad válida de sacos (entero mayor a cero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCantidadSacos.Focus();
                    return;
                }

                entConstanciaInternamiento ent = new entConstanciaInternamiento
                {
                    IdNotaTransferencia = nota.IdNotaTransferencia,
                    IdUbicacion = ubicacion.IdUbicacion,
                    CantidadSacos = cantidadSacos,
                    NumeroConstancia = txtNumeroConstancia.Text.Trim(),
                    Observacion = txtObservacion.Text.Trim()
                };

                logConstanciaInternamiento.Instancia.Registrar(ent, nota, ubicacion);
                MessageBox.Show("Constancia de internamiento registrada (ID: " + ent.IdConstancia + "). Stock de producto terminado actualizado.", "Constancia de Internamiento", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarCatalogos();
                ListarConstancias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar constancia", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_constanciaSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la constancia '" + _constanciaSeleccionada.NumeroConstancia + "'?\nSolo se permite anular si no está comprometida en una Orden de Envío activa.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logConstanciaInternamiento.Instancia.Anular(_constanciaSeleccionada.IdConstancia);
                    MessageBox.Show("Constancia anulada correctamente.", "Constancia de Internamiento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarCatalogos();
                    ListarConstancias();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la constancia", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            ListarConstancias();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvConstancias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvConstancias.Rows.Count) return;
            if (!(dgvConstancias.Rows[e.RowIndex].DataBoundItem is entConstanciaInternamiento item)) return;

            _modoNuevo = false;
            _constanciaSeleccionada = item;
            grpDatos.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdConstancia.Text = item.IdConstancia.ToString();
            txtNumeroConstancia.Text = item.NumeroConstancia;
            txtEstado.Text = item.Estado;
            txtCantidadSacos.Text = item.CantidadSacos.ToString();
            txtObservacion.Text = item.Observacion;

            try
            {
                List<entDetalleNotaTransferencia> detalle = logConstanciaInternamiento.Instancia.ListarDetalleNotaTransferencia(item.IdNotaTransferencia);
                dgvDetalleNota.DataSource = null;
                dgvDetalleNota.DataSource = detalle;
                ConfigurarColumnasDetalleNota();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al consultar lotes de nota", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnAnular.Enabled = item.Estado != "ANULADO";
        }
    }
}
