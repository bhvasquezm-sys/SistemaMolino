using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmTransportista : Form
    {
        private bool _esEdicion = false;

        public FrmTransportista()
        {
            InitializeComponent();
        }

        private void FrmTransportista_Load(object sender, EventArgs e)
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
            txtRuc.Clear();
            txtRazonSocial.Clear();
            txtLicenciaConducir.Clear();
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
                    ? logTransportista.Instancia.Listar(incluirInactivos)
                    : logTransportista.Instancia.Buscar(filtro, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar transportistas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdTransportista"] != null) dgvListado.Columns["IdTransportista"].HeaderText = "ID";
            if (dgvListado.Columns["Ruc"] != null) dgvListado.Columns["Ruc"].HeaderText = "RUC";
            if (dgvListado.Columns["RazonSocial"] != null) dgvListado.Columns["RazonSocial"].HeaderText = "Razón Social";
            if (dgvListado.Columns["LicenciaConducir"] != null) dgvListado.Columns["LicenciaConducir"].HeaderText = "Licencia Conducir";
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

            entTransportista item = dgvListado.Rows[rowIndex].DataBoundItem as entTransportista;
            if (item == null) return;

            txtId.Text = item.IdTransportista.ToString();
            txtRuc.Text = item.Ruc;
            txtRazonSocial.Text = item.RazonSocial;
            txtLicenciaConducir.Text = item.LicenciaConducir;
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
            txtRuc.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) && dgvListado.CurrentRow != null)
            {
                CargarFilaSeleccionada(dgvListado.CurrentRow.Index);
            }

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione un transportista de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _esEdicion = true;
            grpDatos.Enabled = true;
            chkEstado.Enabled = true;
            btnGuardar.Enabled = true;
            txtRuc.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                entTransportista ent = new entTransportista
                {
                    Ruc = txtRuc.Text.Trim(),
                    RazonSocial = txtRazonSocial.Text.Trim(),
                    LicenciaConducir = txtLicenciaConducir.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID del transportista seleccionado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdTransportista = id;
                    logTransportista.Instancia.Actualizar(ent);
                    MessageBox.Show("Transportista actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logTransportista.Instancia.Insertar(ent);
                    MessageBox.Show("Transportista registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione un transportista de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar el transportista seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logTransportista.Instancia.Inhabilitar(id);
                MessageBox.Show("Transportista inhabilitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
