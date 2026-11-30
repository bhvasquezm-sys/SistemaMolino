using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmOrdenCompra : Form
    {
        private List<entProveedor> _proveedores = new List<entProveedor>();
        private List<entFormaPago> _formasPago = new List<entFormaPago>();
        private List<entMateriaPrima> _materiasPrimas = new List<entMateriaPrima>();
        private List<entDetalleOrdenCompra> _detallesActuales = new List<entDetalleOrdenCompra>();
        private entOrdenCompra _ordenSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmOrdenCompra()
        {
            InitializeComponent();
        }

        private void FrmOrdenCompra_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ConfigurarEstadoInicial();
            ConsultarStockBajo(false);
            ListarOrdenes();
        }

        private void CargarCombos()
        {
            try
            {
                _proveedores = logProveedor.Instancia.Listar(false);
                cboProveedor.DataSource = null;
                cboProveedor.DisplayMember = "RazonSocial";
                cboProveedor.ValueMember = "IdProveedor";
                cboProveedor.DataSource = _proveedores;

                _formasPago = logFormaPago.Instancia.Listar(false);
                cboFormaPago.DataSource = null;
                cboFormaPago.DisplayMember = "Descripcion";
                cboFormaPago.ValueMember = "IdFormaPago";
                cboFormaPago.DataSource = _formasPago;

                _materiasPrimas = logMateriaPrima.Instancia.Listar(false);
                cboMateriaPrima.DataSource = null;
                cboMateriaPrima.DisplayMember = "Nombre";
                cboMateriaPrima.ValueMember = "IdMateriaPrima";
                cboMateriaPrima.DataSource = _materiasPrimas;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _ordenSeleccionada = null;
            grpCabecera.Enabled = false;
            grpDetalle.Enabled = false;
            btnAgregarDetalle.Enabled = false;
            btnQuitarDetalle.Enabled = false;
            btnCargarStockBajo.Enabled = false;
            btnRegistrar.Enabled = false;
            btnEnviarProveedor.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _ordenSeleccionada = null;
            txtIdOrden.Clear();
            txtNumeroOrden.Clear();
            txtEstado.Clear();
            txtObservacion.Clear();
            if (cboProveedor.Items.Count > 0) cboProveedor.SelectedIndex = 0;
            if (cboFormaPago.Items.Count > 0) cboFormaPago.SelectedIndex = 0;
            if (cboMateriaPrima.Items.Count > 0) cboMateriaPrima.SelectedIndex = 0;
            txtCantidadToneladas.Clear();
            txtPrecioUnitario.Clear();
            _detallesActuales = new List<entDetalleOrdenCompra>();
            RefrescarDetalle();
        }

        private void ConsultarStockBajo(bool mostrarMensajeSinFaltantes)
        {
            try
            {
                List<entMateriaPrimaStockBajo> lista = logOrdenCompra.Instancia.ListarStockBajo();
                dgvStockBajo.DataSource = null;
                dgvStockBajo.DataSource = lista;

                if (dgvStockBajo.Columns["IdMateriaPrima"] != null) dgvStockBajo.Columns["IdMateriaPrima"].Visible = false;
                if (dgvStockBajo.Columns["Codigo"] != null) dgvStockBajo.Columns["Codigo"].HeaderText = "Cód.";
                if (dgvStockBajo.Columns["Nombre"] != null) dgvStockBajo.Columns["Nombre"].HeaderText = "Materia Prima";
                if (dgvStockBajo.Columns["UnidadMedida"] != null) dgvStockBajo.Columns["UnidadMedida"].HeaderText = "UM";
                if (dgvStockBajo.Columns["StockMinimo"] != null)
                {
                    dgvStockBajo.Columns["StockMinimo"].HeaderText = "Mín.";
                    dgvStockBajo.Columns["StockMinimo"].DefaultCellStyle.Format = "N2";
                }
                if (dgvStockBajo.Columns["StockActual"] != null)
                {
                    dgvStockBajo.Columns["StockActual"].HeaderText = "Actual";
                    dgvStockBajo.Columns["StockActual"].DefaultCellStyle.Format = "N2";
                }
                if (dgvStockBajo.Columns["DeficitToneladas"] != null)
                {
                    dgvStockBajo.Columns["DeficitToneladas"].HeaderText = "Déficit";
                    dgvStockBajo.Columns["DeficitToneladas"].DefaultCellStyle.Format = "N2";
                }

                if (mostrarMensajeSinFaltantes && lista.Count == 0)
                {
                    MessageBox.Show("Todas las materias primas activas superan o igualan su stock mínimo.", "Reposición de Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al consultar stock bajo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListarOrdenes()
        {
            try
            {
                List<entOrdenCompra> lista = logOrdenCompra.Instancia.Listar();
                dgvOrdenesCompra.DataSource = null;
                dgvOrdenesCompra.DataSource = lista;

                if (dgvOrdenesCompra.Columns["IdOrdenCompra"] != null) dgvOrdenesCompra.Columns["IdOrdenCompra"].Visible = false;
                if (dgvOrdenesCompra.Columns["IdProveedor"] != null) dgvOrdenesCompra.Columns["IdProveedor"].Visible = false;
                if (dgvOrdenesCompra.Columns["IdFormaPago"] != null) dgvOrdenesCompra.Columns["IdFormaPago"].Visible = false;
                if (dgvOrdenesCompra.Columns["RucProveedor"] != null) dgvOrdenesCompra.Columns["RucProveedor"].Visible = false;
                if (dgvOrdenesCompra.Columns["FechaEnvio"] != null) dgvOrdenesCompra.Columns["FechaEnvio"].Visible = false;

                if (dgvOrdenesCompra.Columns["NumeroOrden"] != null) dgvOrdenesCompra.Columns["NumeroOrden"].HeaderText = "N° Orden";
                if (dgvOrdenesCompra.Columns["FechaEmision"] != null)
                {
                    dgvOrdenesCompra.Columns["FechaEmision"].HeaderText = "Fecha Emisión";
                    dgvOrdenesCompra.Columns["FechaEmision"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvOrdenesCompra.Columns["RazonSocialProveedor"] != null) dgvOrdenesCompra.Columns["RazonSocialProveedor"].HeaderText = "Proveedor";
                if (dgvOrdenesCompra.Columns["FormaPago"] != null) dgvOrdenesCompra.Columns["FormaPago"].HeaderText = "Forma de Pago";
                if (dgvOrdenesCompra.Columns["ImporteTotal"] != null)
                {
                    dgvOrdenesCompra.Columns["ImporteTotal"].HeaderText = "Total (S/)";
                    dgvOrdenesCompra.Columns["ImporteTotal"].DefaultCellStyle.Format = "N2";
                }
                if (dgvOrdenesCompra.Columns["Observacion"] != null) dgvOrdenesCompra.Columns["Observacion"].HeaderText = "Observación";
                if (dgvOrdenesCompra.Columns["Estado"] != null) dgvOrdenesCompra.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar órdenes de compra", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarDetalle()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = new List<entDetalleOrdenCompra>(_detallesActuales);

            if (dgvDetalle.Columns["IdDetalleOC"] != null) dgvDetalle.Columns["IdDetalleOC"].Visible = false;
            if (dgvDetalle.Columns["IdOrdenCompra"] != null) dgvDetalle.Columns["IdOrdenCompra"].Visible = false;
            if (dgvDetalle.Columns["IdMateriaPrima"] != null) dgvDetalle.Columns["IdMateriaPrima"].Visible = false;

            if (dgvDetalle.Columns["CodigoMateriaPrima"] != null) dgvDetalle.Columns["CodigoMateriaPrima"].HeaderText = "Código";
            if (dgvDetalle.Columns["NombreMateriaPrima"] != null) dgvDetalle.Columns["NombreMateriaPrima"].HeaderText = "Materia Prima";
            if (dgvDetalle.Columns["UnidadMedida"] != null) dgvDetalle.Columns["UnidadMedida"].HeaderText = "UM";
            if (dgvDetalle.Columns["CantidadToneladas"] != null)
            {
                dgvDetalle.Columns["CantidadToneladas"].HeaderText = "Cant. (TM)";
                dgvDetalle.Columns["CantidadToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["CantidadRecibidaToneladas"] != null)
            {
                dgvDetalle.Columns["CantidadRecibidaToneladas"].HeaderText = "Recibido (TM)";
                dgvDetalle.Columns["CantidadRecibidaToneladas"].DefaultCellStyle.Format = "N2";
                dgvDetalle.Columns["CantidadRecibidaToneladas"].Visible = !_modoNuevo;
            }
            if (dgvDetalle.Columns["SaldoPendienteToneladas"] != null)
            {
                dgvDetalle.Columns["SaldoPendienteToneladas"].HeaderText = "Pendiente (TM)";
                dgvDetalle.Columns["SaldoPendienteToneladas"].DefaultCellStyle.Format = "N2";
                dgvDetalle.Columns["SaldoPendienteToneladas"].Visible = !_modoNuevo;
            }
            if (dgvDetalle.Columns["PrecioUnitario"] != null)
            {
                dgvDetalle.Columns["PrecioUnitario"].HeaderText = "Precio Unit.";
                dgvDetalle.Columns["PrecioUnitario"].DefaultCellStyle.Format = "N2";
            }
            if (dgvDetalle.Columns["Subtotal"] != null)
            {
                dgvDetalle.Columns["Subtotal"].HeaderText = "Subtotal";
                dgvDetalle.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
            }

            decimal total = _detallesActuales.Sum(d => d.Subtotal);
            lblImporteTotal.Text = string.Format("Importe Total: S/ {0:N2}", total);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            CargarCombos();
            LimpiarFormulario();
            _modoNuevo = true;
            grpCabecera.Enabled = true;
            grpDetalle.Enabled = true;
            btnAgregarDetalle.Enabled = true;
            btnQuitarDetalle.Enabled = true;
            btnCargarStockBajo.Enabled = true;
            btnRegistrar.Enabled = true;
            btnEnviarProveedor.Enabled = false;
            btnAnular.Enabled = false;
            txtEstado.Text = "PENDIENTE (Nueva)";
            cboProveedor.Focus();
        }

        private void btnConsultarStockBajo_Click(object sender, EventArgs e)
        {
            ConsultarStockBajo(true);
        }

        private void btnCargarStockBajo_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo)
            {
                MessageBox.Show("Presione 'Nuevo' para armar una orden de compra antes de cargar insumos.", "Orden de Compra", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvStockBajo.CurrentRow == null || !(dgvStockBajo.CurrentRow.DataBoundItem is entMateriaPrimaStockBajo seleccionado))
            {
                MessageBox.Show("Seleccione un insumo bajo stock mínimo de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cboMateriaPrima.SelectedValue = seleccionado.IdMateriaPrima;
            txtCantidadToneladas.Text = seleccionado.DeficitToneladas.ToString("0.##");
            txtPrecioUnitario.Focus();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;

            if (!(cboMateriaPrima.SelectedItem is entMateriaPrima mp))
            {
                MessageBox.Show("Seleccione una materia prima válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal cantidad;
            if (!UtilidadesUI.IntentarDecimal(txtCantidadToneladas.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad en toneladas mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidadToneladas.Focus();
                return;
            }

            decimal precio;
            if (!UtilidadesUI.IntentarDecimal(txtPrecioUnitario.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio unitario mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioUnitario.Focus();
                return;
            }

            if (_detallesActuales.Any(d => d.IdMateriaPrima == mp.IdMateriaPrima))
            {
                MessageBox.Show("La materia prima seleccionada ya fue agregada al detalle.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _detallesActuales.Add(new entDetalleOrdenCompra
            {
                IdMateriaPrima = mp.IdMateriaPrima,
                CodigoMateriaPrima = mp.Codigo,
                NombreMateriaPrima = mp.Nombre,
                UnidadMedida = mp.UnidadMedida,
                CantidadToneladas = Math.Round(cantidad, 2),
                PrecioUnitario = Math.Round(precio, 2),
                Subtotal = Math.Round(cantidad * precio, 2)
            });

            txtCantidadToneladas.Clear();
            txtPrecioUnitario.Clear();
            RefrescarDetalle();
            cboMateriaPrima.Focus();
        }

        private void btnQuitarDetalle_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;

            if (dgvDetalle.CurrentRow == null || !(dgvDetalle.CurrentRow.DataBoundItem is entDetalleOrdenCompra item))
            {
                MessageBox.Show("Seleccione una fila del detalle para quitar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _detallesActuales.RemoveAll(d => d.IdMateriaPrima == item.IdMateriaPrima);
            RefrescarDetalle();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboProveedor.SelectedValue == null || cboFormaPago.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un proveedor y una forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entOrdenCompra ent = new entOrdenCompra
                {
                    IdProveedor = Convert.ToInt32(cboProveedor.SelectedValue),
                    IdFormaPago = Convert.ToInt32(cboFormaPago.SelectedValue),
                    NumeroOrden = txtNumeroOrden.Text.Trim(),
                    Observacion = txtObservacion.Text.Trim(),
                    Detalles = new List<entDetalleOrdenCompra>(_detallesActuales)
                };

                logOrdenCompra.Instancia.Registrar(ent);
                MessageBox.Show("Orden de compra registrada correctamente (ID: " + ent.IdOrdenCompra + ").", "Orden de Compra", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ConfigurarEstadoInicial();
                LimpiarFormulario();
                ListarOrdenes();
                ConsultarStockBajo(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar orden de compra", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnviarProveedor_Click(object sender, EventArgs e)
        {
            if (_ordenSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Desea marcar como ENVIADA al proveedor la orden '" + _ordenSeleccionada.NumeroOrden + "'?",
                    "Enviar Orden de Compra",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    logOrdenCompra.Instancia.EnviarProveedor(_ordenSeleccionada.IdOrdenCompra);
                    MessageBox.Show("Orden de compra marcada como ENVIADA al proveedor.", "Orden de Compra", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    ListarOrdenes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al enviar orden", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_ordenSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la orden de compra '" + _ordenSeleccionada.NumeroOrden + "'?\nSolo se permite anular si no posee Notas de Ingreso activas.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logOrdenCompra.Instancia.Anular(_ordenSeleccionada.IdOrdenCompra);
                    MessageBox.Show("Orden de compra anulada correctamente.", "Orden de Compra", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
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
            CargarCombos();
            ConsultarStockBajo(false);
            ListarOrdenes();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvOrdenesCompra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvOrdenesCompra.Rows.Count) return;
            if (!(dgvOrdenesCompra.Rows[e.RowIndex].DataBoundItem is entOrdenCompra item)) return;

            _modoNuevo = false;
            _ordenSeleccionada = item;
            grpCabecera.Enabled = false;
            grpDetalle.Enabled = false;
            btnAgregarDetalle.Enabled = false;
            btnQuitarDetalle.Enabled = false;
            btnCargarStockBajo.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdOrden.Text = item.IdOrdenCompra.ToString();
            txtNumeroOrden.Text = item.NumeroOrden;
            txtEstado.Text = item.Estado;
            cboProveedor.SelectedValue = _proveedores.Any(p => p.IdProveedor == item.IdProveedor) ? (object)item.IdProveedor : null;
            cboFormaPago.SelectedValue = _formasPago.Any(fp => fp.IdFormaPago == item.IdFormaPago) ? (object)item.IdFormaPago : null;
            txtObservacion.Text = item.Observacion;

            try
            {
                _detallesActuales = logOrdenCompra.Instancia.ListarDetalle(item.IdOrdenCompra);
                RefrescarDetalle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar detalle de orden", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnEnviarProveedor.Enabled = item.Estado == "PENDIENTE";
            btnAnular.Enabled = item.Estado != "ANULADO" && item.Estado != "COMPLETADO";
        }
    }
}
