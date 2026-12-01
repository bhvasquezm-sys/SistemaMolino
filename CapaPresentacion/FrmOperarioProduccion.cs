using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmOperarioProduccion : Form
    {
        private bool _esEdicion = false;

        public FrmOperarioProduccion()
        {
            InitializeComponent();
        }

        private void FrmOperarioProduccion_Load(object sender, EventArgs e)
        {
            if (cboTurnoHabitual.Items.Count > 0)
                cboTurnoHabitual.SelectedIndex = 0;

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
            txtDni.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            if (cboTurnoHabitual.Items.Count > 0) cboTurnoHabitual.SelectedIndex = 0;
            txtTelefono.Clear();
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logOperarioProduccion.Instancia.Listar(incluirInactivos)
                    : logOperarioProduccion.Instancia.Buscar(filtro, null, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar operarios de producción", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdOperario"] != null) dgvListado.Columns["IdOperario"].HeaderText = "ID";
            if (dgvListado.Columns["Dni"] != null) dgvListado.Columns["Dni"].HeaderText = "DNI";
            if (dgvListado.Columns["Nombres"] != null) dgvListado.Columns["Nombres"].HeaderText = "Nombres";
            if (dgvListado.Columns["Apellidos"] != null) dgvListado.Columns["Apellidos"].HeaderText = "Apellidos";
            if (dgvListado.Columns["NombreCompleto"] != null) dgvListado.Columns["NombreCompleto"].Visible = false;
            if (dgvListado.Columns["TurnoHabitual"] != null) dgvListado.Columns["TurnoHabitual"].HeaderText = "Turno Habitual";
            if (dgvListado.Columns["Telefono"] != null) dgvListado.Columns["Telefono"].HeaderText = "Teléfono";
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

            entOperarioProduccion item = dgvListado.Rows[rowIndex].DataBoundItem as entOperarioProduccion;
            if (item == null) return;

            txtId.Text = item.IdOperario.ToString();
            txtDni.Text = item.Dni;
            txtNombres.Text = item.Nombres;
            txtApellidos.Text = item.Apellidos;
            UtilidadesUI.SeleccionarItemComboTexto(cboTurnoHabitual, item.TurnoHabitual);
            txtTelefono.Text = item.Telefono;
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
            txtDni.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) && dgvListado.CurrentRow != null)
            {
                CargarFilaSeleccionada(dgvListado.CurrentRow.Index);
            }

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione un operario de producción de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _esEdicion = true;
            grpDatos.Enabled = true;
            chkEstado.Enabled = true;
            btnGuardar.Enabled = true;
            txtDni.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                entOperarioProduccion ent = new entOperarioProduccion
                {
                    Dni = txtDni.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    TurnoHabitual = cboTurnoHabitual.Text,
                    Telefono = txtTelefono.Text.Trim(),
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID del operario seleccionado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdOperario = id;
                    logOperarioProduccion.Instancia.Actualizar(ent);
                    MessageBox.Show("Operario de producción actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logOperarioProduccion.Instancia.Insertar(ent);
                    MessageBox.Show("Operario de producción registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione un operario de producción de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar el operario de producción seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logOperarioProduccion.Instancia.Inhabilitar(id);
                MessageBox.Show("Operario de producción inhabilitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
