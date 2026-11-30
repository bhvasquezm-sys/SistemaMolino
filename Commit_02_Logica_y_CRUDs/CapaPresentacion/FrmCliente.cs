using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmCliente : Form
    {
        private bool _esEdicion = false;

        public FrmCliente()
        {
            InitializeComponent();
        }

        private void FrmCliente_Load(object sender, EventArgs e)
        {
            if (cboTipoDocumento.Items.Count > 0)
                cboTipoDocumento.SelectedIndex = 0;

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
            if (cboTipoDocumento.Items.Count > 0) cboTipoDocumento.SelectedIndex = 0;
            txtNumeroDocumento.Clear();
            txtRazonSocial.Clear();
            txtDireccionEntrega.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logCliente.Instancia.Listar(incluirInactivos)
                    : logCliente.Instancia.Buscar(filtro, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar clientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdCliente"] != null) dgvListado.Columns["IdCliente"].HeaderText = "ID";
            if (dgvListado.Columns["TipoDocumento"] != null) dgvListado.Columns["TipoDocumento"].HeaderText = "Tipo Doc.";
            if (dgvListado.Columns["NumeroDocumento"] != null) dgvListado.Columns["NumeroDocumento"].HeaderText = "Nro. Documento";
            if (dgvListado.Columns["RazonSocial"] != null) dgvListado.Columns["RazonSocial"].HeaderText = "Razón Social";
            if (dgvListado.Columns["DireccionEntrega"] != null) dgvListado.Columns["DireccionEntrega"].HeaderText = "Dirección de Entrega";
            if (dgvListado.Columns["Telefono"] != null) dgvListado.Columns["Telefono"].HeaderText = "Teléfono";
            if (dgvListado.Columns["Correo"] != null) dgvListado.Columns["Correo"].HeaderText = "Correo";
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

            entCliente item = dgvListado.Rows[rowIndex].DataBoundItem as entCliente;
            if (item == null) return;

            txtId.Text = item.IdCliente.ToString();
            UtilidadesUI.SeleccionarItemComboTexto(cboTipoDocumento, item.TipoDocumento);
            txtNumeroDocumento.Text = item.NumeroDocumento;
            txtRazonSocial.Text = item.RazonSocial;
            txtDireccionEntrega.Text = item.DireccionEntrega;
            txtTelefono.Text = item.Telefono;
            txtCorreo.Text = item.Correo;
            chkEstado.Checked = item.Estado;
        }

        private void cboTipoDocumento_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumeroDocumento.MaxLength = cboTipoDocumento.Text == "DNI" ? 8 : 11;
            if (txtNumeroDocumento.Text.Length > txtNumeroDocumento.MaxLength)
            {
                txtNumeroDocumento.Text = txtNumeroDocumento.Text.Substring(0, txtNumeroDocumento.MaxLength);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            _esEdicion = false;
            grpDatos.Enabled = true;
            chkEstado.Checked = true;
            chkEstado.Enabled = false;
            btnGuardar.Enabled = true;
            txtNumeroDocumento.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) && dgvListado.CurrentRow != null)
            {
                CargarFilaSeleccionada(dgvListado.CurrentRow.Index);
            }

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione un cliente de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _esEdicion = true;
            grpDatos.Enabled = true;
            chkEstado.Enabled = true;
            btnGuardar.Enabled = true;
            txtNumeroDocumento.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                entCliente ent = new entCliente
                {
                    TipoDocumento = cboTipoDocumento.Text,
                    NumeroDocumento = txtNumeroDocumento.Text.Trim(),
                    RazonSocial = txtRazonSocial.Text.Trim(),
                    DireccionEntrega = txtDireccionEntrega.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID del cliente seleccionado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdCliente = id;
                    logCliente.Instancia.Actualizar(ent);
                    MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logCliente.Instancia.Insertar(ent);
                    MessageBox.Show("Cliente registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione un cliente de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar el cliente seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logCliente.Instancia.Inhabilitar(id);
                MessageBox.Show("Cliente inhabilitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
