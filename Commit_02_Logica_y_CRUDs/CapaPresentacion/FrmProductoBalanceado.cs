using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmProductoBalanceado : Form
    {
        private bool _esEdicion = false;

        public FrmProductoBalanceado()
        {
            InitializeComponent();
        }

        private void FrmProductoBalanceado_Load(object sender, EventArgs e)
        {
            if (cboEtapaNutricional.Items.Count > 0)
                cboEtapaNutricional.SelectedIndex = 0;

            ConfigurarEstadoInicial();
            Listar();
        }

        private void ConfigurarEstadoInicial()
        {
            _esEdicion = false;
            grpDatos.Enabled = false;
            btnGuardar.Enabled = false;
            chkEstado.Checked = true;
            chkEstado.Enabled = false;
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtCodigo.Clear();
            txtNombre.Clear();
            if (cboEtapaNutricional.Items.Count > 0) cboEtapaNutricional.SelectedIndex = 0;
            txtPesoSacoKg.Text = "50";
            txtPrecioPorTonelada.Clear();
            txtStockSacos.Text = "0";
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logProductoBalanceado.Instancia.Listar(incluirInactivos)
                    : logProductoBalanceado.Instancia.Buscar(filtro, null, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar productos balanceados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdProducto"] != null) dgvListado.Columns["IdProducto"].HeaderText = "ID";
            if (dgvListado.Columns["Codigo"] != null) dgvListado.Columns["Codigo"].HeaderText = "Código";
            if (dgvListado.Columns["Nombre"] != null) dgvListado.Columns["Nombre"].HeaderText = "Nombre";
            if (dgvListado.Columns["EtapaNutricional"] != null) dgvListado.Columns["EtapaNutricional"].HeaderText = "Etapa";
            if (dgvListado.Columns["PesoSacoKg"] != null) dgvListado.Columns["PesoSacoKg"].HeaderText = "Peso Saco (kg)";
            if (dgvListado.Columns["PrecioPorTonelada"] != null)
            {
                dgvListado.Columns["PrecioPorTonelada"].HeaderText = "Precio / t";
                dgvListado.Columns["PrecioPorTonelada"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["PrecioPorSacoReferencial"] != null)
            {
                dgvListado.Columns["PrecioPorSacoReferencial"].HeaderText = "Precio Ref. Saco";
                dgvListado.Columns["PrecioPorSacoReferencial"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["StockSacos"] != null) dgvListado.Columns["StockSacos"].HeaderText = "Stock Sacos";
            if (dgvListado.Columns["StockToneladasEquivalente"] != null)
            {
                dgvListado.Columns["StockToneladasEquivalente"].HeaderText = "Stock (t)";
                dgvListado.Columns["StockToneladasEquivalente"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["FechaRegistro"] != null)
            {
                dgvListado.Columns["FechaRegistro"].HeaderText = "Fecha Registro";
                dgvListado.Columns["FechaRegistro"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvListado.Columns["Estado"] != null) dgvListado.Columns["Estado"].HeaderText = "Activo";
        }

        private void CargarFilaSeleccionada(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvListado.Rows.Count) return;

            entProductoBalanceado item = dgvListado.Rows[rowIndex].DataBoundItem as entProductoBalanceado;
            if (item == null) return;

            txtId.Text = item.IdProducto.ToString();
            txtCodigo.Text = item.Codigo;
            txtNombre.Text = item.Nombre;
            UtilidadesUI.SeleccionarItemComboTexto(cboEtapaNutricional, item.EtapaNutricional);
            txtPesoSacoKg.Text = item.PesoSacoKg.ToString();
            txtPrecioPorTonelada.Text = item.PrecioPorTonelada.ToString("0.00");
            txtStockSacos.Text = item.StockSacos.ToString();
            chkEstado.Checked = item.Estado;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            _esEdicion = false;
            grpDatos.Enabled = true;
            chkEstado.Checked = true;
            chkEstado.Enabled = false;
            btnGuardar.Enabled = true;
            txtCodigo.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) && dgvListado.CurrentRow != null)
            {
                CargarFilaSeleccionada(dgvListado.CurrentRow.Index);
            }

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione un producto balanceado de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _esEdicion = true;
            grpDatos.Enabled = true;
            chkEstado.Enabled = true;
            btnGuardar.Enabled = true;
            txtCodigo.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int pesoSacoKg;
                if (!UtilidadesUI.IntentarEntero(txtPesoSacoKg.Text, out pesoSacoKg))
                {
                    MessageBox.Show("Ingrese un número entero válido para el Peso por Saco (kg).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPesoSacoKg.Focus();
                    return;
                }

                decimal precioPorTonelada;
                if (!UtilidadesUI.IntentarDecimal(txtPrecioPorTonelada.Text, out precioPorTonelada))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para el Precio por Tonelada.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrecioPorTonelada.Focus();
                    return;
                }

                entProductoBalanceado ent = new entProductoBalanceado
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    EtapaNutricional = cboEtapaNutricional.Text,
                    PesoSacoKg = pesoSacoKg,
                    PrecioPorTonelada = precioPorTonelada,
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID del producto seleccionado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdProducto = id;
                    logProductoBalanceado.Instancia.Actualizar(ent);
                    MessageBox.Show("Producto balanceado actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logProductoBalanceado.Instancia.Insertar(ent);
                    MessageBox.Show("Producto balanceado registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarCampos();
                ConfigurarEstadoInicial();
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInhabilitar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) && dgvListado.CurrentRow != null)
            {
                CargarFilaSeleccionada(dgvListado.CurrentRow.Index);
            }

            int id;
            if (!UtilidadesUI.IntentarEntero(txtId.Text, out id) || id <= 0)
            {
                MessageBox.Show("Seleccione un producto balanceado de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar el producto balanceado seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logProductoBalanceado.Instancia.Inhabilitar(id);
                MessageBox.Show("Producto balanceado inhabilitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ConfigurarEstadoInicial();
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            ConfigurarEstadoInicial();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void chkIncluirInactivos_CheckedChanged(object sender, EventArgs e)
        {
            Listar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarFilaSeleccionada(e.RowIndex);
            grpDatos.Enabled = false;
            btnGuardar.Enabled = false;
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarFilaSeleccionada(e.RowIndex);
            grpDatos.Enabled = false;
            btnGuardar.Enabled = false;
        }
    }
}
