using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmOrdenEnvio : Form
    {
        private List<entPedidoVenta> _pedidosDisponibles = new List<entPedidoVenta>();
        private List<entConstanciaInternamiento> _constanciasValidas = new List<entConstanciaInternamiento>();
        private List<entTransportista> _transportistasActivos = new List<entTransportista>();
        private List<entUnidadVehicular> _unidadesTransportista = new List<entUnidadVehicular>();
        private entOrdenEnvio _ordenSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmOrdenEnvio()
        {
            InitializeComponent();
        }

        private void FrmOrdenEnvio_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            ConfigurarEstadoInicial();
            ListarOrdenesEnvio();
        }

        private void CargarCatalogos()
        {
            try
            {
                _pedidosDisponibles = logOrdenEnvio.Instancia.ListarPedidosDisponiblesParaEnvio();
                cboPedidoVenta.DataSource = null;
                cboPedidoVenta.DisplayMember = "DescripcionSelector";
                cboPedidoVenta.ValueMember = "IdPedidoVenta";
                cboPedidoVenta.DataSource = _pedidosDisponibles;

                _transportistasActivos = logTransportista.Instancia.Listar(false);
                cboTransportista.DataSource = null;
                cboTransportista.DisplayMember = "RazonSocial";
                cboTransportista.ValueMember = "IdTransportista";
                cboTransportista.DataSource = _transportistasActivos;

                FiltrarUnidadesPorTransportista();
                EvaluarDisponibilidadConstanciaPedido();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarUnidadesPorTransportista()
        {
            if (cboTransportista.SelectedItem is entTransportista tr)
            {
                _unidadesTransportista = logUnidadVehicular.Instancia.Buscar(string.Empty, tr.IdTransportista, false);
            }
            else
            {
                _unidadesTransportista = new List<entUnidadVehicular>();
            }

            cboUnidadVehicular.DataSource = null;
            cboUnidadVehicular.DisplayMember = "DescripcionSelector";
            cboUnidadVehicular.ValueMember = "IdUnidadVehicular";
            cboUnidadVehicular.DataSource = _unidadesTransportista;
        }

        private void EvaluarDisponibilidadConstanciaPedido()
        {
            if (!_modoNuevo)
                return;

            if (!(cboPedidoVenta.SelectedItem is entPedidoVenta pv))
            {
                txtCliente.Clear();
                txtVolumenPedido.Clear();
                txtSacosPedido.Clear();
                _constanciasValidas = new List<entConstanciaInternamiento>();
                cboConstancia.DataSource = null;
                lblEstadoConstancia.Text = "No hay pedidos confirmados disponibles para envío.";
                grpDespacho.Enabled = false;
                grpPostergacion.Enabled = false;
                btnRegistrar.Enabled = false;
                btnPostergar.Enabled = false;
                return;
            }

            txtCliente.Text = pv.RazonSocialCliente;
            txtVolumenPedido.Text = pv.VolumenTotalToneladas.ToString("N2");
            txtSacosPedido.Text = pv.CantidadTotalSacos.ToString();

            _constanciasValidas = logOrdenEnvio.Instancia.BuscarConstanciasValidasPorPedido(pv.IdPedidoVenta, pv.CantidadTotalSacos);
            cboConstancia.DataSource = null;
            cboConstancia.DisplayMember = "DescripcionSelector";
            cboConstancia.ValueMember = "IdConstancia";
            cboConstancia.DataSource = _constanciasValidas;

            if (_constanciasValidas.Count > 0)
            {
                lblEstadoConstancia.Text = "Constancia completa disponible en almacén: despacho habilitado.";
                grpDespacho.Enabled = true;
                grpPostergacion.Enabled = false;
                btnRegistrar.Enabled = _transportistasActivos.Count > 0 && _unidadesTransportista.Count > 0;
                btnPostergar.Enabled = false;
            }
            else
            {
                lblEstadoConstancia.Text = "Sin Constancia de Internamiento completa: emisión bloqueada (puede postergar).";
                grpDespacho.Enabled = false;
                grpPostergacion.Enabled = true;
                btnRegistrar.Enabled = false;
                btnPostergar.Enabled = true;
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _ordenSeleccionada = null;
            grpPedido.Enabled = false;
            grpDespacho.Enabled = false;
            grpPostergacion.Enabled = false;
            btnRegistrar.Enabled = false;
            btnPostergar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _ordenSeleccionada = null;
            txtIdOrdenEnvio.Clear();
            txtNumeroOrdenEnvio.Clear();
            txtEstado.Clear();
            txtCliente.Clear();
            txtVolumenPedido.Clear();
            txtSacosPedido.Clear();
            txtTarifaFlete.Clear();
            txtMotivoPostergacion.Clear();
            lblEstadoConstancia.Text = "Seleccione 'Nuevo' para verificar constancia en almacén.";
        }

        private void ListarOrdenesEnvio()
        {
            try
            {
                List<entOrdenEnvio> lista = logOrdenEnvio.Instancia.Listar();
                dgvOrdenesEnvio.DataSource = null;
                dgvOrdenesEnvio.DataSource = lista;

                if (dgvOrdenesEnvio.Columns["IdOrdenEnvio"] != null) dgvOrdenesEnvio.Columns["IdOrdenEnvio"].Visible = false;
                if (dgvOrdenesEnvio.Columns["IdPedidoVenta"] != null) dgvOrdenesEnvio.Columns["IdPedidoVenta"].Visible = false;
                if (dgvOrdenesEnvio.Columns["IdConstancia"] != null) dgvOrdenesEnvio.Columns["IdConstancia"].Visible = false;
                if (dgvOrdenesEnvio.Columns["IdTransportista"] != null) dgvOrdenesEnvio.Columns["IdTransportista"].Visible = false;
                if (dgvOrdenesEnvio.Columns["IdUnidadVehicular"] != null) dgvOrdenesEnvio.Columns["IdUnidadVehicular"].Visible = false;

                if (dgvOrdenesEnvio.Columns["NumeroOrdenEnvio"] != null) dgvOrdenesEnvio.Columns["NumeroOrdenEnvio"].HeaderText = "N° Orden Envío";
                if (dgvOrdenesEnvio.Columns["NumeroPedido"] != null) dgvOrdenesEnvio.Columns["NumeroPedido"].HeaderText = "N° Pedido";
                if (dgvOrdenesEnvio.Columns["RazonSocialCliente"] != null) dgvOrdenesEnvio.Columns["RazonSocialCliente"].HeaderText = "Cliente";
                if (dgvOrdenesEnvio.Columns["NumeroConstancia"] != null) dgvOrdenesEnvio.Columns["NumeroConstancia"].HeaderText = "Constancia";
                if (dgvOrdenesEnvio.Columns["CantidadSacos"] != null) dgvOrdenesEnvio.Columns["CantidadSacos"].HeaderText = "Sacos";
                if (dgvOrdenesEnvio.Columns["RazonSocialTransportista"] != null) dgvOrdenesEnvio.Columns["RazonSocialTransportista"].HeaderText = "Transportista";
                if (dgvOrdenesEnvio.Columns["Placa"] != null) dgvOrdenesEnvio.Columns["Placa"].HeaderText = "Placa";
                if (dgvOrdenesEnvio.Columns["TarifaFlete"] != null)
                {
                    dgvOrdenesEnvio.Columns["TarifaFlete"].HeaderText = "Flete (S/)";
                    dgvOrdenesEnvio.Columns["TarifaFlete"].DefaultCellStyle.Format = "N2";
                }
                if (dgvOrdenesEnvio.Columns["FechaProgramacion"] != null)
                {
                    dgvOrdenesEnvio.Columns["FechaProgramacion"].HeaderText = "Fecha Prog.";
                    dgvOrdenesEnvio.Columns["FechaProgramacion"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvOrdenesEnvio.Columns["MotivoPostergacion"] != null) dgvOrdenesEnvio.Columns["MotivoPostergacion"].HeaderText = "Motivo Postergación";
                if (dgvOrdenesEnvio.Columns["Estado"] != null) dgvOrdenesEnvio.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar órdenes de envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboPedidoVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            EvaluarDisponibilidadConstanciaPedido();
        }

        private void cboTransportista_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarUnidadesPorTransportista();
            if (_modoNuevo && _constanciasValidas.Count > 0)
            {
                btnRegistrar.Enabled = _transportistasActivos.Count > 0 && _unidadesTransportista.Count > 0;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            _modoNuevo = true;
            CargarCatalogos();
            grpPedido.Enabled = true;
            btnAnular.Enabled = false;
            txtEstado.Text = "NUEVA PROGRAMACIÓN";
            EvaluarDisponibilidadConstanciaPedido();
            cboPedidoVenta.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cboPedidoVenta.SelectedItem is entPedidoVenta pv))
                {
                    MessageBox.Show("Seleccione un pedido de venta autorizado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!(cboConstancia.SelectedItem is entConstanciaInternamiento ci))
                {
                    MessageBox.Show("No existe constancia de internamiento activa con lote completo en almacén.", "Bloqueo de Envío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!(cboTransportista.SelectedItem is entTransportista tr))
                {
                    MessageBox.Show("Debe seleccionar un transportista activo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!(cboUnidadVehicular.SelectedItem is entUnidadVehicular uv))
                {
                    MessageBox.Show("Debe seleccionar una unidad vehicular perteneciente al transportista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal tarifa;
                if (!UtilidadesUI.IntentarDecimal(txtTarifaFlete.Text, out tarifa) || tarifa <= 0)
                {
                    MessageBox.Show("Ingrese una tarifa de flete aprobada mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTarifaFlete.Focus();
                    return;
                }

                entOrdenEnvio ent = new entOrdenEnvio
                {
                    IdPedidoVenta = pv.IdPedidoVenta,
                    IdConstancia = ci.IdConstancia,
                    IdTransportista = tr.IdTransportista,
                    IdUnidadVehicular = uv.IdUnidadVehicular,
                    TarifaFlete = Math.Round(tarifa, 2),
                    NumeroOrdenEnvio = txtNumeroOrdenEnvio.Text.Trim()
                };

                logOrdenEnvio.Instancia.Registrar(ent, false, pv.VolumenTotalToneladas, uv);
                MessageBox.Show("Orden de envío registrada en estado " + ent.Estado + " (ID: " + ent.IdOrdenEnvio + ").", "Orden de Envío", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarCatalogos();
                ListarOrdenesEnvio();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar orden de envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPostergar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cboPedidoVenta.SelectedItem is entPedidoVenta pv))
                {
                    MessageBox.Show("Seleccione un pedido de venta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entOrdenEnvio ent = new entOrdenEnvio
                {
                    IdPedidoVenta = pv.IdPedidoVenta,
                    NumeroOrdenEnvio = txtNumeroOrdenEnvio.Text.Trim(),
                    MotivoPostergacion = txtMotivoPostergacion.Text.Trim(),
                    TarifaFlete = 0m
                };

                logOrdenEnvio.Instancia.Registrar(ent, true);
                MessageBox.Show("Orden de envío registrada como POSTERGADO (ID: " + ent.IdOrdenEnvio + ").", "Postergación de Envío", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarCatalogos();
                ListarOrdenesEnvio();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar postergación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_ordenSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la orden de envío '" + _ordenSeleccionada.NumeroOrdenEnvio + "'?\nSolo se permite anular antes de emitirse Guía de Remisión.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logOrdenEnvio.Instancia.Anular(_ordenSeleccionada.IdOrdenEnvio);
                    MessageBox.Show("Orden de envío anulada correctamente.", "Orden de Envío", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarCatalogos();
                    ListarOrdenesEnvio();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la orden de envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            ListarOrdenesEnvio();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvOrdenesEnvio_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvOrdenesEnvio.Rows.Count) return;
            if (!(dgvOrdenesEnvio.Rows[e.RowIndex].DataBoundItem is entOrdenEnvio item)) return;

            _modoNuevo = false;
            _ordenSeleccionada = item;
            grpPedido.Enabled = false;
            grpDespacho.Enabled = false;
            grpPostergacion.Enabled = false;
            btnRegistrar.Enabled = false;
            btnPostergar.Enabled = false;

            txtIdOrdenEnvio.Text = item.IdOrdenEnvio.ToString();
            txtNumeroOrdenEnvio.Text = item.NumeroOrdenEnvio;
            txtEstado.Text = item.Estado;
            txtCliente.Text = item.RazonSocialCliente;
            txtSacosPedido.Text = item.CantidadSacos.HasValue ? item.CantidadSacos.Value.ToString() : "0";
            txtVolumenPedido.Clear();
            txtTarifaFlete.Text = item.TarifaFlete.ToString("N2");
            txtMotivoPostergacion.Text = item.MotivoPostergacion;
            lblEstadoConstancia.Text = string.IsNullOrEmpty(item.NumeroConstancia)
                ? "Sin constancia comprometida (" + item.Estado + ")"
                : "Constancia vinculada: " + item.NumeroConstancia;

            btnAnular.Enabled = item.Estado != "ANULADO" && item.Estado != "COMPLETADO";
        }
    }
}
