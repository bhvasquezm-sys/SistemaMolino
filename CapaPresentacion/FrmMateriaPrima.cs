using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmMateriaPrima : Form
    {
        private bool _esEdicion = false;

        public FrmMateriaPrima()
        {
            InitializeComponent();
        }

        private void FrmMateriaPrima_Load(object sender, EventArgs e)
        {
            if (cboUnidadMedida.Items.Count > 0)
                cboUnidadMedida.SelectedIndex = 0;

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
            if (cboUnidadMedida.Items.Count > 0) cboUnidadMedida.SelectedIndex = 0;
            txtStockMinimo.Clear();
            txtStockActual.Text = "0.00";
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logMateriaPrima.Instancia.Listar(incluirInactivos)
                    : logMateriaPrima.Instancia.Buscar(filtro, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar materias primas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdMateriaPrima"] != null) dgvListado.Columns["IdMateriaPrima"].HeaderText = "ID";
            if (dgvListado.Columns["Codigo"] != null) dgvListado.Columns["Codigo"].HeaderText = "Código";
            if (dgvListado.Columns["Nombre"] != null) dgvListado.Columns["Nombre"].HeaderText = "Nombre";
            if (dgvListado.Columns["UnidadMedida"] != null) dgvListado.Columns["UnidadMedida"].HeaderText = "Unidad Medida";
            if (dgvListado.Columns["StockMinimo"] != null)
            {
                dgvListado.Columns["StockMinimo"].HeaderText = "Stock Mínimo";
                dgvListado.Columns["StockMinimo"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["StockActual"] != null)
            {
                dgvListado.Columns["StockActual"].HeaderText = "Stock Actual";
                dgvListado.Columns["StockActual"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["RequiereReposicion"] != null) dgvListado.Columns["RequiereReposicion"].HeaderText = "Requiere Reposición";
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

            entMateriaPrima item = dgvListado.Rows[rowIndex].DataBoundItem as entMateriaPrima;
            if (item == null) return;

            txtId.Text = item.IdMateriaPrima.ToString();
            txtCodigo.Text = item.Codigo;
            txtNombre.Text = item.Nombre;
            UtilidadesUI.SeleccionarItemComboTexto(cboUnidadMedida, item.UnidadMedida);
            txtStockMinimo.Text = item.StockMinimo.ToString("0.00");
            txtStockActual.Text = item.StockActual.ToString("0.00");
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
                MessageBox.Show("Seleccione una materia prima de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                decimal stockMinimo;
                if (!UtilidadesUI.IntentarDecimal(txtStockMinimo.Text, out stockMinimo))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para el Stock Mínimo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStockMinimo.Focus();
                    return;
                }

                entMateriaPrima ent = new entMateriaPrima
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    UnidadMedida = cboUnidadMedida.Text,
                    StockMinimo = stockMinimo,
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID de la materia prima seleccionada no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdMateriaPrima = id;
                    logMateriaPrima.Instancia.Actualizar(ent);
                    MessageBox.Show("Materia prima actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logMateriaPrima.Instancia.Insertar(ent);
                    MessageBox.Show("Materia prima registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione una materia prima de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar la materia prima seleccionada?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logMateriaPrima.Instancia.Inhabilitar(id);
                MessageBox.Show("Materia prima inhabilitada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
