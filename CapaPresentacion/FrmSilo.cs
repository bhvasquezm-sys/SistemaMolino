using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmSilo : Form
    {
        private bool _esEdicion = false;

        public FrmSilo()
        {
            InitializeComponent();
        }

        private void FrmSilo_Load(object sender, EventArgs e)
        {
            if (cboEstadoOperativo.Items.Count > 0)
                cboEstadoOperativo.SelectedIndex = 0;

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
            txtCapacidadToneladas.Clear();
            txtStockActual.Text = "0.00";
            if (cboEstadoOperativo.Items.Count > 0) cboEstadoOperativo.SelectedIndex = 0;
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logSilo.Instancia.Listar(incluirInactivos)
                    : logSilo.Instancia.Buscar(filtro, null, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar silos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdSilo"] != null) dgvListado.Columns["IdSilo"].HeaderText = "ID";
            if (dgvListado.Columns["Codigo"] != null) dgvListado.Columns["Codigo"].HeaderText = "Código";
            if (dgvListado.Columns["Nombre"] != null) dgvListado.Columns["Nombre"].HeaderText = "Nombre";
            if (dgvListado.Columns["CapacidadToneladas"] != null)
            {
                dgvListado.Columns["CapacidadToneladas"].HeaderText = "Capacidad (t)";
                dgvListado.Columns["CapacidadToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["StockActualToneladas"] != null)
            {
                dgvListado.Columns["StockActualToneladas"].HeaderText = "Stock Actual (t)";
                dgvListado.Columns["StockActualToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["CapacidadDisponibleToneladas"] != null)
            {
                dgvListado.Columns["CapacidadDisponibleToneladas"].HeaderText = "Disponible (t)";
                dgvListado.Columns["CapacidadDisponibleToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvListado.Columns["EstadoOperativo"] != null) dgvListado.Columns["EstadoOperativo"].HeaderText = "Estado Operativo";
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

            entSilo item = dgvListado.Rows[rowIndex].DataBoundItem as entSilo;
            if (item == null) return;

            txtId.Text = item.IdSilo.ToString();
            txtCodigo.Text = item.Codigo;
            txtNombre.Text = item.Nombre;
            txtCapacidadToneladas.Text = item.CapacidadToneladas.ToString("0.00");
            txtStockActual.Text = item.StockActualToneladas.ToString("0.00");
            UtilidadesUI.SeleccionarItemComboTexto(cboEstadoOperativo, item.EstadoOperativo);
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
                MessageBox.Show("Seleccione un silo de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                decimal capacidad;
                if (!UtilidadesUI.IntentarDecimal(txtCapacidadToneladas.Text, out capacidad))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para la Capacidad (t).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCapacidadToneladas.Focus();
                    return;
                }

                entSilo ent = new entSilo
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    CapacidadToneladas = capacidad,
                    EstadoOperativo = cboEstadoOperativo.Text,
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID del silo seleccionado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdSilo = id;
                    logSilo.Instancia.Actualizar(ent);
                    MessageBox.Show("Silo actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logSilo.Instancia.Insertar(ent);
                    MessageBox.Show("Silo registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione un silo de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar el silo seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logSilo.Instancia.Inhabilitar(id);
                MessageBox.Show("Silo inhabilitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
