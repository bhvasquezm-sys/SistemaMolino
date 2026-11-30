using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmOrdenFabricacion : Form
    {
        private List<entPedidoVenta> _pedidosAutorizados = new List<entPedidoVenta>();
        private entOrdenFabricacion _ordenSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmOrdenFabricacion()
        {
            InitializeComponent();
        }

        private void FrmOrdenFabricacion_Load(object sender, EventArgs e)
        {
            CargarPedidosAutorizados();
            ConfigurarEstadoInicial();
            ListarOrdenes();
        }

        private void CargarPedidosAutorizados()
        {
            try
            {
                _pedidosAutorizados = logOrdenFabricacion.Instancia.ListarPedidosAutorizadosSinOrden();
                cboPedidoVenta.DataSource = null;
                cboPedidoVenta.DisplayMember = "DescripcionSelector";
                cboPedidoVenta.ValueMember = "IdPedidoVenta";
                cboPedidoVenta.DataSource = _pedidosAutorizados;

                MostrarDatosPedidoSeleccionado();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar pedidos autorizados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarDatosPedidoSeleccionado()
        {
            if (cboPedidoVenta.SelectedItem is entPedidoVenta pv)
            {
                txtCliente.Text = pv.RazonSocialCliente;
                txtVolumen.Text = pv.VolumenTotalToneladas.ToString("N2");
                txtSacos.Text = pv.CantidadTotalSacos.ToString();
                txtFechaLimite.Text = pv.FechaLimiteEntrega.ToString("dd/MM/yyyy");
                CargarDetallePedido(pv.IdPedidoVenta);
            }
            else
            {
                txtCliente.Clear();
                txtVolumen.Clear();
                txtSacos.Clear();
                txtFechaLimite.Clear();
                dgvDetallePedido.DataSource = null;
            }
        }

        private void CargarDetallePedido(int idPedidoVenta)
        {
            List<entDetallePedidoVenta> det = logOrdenFabricacion.Instancia.ListarDetallePedido(idPedidoVenta);
            dgvDetallePedido.DataSource = null;
            dgvDetallePedido.DataSource = det;

            if (dgvDetallePedido.Columns["IdDetallePV"] != null) dgvDetallePedido.Columns["IdDetallePV"].Visible = false;
            if (dgvDetallePedido.Columns["IdPedidoVenta"] != null) dgvDetallePedido.Columns["IdPedidoVenta"].Visible = false;
            if (dgvDetallePedido.Columns["IdProducto"] != null) dgvDetallePedido.Columns["IdProducto"].Visible = false;

            if (dgvDetallePedido.Columns["CodigoProducto"] != null) dgvDetallePedido.Columns["CodigoProducto"].HeaderText = "Cód.";
            if (dgvDetallePedido.Columns["NombreProducto"] != null) dgvDetallePedido.Columns["NombreProducto"].HeaderText = "Producto Balanceado";
            if (dgvDetallePedido.Columns["EtapaNutricional"] != null) dgvDetallePedido.Columns["EtapaNutricional"].HeaderText = "Etapa";
            if (dgvDetallePedido.Columns["CantidadSacos"] != null) dgvDetallePedido.Columns["CantidadSacos"].HeaderText = "Sacos";
            if (dgvDetallePedido.Columns["PesoSacoKg"] != null) dgvDetallePedido.Columns["PesoSacoKg"].HeaderText = "Kg/Saco";
            if (dgvDetallePedido.Columns["CantidadToneladas"] != null)
            {
                dgvDetallePedido.Columns["CantidadToneladas"].HeaderText = "Vol. (TM)";
                dgvDetallePedido.Columns["CantidadToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetallePedido.Columns["PrecioPorTonelada"] != null) dgvDetallePedido.Columns["PrecioPorTonelada"].Visible = false;
            if (dgvDetallePedido.Columns["Subtotal"] != null) dgvDetallePedido.Columns["Subtotal"].Visible = false;
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _ordenSeleccionada = null;
            grpDatos.Enabled = false;
            btnRegistrar.Enabled = false;
            btnConfirmarRecepcion.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _ordenSeleccionada = null;
            txtIdOrdenFab.Clear();
            txtNumeroOrdenFab.Clear();
            txtEstado.Clear();
            txtFechaConfirmacion.Clear();
            txtObservacion.Clear();
        }

        private void ListarOrdenes()
        {
            try
            {
                List<entOrdenFabricacion> lista = logOrdenFabricacion.Instancia.Listar();
                dgvOrdenes.DataSource = null;
                dgvOrdenes.DataSource = lista;

                if (dgvOrdenes.Columns["IdOrdenFabricacion"] != null) dgvOrdenes.Columns["IdOrdenFabricacion"].Visible = false;
                if (dgvOrdenes.Columns["IdPedidoVenta"] != null) dgvOrdenes.Columns["IdPedidoVenta"].Visible = false;

                if (dgvOrdenes.Columns["NumeroOrdenFab"] != null) dgvOrdenes.Columns["NumeroOrdenFab"].HeaderText = "N° Orden Fab.";
                if (dgvOrdenes.Columns["NumeroPedido"] != null) dgvOrdenes.Columns["NumeroPedido"].HeaderText = "Pedido Venta";
                if (dgvOrdenes.Columns["RazonSocialCliente"] != null) dgvOrdenes.Columns["RazonSocialCliente"].HeaderText = "Cliente";
                if (dgvOrdenes.Columns["Productos"] != null) dgvOrdenes.Columns["Productos"].HeaderText = "Productos";
                if (dgvOrdenes.Columns["FechaEmision"] != null)
                {
                    dgvOrdenes.Columns["FechaEmision"].HeaderText = "Emisión";
                    dgvOrdenes.Columns["FechaEmision"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvOrdenes.Columns["FechaLimiteEntrega"] != null)
                {
                    dgvOrdenes.Columns["FechaLimiteEntrega"].HeaderText = "Límite Entrega";
                    dgvOrdenes.Columns["FechaLimiteEntrega"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvOrdenes.Columns["VolumenRequeridoToneladas"] != null)
                {
                    dgvOrdenes.Columns["VolumenRequeridoToneladas"].HeaderText = "Vol. (TM)";
                    dgvOrdenes.Columns["VolumenRequeridoToneladas"].DefaultCellStyle.Format = "N2";
                }
                if (dgvOrdenes.Columns["CantidadTotalSacos"] != null) dgvOrdenes.Columns["CantidadTotalSacos"].HeaderText = "Sacos";
                if (dgvOrdenes.Columns["FechaConfirmacionProduccion"] != null)
                {
                    dgvOrdenes.Columns["FechaConfirmacionProduccion"].HeaderText = "Confirmación Prod.";
                    dgvOrdenes.Columns["FechaConfirmacionProduccion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvOrdenes.Columns["Observacion"] != null) dgvOrdenes.Columns["Observacion"].HeaderText = "Observación";
                if (dgvOrdenes.Columns["Estado"] != null) dgvOrdenes.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar órdenes de fabricación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarOrdenPorId(int idOrden)
        {
            foreach (DataGridViewRow row in dgvOrdenes.Rows)
            {
                if (row.DataBoundItem is entOrdenFabricacion item && item.IdOrdenFabricacion == idOrden)
                {
                    row.Selected = true;
                    dgvOrdenes.CurrentCell = row.Cells["NumeroOrdenFab"];
                    MostrarOrdenSeleccionada(item);
                    break;
                }
            }
        }

        private void MostrarOrdenSeleccionada(entOrdenFabricacion item)
        {
            _modoNuevo = false;
            _ordenSeleccionada = item;
            grpDatos.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdOrdenFab.Text = item.IdOrdenFabricacion.ToString();
            txtNumeroOrdenFab.Text = item.NumeroOrdenFab;
            txtEstado.Text = item.Estado;
            txtCliente.Text = item.RazonSocialCliente;
            txtVolumen.Text = item.VolumenRequeridoToneladas.ToString("N2");
            txtSacos.Text = item.CantidadTotalSacos.ToString();
            txtFechaLimite.Text = item.FechaLimiteEntrega.ToString("dd/MM/yyyy");
            txtFechaConfirmacion.Text = item.FechaConfirmacionProduccion.HasValue
                ? item.FechaConfirmacionProduccion.Value.ToString("dd/MM/yyyy HH:mm")
                : "Pendiente de confirmación";
            txtObservacion.Text = item.Observacion;

            CargarDetallePedido(item.IdPedidoVenta);

            btnConfirmarRecepcion.Enabled = item.Estado == "PENDIENTE";
            btnAnular.Enabled = item.Estado != "ANULADO" && item.Estado != "COMPLETADO";
        }

        private void cboPedidoVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            MostrarDatosPedidoSeleccionado();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarPedidosAutorizados();
            _modoNuevo = true;
            grpDatos.Enabled = true;
            btnRegistrar.Enabled = _pedidosAutorizados.Count > 0;
            btnConfirmarRecepcion.Enabled = false;
            btnAnular.Enabled = false;
            txtEstado.Text = "PENDIENTE (Nueva)";
            txtFechaConfirmacion.Text = "Pendiente de recepción en planta";
            MostrarDatosPedidoSeleccionado();
            txtObservacion.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboPedidoVenta.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un pedido de venta autorizado (CONFIRMADO) sin orden previa.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entOrdenFabricacion ent = new entOrdenFabricacion
                {
                    IdPedidoVenta = Convert.ToInt32(cboPedidoVenta.SelectedValue),
                    NumeroOrdenFab = txtNumeroOrdenFab.Text.Trim(),
                    Observacion = txtObservacion.Text.Trim()
                };

                logOrdenFabricacion.Instancia.Registrar(ent);
                MessageBox.Show("Orden de Fabricación emitida en estado PENDIENTE (ID: " + ent.IdOrdenFabricacion + "). El Jefe de Producción debe confirmar su recepción.", "Orden de Fabricación", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                CargarPedidosAutorizados();
                ListarOrdenes();
                SeleccionarOrdenPorId(ent.IdOrdenFabricacion);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al generar orden de fabricación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConfirmarRecepcion_Click(object sender, EventArgs e)
        {
            if (_ordenSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Confirma la recepción en planta de la Orden de Fabricación '" + _ordenSeleccionada.NumeroOrdenFab + "'?",
                    "Confirmar Recepción - Jefe de Producción",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    logOrdenFabricacion.Instancia.ConfirmarRecepcion(_ordenSeleccionada.IdOrdenFabricacion);
                    MessageBox.Show("Recepción confirmada. La Orden de Fabricación queda habilitada para solicitar insumos.", "Confirmación de Producción", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int idActual = _ordenSeleccionada.IdOrdenFabricacion;
                    ConfigurarEstadoInicial();
                    ListarOrdenes();
                    SeleccionarOrdenPorId(idActual);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al confirmar recepción", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_ordenSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la orden '" + _ordenSeleccionada.NumeroOrdenFab + "'?\nSolo se permite anular si no tiene Solicitud de Materia Prima activa.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logOrdenFabricacion.Instancia.Anular(_ordenSeleccionada.IdOrdenFabricacion);
                    MessageBox.Show("Orden de fabricación anulada correctamente.", "Orden de Fabricación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarPedidosAutorizados();
                    ListarOrdenes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la orden", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            LimpiarFormulario();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarPedidosAutorizados();
            ListarOrdenes();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvOrdenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvOrdenes.Rows.Count) return;
            if (!(dgvOrdenes.Rows[e.RowIndex].DataBoundItem is entOrdenFabricacion item)) return;

            MostrarOrdenSeleccionada(item);
        }
    }
}
