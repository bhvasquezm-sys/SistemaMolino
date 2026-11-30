using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmUbicacionAlmacen : Form
    {
        private bool _esEdicion = false;

        public FrmUbicacionAlmacen()
        {
            InitializeComponent();
        }

        private void FrmUbicacionAlmacen_Load(object sender, EventArgs e)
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
            txtZona.Clear();
            txtPasillo.Clear();
            txtCapacidadSacos.Clear();
            txtSacosOcupados.Text = "0";
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logUbicacionAlmacen.Instancia.Listar(incluirInactivos)
                    : logUbicacionAlmacen.Instancia.Buscar(filtro, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar ubicaciones de almacén", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdUbicacion"] != null) dgvListado.Columns["IdUbicacion"].HeaderText = "ID";
            if (dgvListado.Columns["Codigo"] != null) dgvListado.Columns["Codigo"].HeaderText = "Código";
            if (dgvListado.Columns["Zona"] != null) dgvListado.Columns["Zona"].HeaderText = "Zona";
            if (dgvListado.Columns["Pasillo"] != null) dgvListado.Columns["Pasillo"].HeaderText = "Pasillo";
            if (dgvListado.Columns["CapacidadSacos"] != null) dgvListado.Columns["CapacidadSacos"].HeaderText = "Capacidad (Sacos)";
            if (dgvListado.Columns["SacosOcupados"] != null) dgvListado.Columns["SacosOcupados"].HeaderText = "Sacos Ocupados";
            if (dgvListado.Columns["SacosDisponibles"] != null) dgvListado.Columns["SacosDisponibles"].HeaderText = "Sacos Disponibles";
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

            entUbicacionAlmacen item = dgvListado.Rows[rowIndex].DataBoundItem as entUbicacionAlmacen;
            if (item == null) return;

            txtId.Text = item.IdUbicacion.ToString();
            txtCodigo.Text = item.Codigo;
            txtZona.Text = item.Zona;
            txtPasillo.Text = item.Pasillo;
            txtCapacidadSacos.Text = item.CapacidadSacos.ToString();
            txtSacosOcupados.Text = item.SacosOcupados.ToString();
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
                MessageBox.Show("Seleccione una ubicación de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                int capacidadSacos;
                if (!UtilidadesUI.IntentarEntero(txtCapacidadSacos.Text, out capacidadSacos))
                {
                    MessageBox.Show("Ingrese un número entero válido para la Capacidad en Sacos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCapacidadSacos.Focus();
                    return;
                }

                entUbicacionAlmacen ent = new entUbicacionAlmacen
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Zona = txtZona.Text.Trim(),
                    Pasillo = txtPasillo.Text.Trim(),
                    CapacidadSacos = capacidadSacos,
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID de la ubicación seleccionada no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdUbicacion = id;
                    logUbicacionAlmacen.Instancia.Actualizar(ent);
                    MessageBox.Show("Ubicación de almacén actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logUbicacionAlmacen.Instancia.Insertar(ent);
                    MessageBox.Show("Ubicación de almacén registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione una ubicación de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar la ubicación seleccionada?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logUbicacionAlmacen.Instancia.Inhabilitar(id);
                MessageBox.Show("Ubicación de almacén inhabilitada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
