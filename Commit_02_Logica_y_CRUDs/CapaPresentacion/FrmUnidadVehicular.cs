using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmUnidadVehicular : Form
    {
        private bool _esEdicion = false;
        private List<entTransportista> _transportistasActivos = new List<entTransportista>();

        public FrmUnidadVehicular()
        {
            InitializeComponent();
        }

        private void FrmUnidadVehicular_Load(object sender, EventArgs e)
        {
            CargarTransportistas();
            ConfigurarEstadoInicial();
            Listar();
        }

        private void CargarTransportistas()
        {
            try
            {
                _transportistasActivos = logTransportista.Instancia.Listar(false);
                cboTransportista.DataSource = null;
                cboTransportista.DisplayMember = "RazonSocial";
                cboTransportista.ValueMember = "IdTransportista";
                cboTransportista.DataSource = _transportistasActivos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar transportistas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            if (cboTransportista.Items.Count > 0) cboTransportista.SelectedIndex = 0;
            txtPlaca.Clear();
            txtMarca.Clear();
            txtCapacidadToneladas.Clear();
            chkEstado.Checked = true;
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logUnidadVehicular.Instancia.Listar(incluirInactivos)
                    : logUnidadVehicular.Instancia.Buscar(filtro, null, incluirInactivos);

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar unidades vehiculares", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvListado.Columns["IdUnidadVehicular"] != null) dgvListado.Columns["IdUnidadVehicular"].HeaderText = "ID";
            if (dgvListado.Columns["IdTransportista"] != null) dgvListado.Columns["IdTransportista"].Visible = false;
            if (dgvListado.Columns["RucTransportista"] != null) dgvListado.Columns["RucTransportista"].HeaderText = "RUC Transportista";
            if (dgvListado.Columns["RazonSocialTransportista"] != null) dgvListado.Columns["RazonSocialTransportista"].HeaderText = "Transportista";
            if (dgvListado.Columns["Placa"] != null) dgvListado.Columns["Placa"].HeaderText = "Placa";
            if (dgvListado.Columns["Marca"] != null) dgvListado.Columns["Marca"].HeaderText = "Marca";
            if (dgvListado.Columns["CapacidadToneladas"] != null)
            {
                dgvListado.Columns["CapacidadToneladas"].HeaderText = "Capacidad (t)";
                dgvListado.Columns["CapacidadToneladas"].DefaultCellStyle.Format = "N2";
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

            entUnidadVehicular item = dgvListado.Rows[rowIndex].DataBoundItem as entUnidadVehicular;
            if (item == null) return;

            txtId.Text = item.IdUnidadVehicular.ToString();
            if (_transportistasActivos.Any(t => t.IdTransportista == item.IdTransportista))
                cboTransportista.SelectedValue = item.IdTransportista;
            else
                cboTransportista.SelectedIndex = -1;

            txtPlaca.Text = item.Placa;
            txtMarca.Text = item.Marca;
            txtCapacidadToneladas.Text = item.CapacidadToneladas.ToString("0.00");
            chkEstado.Checked = item.Estado;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            CargarTransportistas();
            LimpiarCampos();
            _esEdicion = false;
            grpDatos.Enabled = true;
            chkEstado.Checked = true;
            chkEstado.Enabled = false;
            btnGuardar.Enabled = true;
            txtPlaca.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            CargarTransportistas();
            if (dgvListado.CurrentRow != null)
            {
                CargarFilaSeleccionada(dgvListado.CurrentRow.Index);
            }

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione una unidad vehicular de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _esEdicion = true;
            grpDatos.Enabled = true;
            chkEstado.Enabled = true;
            btnGuardar.Enabled = true;
            txtPlaca.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboTransportista.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un transportista activo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboTransportista.Focus();
                    return;
                }

                decimal capacidad;
                if (!UtilidadesUI.IntentarDecimal(txtCapacidadToneladas.Text, out capacidad))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para la Capacidad (t).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCapacidadToneladas.Focus();
                    return;
                }

                entUnidadVehicular ent = new entUnidadVehicular
                {
                    IdTransportista = Convert.ToInt32(cboTransportista.SelectedValue),
                    Placa = txtPlaca.Text.Trim(),
                    Marca = txtMarca.Text.Trim(),
                    CapacidadToneladas = capacidad,
                    Estado = chkEstado.Checked
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID de la unidad vehicular seleccionada no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdUnidadVehicular = id;
                    logUnidadVehicular.Instancia.Actualizar(ent);
                    MessageBox.Show("Unidad vehicular actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logUnidadVehicular.Instancia.Insertar(ent);
                    MessageBox.Show("Unidad vehicular registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione una unidad vehicular de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar la unidad vehicular seleccionada?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logUnidadVehicular.Instancia.Inhabilitar(id);
                MessageBox.Show("Unidad vehicular inhabilitada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
