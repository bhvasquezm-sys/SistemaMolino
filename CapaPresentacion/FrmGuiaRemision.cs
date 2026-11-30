using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmGuiaRemision : Form
    {
        private List<entOrdenEnvio> _ordenesAutorizadas = new List<entOrdenEnvio>();
        private entGuiaRemision _guiaSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmGuiaRemision()
        {
            InitializeComponent();
        }

        private void FrmGuiaRemision_Load(object sender, EventArgs e)
        {
            CargarOrdenesAutorizadas();
            ConfigurarEstadoInicial();
            ListarGuias();
        }

        private void CargarOrdenesAutorizadas()
        {
            try
            {
                _ordenesAutorizadas = logGuiaRemision.Instancia.ListarOrdenesEnvioAutorizadas();
                cboOrdenEnvio.DataSource = null;
                cboOrdenEnvio.DisplayMember = "DescripcionSelector";
                cboOrdenEnvio.ValueMember = "IdOrdenEnvio";
                cboOrdenEnvio.DataSource = _ordenesAutorizadas;

                MostrarDatosOrdenSeleccionada();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar órdenes de envío autorizadas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarDatosOrdenSeleccionada()
        {
            if (cboOrdenEnvio.SelectedItem is entOrdenEnvio oe)
            {
                txtCliente.Text = oe.RazonSocialCliente;
                txtTransportista.Text = oe.RazonSocialTransportista;
                txtPlaca.Text = oe.Placa;
                txtCantidadSacosOrden.Text = oe.CantidadSacos.HasValue ? oe.CantidadSacos.Value.ToString() : "0";
            }
            else
            {
                txtCliente.Clear();
                txtTransportista.Clear();
                txtPlaca.Clear();
                txtCantidadSacosOrden.Clear();
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _guiaSeleccionada = null;
            grpEmision.Enabled = false;
            grpControlDespacho.Enabled = false;
            txtCantidadFisica.Enabled = false;
            btnAutorizarSalida.Enabled = false;
            txtCodigoCargo.Enabled = false;
            btnRegistrarCargo.Enabled = false;
            btnRegistrar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _guiaSeleccionada = null;
            txtIdGuia.Clear();
            txtNumeroGuia.Clear();
            txtEstadoGuia.Clear();
            txtPuntoPartida.Clear();
            txtPuntoLlegada.Clear();
            txtGuiaSeleccionada.Clear();
            txtSacosEsperados.Clear();
            txtCantidadFisica.Clear();
            txtCodigoCargo.Clear();
        }

        private void ListarGuias()
        {
            try
            {
                List<entGuiaRemision> lista = logGuiaRemision.Instancia.Listar();
                dgvGuias.DataSource = null;
                dgvGuias.DataSource = lista;

                if (dgvGuias.Columns["IdGuiaRemision"] != null) dgvGuias.Columns["IdGuiaRemision"].Visible = false;
                if (dgvGuias.Columns["IdOrdenEnvio"] != null) dgvGuias.Columns["IdOrdenEnvio"].Visible = false;
                if (dgvGuias.Columns["PuntoPartida"] != null) dgvGuias.Columns["PuntoPartida"].Visible = false;
                if (dgvGuias.Columns["PuntoLlegada"] != null) dgvGuias.Columns["PuntoLlegada"].Visible = false;
                if (dgvGuias.Columns["FechaAutorizacionSalida"] != null) dgvGuias.Columns["FechaAutorizacionSalida"].Visible = false;
                if (dgvGuias.Columns["FechaCierreDespacho"] != null) dgvGuias.Columns["FechaCierreDespacho"].Visible = false;

                if (dgvGuias.Columns["NumeroGuia"] != null) dgvGuias.Columns["NumeroGuia"].HeaderText = "N° Guía";
                if (dgvGuias.Columns["NumeroOrdenEnvio"] != null) dgvGuias.Columns["NumeroOrdenEnvio"].HeaderText = "Orden Envío";
                if (dgvGuias.Columns["NumeroPedido"] != null) dgvGuias.Columns["NumeroPedido"].HeaderText = "Pedido";
                if (dgvGuias.Columns["RazonSocialCliente"] != null) dgvGuias.Columns["RazonSocialCliente"].HeaderText = "Cliente";
                if (dgvGuias.Columns["RazonSocialTransportista"] != null) dgvGuias.Columns["RazonSocialTransportista"].HeaderText = "Transportista";
                if (dgvGuias.Columns["Placa"] != null) dgvGuias.Columns["Placa"].HeaderText = "Placa";
                if (dgvGuias.Columns["CantidadSacosGuia"] != null) dgvGuias.Columns["CantidadSacosGuia"].HeaderText = "Sacos Guía";
                if (dgvGuias.Columns["CantidadFisicaValidada"] != null) dgvGuias.Columns["CantidadFisicaValidada"].HeaderText = "Físico Validado";
                if (dgvGuias.Columns["SalidaAutorizada"] != null) dgvGuias.Columns["SalidaAutorizada"].HeaderText = "Salida Aut.";
                if (dgvGuias.Columns["FechaEmision"] != null)
                {
                    dgvGuias.Columns["FechaEmision"].HeaderText = "Fecha Emisión";
                    dgvGuias.Columns["FechaEmision"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvGuias.Columns["CodigoCargoEntrega"] != null) dgvGuias.Columns["CodigoCargoEntrega"].HeaderText = "Cargo Entrega";
                if (dgvGuias.Columns["Estado"] != null) dgvGuias.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar guías de remisión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarGuiaPorId(int idGuia)
        {
            foreach (DataGridViewRow row in dgvGuias.Rows)
            {
                if (row.DataBoundItem is entGuiaRemision item && item.IdGuiaRemision == idGuia)
                {
                    row.Selected = true;
                    dgvGuias.CurrentCell = row.Cells["NumeroGuia"];
                    CargarGuiaSeleccionada(item);
                    break;
                }
            }
        }

        private void CargarGuiaSeleccionada(entGuiaRemision item)
        {
            _modoNuevo = false;
            _guiaSeleccionada = item;
            grpEmision.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdGuia.Text = item.IdGuiaRemision.ToString();
            txtNumeroGuia.Text = item.NumeroGuia;
            txtEstadoGuia.Text = item.Estado;
            txtCliente.Text = item.RazonSocialCliente;
            txtTransportista.Text = item.RazonSocialTransportista;
            txtPlaca.Text = item.Placa;
            txtCantidadSacosOrden.Text = item.CantidadSacosGuia.ToString();
            txtPuntoPartida.Text = item.PuntoPartida;
            txtPuntoLlegada.Text = item.PuntoLlegada;

            grpControlDespacho.Enabled = true;
            txtGuiaSeleccionada.Text = item.NumeroGuia + " (" + item.Estado + ")";
            txtSacosEsperados.Text = item.CantidadSacosGuia.ToString();
            txtCantidadFisica.Text = item.CantidadFisicaValidada > 0 ? item.CantidadFisicaValidada.ToString() : string.Empty;
            txtCodigoCargo.Text = item.CodigoCargoEntrega;

            bool pendienteAutorizar = item.Estado == "PENDIENTE" && !item.SalidaAutorizada;
            bool pendienteCargo = item.Estado == "CONFIRMADO" && item.SalidaAutorizada;

            txtCantidadFisica.Enabled = pendienteAutorizar;
            btnAutorizarSalida.Enabled = pendienteAutorizar;

            txtCodigoCargo.Enabled = pendienteCargo;
            btnRegistrarCargo.Enabled = pendienteCargo;

            btnAnular.Enabled = pendienteAutorizar;
        }

        private void cboOrdenEnvio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            MostrarDatosOrdenSeleccionada();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarOrdenesAutorizadas();
            _modoNuevo = true;
            grpEmision.Enabled = true;
            grpControlDespacho.Enabled = false;
            btnRegistrar.Enabled = _ordenesAutorizadas.Count > 0;
            btnAnular.Enabled = false;
            txtEstadoGuia.Text = "PENDIENTE (Nueva)";
            MostrarDatosOrdenSeleccionada();
            txtPuntoPartida.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboOrdenEnvio.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar una orden de envío autorizada.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entGuiaRemision ent = new entGuiaRemision
                {
                    IdOrdenEnvio = Convert.ToInt32(cboOrdenEnvio.SelectedValue),
                    NumeroGuia = txtNumeroGuia.Text.Trim(),
                    PuntoPartida = txtPuntoPartida.Text.Trim(),
                    PuntoLlegada = txtPuntoLlegada.Text.Trim()
                };

                logGuiaRemision.Instancia.Registrar(ent);
                MessageBox.Show("Guía de Remisión generada correctamente (ID: " + ent.IdGuiaRemision + "). Ahora valide el conteo físico de sacos para autorizar la salida.", "Guía de Remisión", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarOrdenesAutorizadas();
                ListarGuias();
                SeleccionarGuiaPorId(ent.IdGuiaRemision);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al generar guía de remisión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAutorizarSalida_Click(object sender, EventArgs e)
        {
            if (_guiaSeleccionada == null) return;

            try
            {
                int cantidadFisica;
                if (!UtilidadesUI.IntentarEntero(txtCantidadFisica.Text, out cantidadFisica) || cantidadFisica <= 0)
                {
                    MessageBox.Show("Debe ingresar la cantidad física cargada (entero mayor a cero).", "Validación Obligatoria", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCantidadFisica.Focus();
                    return;
                }

                logGuiaRemision.Instancia.AutorizarSalida(
                    _guiaSeleccionada.IdGuiaRemision,
                    _guiaSeleccionada.CantidadSacosGuia,
                    cantidadFisica);

                MessageBox.Show("Conteo físico verificado. Salida autorizada y stock terminado descontado.", "Salida Autorizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idActual = _guiaSeleccionada.IdGuiaRemision;
                ConfigurarEstadoInicial();
                CargarOrdenesAutorizadas();
                ListarGuias();
                SeleccionarGuiaPorId(idActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación de Salida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRegistrarCargo_Click(object sender, EventArgs e)
        {
            if (_guiaSeleccionada == null) return;

            try
            {
                logGuiaRemision.Instancia.RegistrarCargoEntrega(_guiaSeleccionada.IdGuiaRemision, txtCodigoCargo.Text.Trim());
                MessageBox.Show("Código de cargo de entrega registrado y despacho completado.", "Cierre de Despacho", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idActual = _guiaSeleccionada.IdGuiaRemision;
                ConfigurarEstadoInicial();
                CargarOrdenesAutorizadas();
                ListarGuias();
                SeleccionarGuiaPorId(idActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar cargo de entrega", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_guiaSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la guía de remisión '" + _guiaSeleccionada.NumeroGuia + "'?\nSolo puede anularse antes de autorizar la salida vehicular.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logGuiaRemision.Instancia.Anular(_guiaSeleccionada.IdGuiaRemision);
                    MessageBox.Show("Guía de remisión anulada correctamente.", "Guía de Remisión", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarOrdenesAutorizadas();
                    ListarGuias();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la guía", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            LimpiarFormulario();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarOrdenesAutorizadas();
            ListarGuias();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvGuias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvGuias.Rows.Count) return;
            if (!(dgvGuias.Rows[e.RowIndex].DataBoundItem is entGuiaRemision item)) return;

            CargarGuiaSeleccionada(item);
        }
    }
}
