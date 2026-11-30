using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmFormaPago : Form
    {
        private bool _esEdicion = false;

        public FrmFormaPago()
        {
            InitializeComponent();
        }

        private void FrmFormaPago_Load(object sender, EventArgs e)
        {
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
            txtDescripcion.Clear();
            txtDiasCredito.Clear();
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logFormaPago.Instancia.Listar(incluirInactivos)
                    : logFormaPago.Instancia.Buscar(filtro, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar formas de pago", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdFormaPago"] != null) dgvListado.Columns["IdFormaPago"].HeaderText = "ID";
            if (dgvListado.Columns["Codigo"] != null) dgvListado.Columns["Codigo"].HeaderText = "Código";
            if (dgvListado.Columns["Descripcion"] != null) dgvListado.Columns["Descripcion"].HeaderText = "Descripción";
            if (dgvListado.Columns["DiasCredito"] != null) dgvListado.Columns["DiasCredito"].HeaderText = "Días de Crédito";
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

            entFormaPago item = dgvListado.Rows[rowIndex].DataBoundItem as entFormaPago;
            if (item == null) return;

            txtId.Text = item.IdFormaPago.ToString();
            txtCodigo.Text = item.Codigo;
            txtDescripcion.Text = item.Descripcion;
            txtDiasCredito.Text = item.DiasCredito.ToString();
            chkEstado.Checked = item.Estado;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtDiasCredito.Text = "0";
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
                MessageBox.Show("Seleccione una forma de pago de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                int diasCredito;
                if (!UtilidadesUI.IntentarEntero(txtDiasCredito.Text, out diasCredito))
                {
                    MessageBox.Show("Ingrese un número entero válido para los días de crédito (0 para contado).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiasCredito.Focus();
                    return;
                }

                entFormaPago ent = new entFormaPago
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    DiasCredito = diasCredito,
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID de la forma de pago seleccionada no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdFormaPago = id;
                    logFormaPago.Instancia.Actualizar(ent);
                    MessageBox.Show("Forma de pago actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logFormaPago.Instancia.Insertar(ent);
                    MessageBox.Show("Forma de pago registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione una forma de pago de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar la forma de pago seleccionada?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logFormaPago.Instancia.Inhabilitar(id);
                MessageBox.Show("Forma de pago inhabilitada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
