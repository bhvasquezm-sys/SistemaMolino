using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmPedidoVenta : Form
    {
        private List<entCliente> _clientesActivos = new List<entCliente>();
        private List<entProductoBalanceado> _productosActivos = new List<entProductoBalanceado>();
        private List<entDetallePedidoVenta> _detallesActuales = new List<entDetallePedidoVenta>();
        private entPedidoVenta _pedidoSeleccionado = null;
        private bool _modoNuevo = false;

        public FrmPedidoVenta()
        {
            InitializeComponent();
        }

        private void FrmPedidoVenta_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            ConfigurarEstadoInicial();
            ListarPedidos();
        }

        private void CargarCatalogos()
        {
            try
            {
                _clientesActivos = logCliente.Instancia.Listar(false);
                cboCliente.DataSource = null;
                cboCliente.DisplayMember = "RazonSocial";
                cboCliente.ValueMember = "IdCliente";
                cboCliente.DataSource = _clientesActivos;

                _productosActivos = logProductoBalanceado.Instancia.Listar(false);
                cboProducto.DataSource = null;
                cboProducto.DisplayMember = "DescripcionSelector";
                cboProducto.ValueMember = "IdProducto";
                cboProducto.DataSource = _productosActivos;

                dgvPreciosVigentes.DataSource = null;
                dgvPreciosVigentes.DataSource = new List<entProductoBalanceado>(_productosActivos);
                ConfigurarColumnasPrecios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasPrecios()
        {
            if (dgvPreciosVigentes.Columns["IdProducto"] != null) dgvPreciosVigentes.Columns["IdProducto"].Visible = false;
            if (dgvPreciosVigentes.Columns["FechaRegistro"] != null) dgvPreciosVigentes.Columns["FechaRegistro"].Visible = false;
            if (dgvPreciosVigentes.Columns["Estado"] != null) dgvPreciosVigentes.Columns["Estado"].Visible = false;
            if (dgvPreciosVigentes.Columns["StockToneladasEquivalente"] != null) dgvPreciosVigentes.Columns["StockToneladasEquivalente"].Visible = false;

            if (dgvPreciosVigentes.Columns["Codigo"] != null) dgvPreciosVigentes.Columns["Codigo"].HeaderText = "Cód.";
            if (dgvPreciosVigentes.Columns["Nombre"] != null) dgvPreciosVigentes.Columns["Nombre"].HeaderText = "Producto";
            if (dgvPreciosVigentes.Columns["EtapaNutricional"] != null) dgvPreciosVigentes.Columns["EtapaNutricional"].HeaderText = "Etapa";
            if (dgvPreciosVigentes.Columns["PesoSacoKg"] != null) dgvPreciosVigentes.Columns["PesoSacoKg"].HeaderText = "Kg/Saco";
            if (dgvPreciosVigentes.Columns["PrecioPorTonelada"] != null)
            {
                dgvPreciosVigentes.Columns["PrecioPorTonelada"].HeaderText = "S/ x TM";
                dgvPreciosVigentes.Columns["PrecioPorTonelada"].DefaultCellStyle.Format = "N2";
            }
            if (dgvPreciosVigentes.Columns["PrecioPorSacoReferencial"] != null)
            {
                dgvPreciosVigentes.Columns["PrecioPorSacoReferencial"].HeaderText = "S/ x Saco";
                dgvPreciosVigentes.Columns["PrecioPorSacoReferencial"].DefaultCellStyle.Format = "N2";
            }
            if (dgvPreciosVigentes.Columns["StockSacos"] != null) dgvPreciosVigentes.Columns["StockSacos"].HeaderText = "Stock Sacos";
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _pedidoSeleccionado = null;
            grpCabecera.Enabled = false;
            grpDetalle.Enabled = false;
            btnAgregarProducto.Enabled = false;
            btnQuitarProducto.Enabled = false;
            btnRegistrar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _pedidoSeleccionado = null;
            txtIdPedido.Clear();
            txtNumeroPedido.Clear();
            txtEstado.Clear();
            dtpFechaLimite.Value = DateTime.Today.AddDays(3);
            chkPlazoViable.Checked = true;
            txtMotivoRechazo.Clear();
            if (cboCliente.Items.Count > 0) cboCliente.SelectedIndex = 0;
            if (cboProducto.Items.Count > 0) cboProducto.SelectedIndex = 0;
            txtCantidadSacos.Clear();
            _detallesActuales = new List<entDetallePedidoVenta>();
            RefrescarDetalle();
        }

        private void ListarPedidos()
        {
            try
            {
                List<entPedidoVenta> lista = logPedidoVenta.Instancia.Listar();
                dgvPedidos.DataSource = null;
                dgvPedidos.DataSource = lista;

                if (dgvPedidos.Columns["IdPedidoVenta"] != null) dgvPedidos.Columns["IdPedidoVenta"].Visible = false;
                if (dgvPedidos.Columns["IdCliente"] != null) dgvPedidos.Columns["IdCliente"].Visible = false;
                if (dgvPedidos.Columns["DocumentoCliente"] != null) dgvPedidos.Columns["DocumentoCliente"].Visible = false;

                if (dgvPedidos.Columns["NumeroPedido"] != null) dgvPedidos.Columns["NumeroPedido"].HeaderText = "N° Pedido";
                if (dgvPedidos.Columns["RazonSocialCliente"] != null) dgvPedidos.Columns["RazonSocialCliente"].HeaderText = "Cliente";
                if (dgvPedidos.Columns["FechaPedido"] != null)
                {
                    dgvPedidos.Columns["FechaPedido"].HeaderText = "Fecha";
                    dgvPedidos.Columns["FechaPedido"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvPedidos.Columns["FechaLimiteEntrega"] != null)
                {
                    dgvPedidos.Columns["FechaLimiteEntrega"].HeaderText = "Límite Entrega";
                    dgvPedidos.Columns["FechaLimiteEntrega"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvPedidos.Columns["CantidadTotalSacos"] != null) dgvPedidos.Columns["CantidadTotalSacos"].HeaderText = "Sacos";
                if (dgvPedidos.Columns["VolumenTotalToneladas"] != null)
                {
                    dgvPedidos.Columns["VolumenTotalToneladas"].HeaderText = "Vol. (TM)";
                    dgvPedidos.Columns["VolumenTotalToneladas"].DefaultCellStyle.Format = "N2";
                }
                if (dgvPedidos.Columns["ImporteTotal"] != null)
                {
                    dgvPedidos.Columns["ImporteTotal"].HeaderText = "Importe (S/)";
                    dgvPedidos.Columns["ImporteTotal"].DefaultCellStyle.Format = "N2";
                }
                if (dgvPedidos.Columns["MotivoRechazo"] != null) dgvPedidos.Columns["MotivoRechazo"].HeaderText = "Motivo Rechazo";
                if (dgvPedidos.Columns["Estado"] != null) dgvPedidos.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar pedidos de venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDetalle()
        {
            entPedidoVenta temp = new entPedidoVenta { Detalles = _detallesActuales };
            logPedidoVenta.Instancia.CalcularTotales(temp);

            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = new List<entDetallePedidoVenta>(_detallesActuales);

            if (dgvDetalle.Columns["IdDetallePV"] != null) dgvDetalle.Columns["IdDetallePV"].Visible = false;
            if (dgvDetalle.Columns["IdPedidoVenta"] != null) dgvDetalle.Columns["IdPedidoVenta"].Visible = false;
            if (dgvDetalle.Columns["IdProducto"] != null) dgvDetalle.Columns["IdProducto"].Visible = false;

            if (dgvDetalle.Columns["CodigoProducto"] != null) dgvDetalle.Columns["CodigoProducto"].HeaderText = "Cód.";
            if (dgvDetalle.Columns["NombreProducto"] != null) dgvDetalle.Columns["NombreProducto"].HeaderText = "Producto";
            if (dgvDetalle.Columns["EtapaNutricional"] != null) dgvDetalle.Columns["EtapaNutricional"].HeaderText = "Etapa";
            if (dgvDetalle.Columns["CantidadSacos"] != null) dgvDetalle.Columns["CantidadSacos"].HeaderText = "Sacos";
            if (dgvDetalle.Columns["PesoSacoKg"] != null) dgvDetalle.Columns["PesoSacoKg"].HeaderText = "Kg/Saco";
            if (dgvDetalle.Columns["CantidadToneladas"] != null)
            {
                dgvDetalle.Columns["CantidadToneladas"].HeaderText = "Vol. (TM)";
                dgvDetalle.Columns["CantidadToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["PrecioPorTonelada"] != null)
            {
                dgvDetalle.Columns["PrecioPorTonelada"].HeaderText = "Precio/TM";
                dgvDetalle.Columns["PrecioPorTonelada"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["Subtotal"] != null)
            {
                dgvDetalle.Columns["Subtotal"].HeaderText = "Subtotal (S/)";
                dgvDetalle.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
            }

            lblTotales.Text = string.Format(
                "Sacos: {0}  |  Volumen Total: {1:N2} TM (Mín. 1.00 TM)  |  Importe Total: S/ {2:N2}",
                temp.CantidadTotalSacos,
                temp.VolumenTotalToneladas,
                temp.ImporteTotal);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            CargarCatalogos();
            LimpiarFormulario();
            _modoNuevo = true;
            grpCabecera.Enabled = true;
            grpDetalle.Enabled = true;
            btnAgregarProducto.Enabled = true;
            btnQuitarProducto.Enabled = true;
            btnRegistrar.Enabled = true;
            btnAnular.Enabled = false;
            txtEstado.Text = "NUEVO PEDIDO";
            cboCliente.Focus();
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;

            if (!(cboProducto.SelectedItem is entProductoBalanceado prod))
            {
                MessageBox.Show("Seleccione un producto balanceado vigente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sacos;
            if (!UtilidadesUI.IntentarEntero(txtCantidadSacos.Text, out sacos) || sacos <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida de sacos (entero mayor a cero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidadSacos.Focus();
                return;
            }

            if (_detallesActuales.Any(d => d.IdProducto == prod.IdProducto))
            {
                MessageBox.Show("El producto seleccionado ya se encuentra agregado en el detalle.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal toneladas = Math.Round((sacos * prod.PesoSacoKg) / 1000.00m, 2);
            if (toneladas <= 0)
            {
                MessageBox.Show("La cantidad de sacos ingresada equivale a 0.00 toneladas. Incremente los sacos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidadSacos.Focus();
                return;
            }

            _detallesActuales.Add(new entDetallePedidoVenta
            {
                IdProducto = prod.IdProducto,
                CodigoProducto = prod.Codigo,
                NombreProducto = prod.Nombre,
                EtapaNutricional = prod.EtapaNutricional,
                CantidadSacos = sacos,
                PesoSacoKg = prod.PesoSacoKg,
                CantidadToneladas = toneladas,
                PrecioPorTonelada = prod.PrecioPorTonelada,
                Subtotal = Math.Round(toneladas * prod.PrecioPorTonelada, 2)
            });

            txtCantidadSacos.Clear();
            RefrescarDetalle();
            cboProducto.Focus();
        }

        private void btnQuitarProducto_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            if (dgvDetalle.CurrentRow == null || !(dgvDetalle.CurrentRow.DataBoundItem is entDetallePedidoVenta item))
            {
                MessageBox.Show("Seleccione una fila del detalle para quitar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _detallesActuales.RemoveAll(d => d.IdProducto == item.IdProducto);
            RefrescarDetalle();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboCliente.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un cliente activo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entPedidoVenta ent = new entPedidoVenta
                {
                    IdCliente = Convert.ToInt32(cboCliente.SelectedValue),
                    NumeroPedido = txtNumeroPedido.Text.Trim(),
                    FechaLimiteEntrega = dtpFechaLimite.Value,
                    PlazoViable = chkPlazoViable.Checked,
                    MotivoRechazo = txtMotivoRechazo.Text.Trim(),
                    Detalles = new List<entDetallePedidoVenta>(_detallesActuales)
                };

                logPedidoVenta.Instancia.ValidarRegistro(ent);
                string motivosRechazo = logPedidoVenta.Instancia.EvaluarMotivosRechazo(ent);

                if (!string.IsNullOrEmpty(motivosRechazo))
                {
                    DialogResult respuesta = MessageBox.Show(
                        motivosRechazo + Environment.NewLine + Environment.NewLine +
                        "La formalización como CONFIRMADO ha sido bloqueada." + Environment.NewLine +
                        "¿Desea registrar el pedido en estado RECHAZADO dejando constancia del motivo?",
                        "Pedido No Viable - Registrar Rechazo",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (respuesta != DialogResult.Yes)
                        return;

                    if (string.IsNullOrWhiteSpace(ent.MotivoRechazo))
                    {
                        ent.MotivoRechazo = motivosRechazo;
                        txtMotivoRechazo.Text = motivosRechazo;
                    }
                }

                logPedidoVenta.Instancia.Registrar(ent);

                string msg = ent.Estado == "RECHAZADO"
                    ? "Pedido de venta registrado en estado RECHAZADO (ID: " + ent.IdPedidoVenta + ")."
                    : "Pedido de venta CONFIRMADO correctamente (ID: " + ent.IdPedidoVenta + ").";

                MessageBox.Show(msg, "Pedido de Venta", MessageBoxButtons.OK, ent.Estado == "RECHAZADO" ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                ListarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar pedido de venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_pedidoSeleccionado == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular el pedido '" + _pedidoSeleccionado.NumeroPedido + "'?\nSolo se permite anular si no cuenta con una Orden de Fabricación confirmada por Producción.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logPedidoVenta.Instancia.Anular(_pedidoSeleccionado.IdPedidoVenta);
                    MessageBox.Show("Pedido de venta anulado correctamente.", "Pedido de Venta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    ListarPedidos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular el pedido", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            ListarPedidos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPedidos.Rows.Count) return;
            if (!(dgvPedidos.Rows[e.RowIndex].DataBoundItem is entPedidoVenta item)) return;

            _modoNuevo = false;
            _pedidoSeleccionado = item;
            grpCabecera.Enabled = false;
            grpDetalle.Enabled = false;
            btnAgregarProducto.Enabled = false;
            btnQuitarProducto.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdPedido.Text = item.IdPedidoVenta.ToString();
            txtNumeroPedido.Text = item.NumeroPedido;
            txtEstado.Text = item.Estado;
            cboCliente.SelectedValue = _clientesActivos.Any(c => c.IdCliente == item.IdCliente) ? (object)item.IdCliente : null;
            dtpFechaLimite.Value = item.FechaLimiteEntrega;
            chkPlazoViable.Checked = item.Estado != "RECHAZADO";
            txtMotivoRechazo.Text = item.MotivoRechazo;

            try
            {
                _detallesActuales = logPedidoVenta.Instancia.ListarDetalle(item.IdPedidoVenta);
                RefrescarDetalle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar detalle del pedido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnAnular.Enabled = item.Estado != "ANULADO" && item.Estado != "COMPLETADO";
        }
    }
}
