using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmFormulaNutricional : Form
    {
        private bool _esEdicion = false;
        private List<entProductoBalanceado> _productosActivos = new List<entProductoBalanceado>();
        private List<entMateriaPrima> _materiasPrimasActivas = new List<entMateriaPrima>();
        private List<entFormulaDetalle> _detalles = new List<entFormulaDetalle>();

        public FrmFormulaNutricional()
        {
            InitializeComponent();
        }

        private void FrmFormulaNutricional_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ConfigurarEstadoInicial();
            Listar();
        }

        private void CargarCombos()
        {
            try
            {
                _productosActivos = logProductoBalanceado.Instancia.Listar(false);
                cboProducto.DataSource = null;
                cboProducto.DisplayMember = "Nombre";
                cboProducto.ValueMember = "IdProducto";
                cboProducto.DataSource = _productosActivos;

                _materiasPrimasActivas = logMateriaPrima.Instancia.Listar(false);
                cboMateriaPrima.DataSource = null;
                cboMateriaPrima.DisplayMember = "Nombre";
                cboMateriaPrima.ValueMember = "IdMateriaPrima";
                cboMateriaPrima.DataSource = _materiasPrimasActivas;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _esEdicion = false;
            grpDatos.Enabled = false;
            HabilitarEdicionDetalle(false);
            btnGuardar.Enabled = false;
            chkEstado.Checked = true;
            chkEstado.Enabled = false;
        }

        private void HabilitarEdicionDetalle(bool habilitar)
        {
            cboMateriaPrima.Enabled = habilitar;
            txtPorcentaje.Enabled = habilitar;
            btnAgregarInsumo.Enabled = habilitar;
            btnQuitarInsumo.Enabled = habilitar;
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtCodigo.Clear();
            txtNombre.Clear();
            if (cboProducto.Items.Count > 0) cboProducto.SelectedIndex = 0;
            txtObservacion.Clear();
            chkEstado.Checked = true;

            if (cboMateriaPrima.Items.Count > 0) cboMateriaPrima.SelectedIndex = 0;
            txtPorcentaje.Clear();
            _detalles = new List<entFormulaDetalle>();
            RefrescarDetalle();
        }

        private void RefrescarDetalle()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = new List<entFormulaDetalle>(_detalles);

            if (dgvDetalle.Columns["IdFormulaDetalle"] != null) dgvDetalle.Columns["IdFormulaDetalle"].Visible = false;
            if (dgvDetalle.Columns["IdFormula"] != null) dgvDetalle.Columns["IdFormula"].Visible = false;
            if (dgvDetalle.Columns["IdMateriaPrima"] != null) dgvDetalle.Columns["IdMateriaPrima"].Visible = false;
            if (dgvDetalle.Columns["Estado"] != null) dgvDetalle.Columns["Estado"].Visible = false;

            if (dgvDetalle.Columns["CodigoMateriaPrima"] != null) dgvDetalle.Columns["CodigoMateriaPrima"].HeaderText = "Código";
            if (dgvDetalle.Columns["NombreMateriaPrima"] != null) dgvDetalle.Columns["NombreMateriaPrima"].HeaderText = "Materia Prima";
            if (dgvDetalle.Columns["UnidadMedida"] != null) dgvDetalle.Columns["UnidadMedida"].HeaderText = "Unidad";
            if (dgvDetalle.Columns["Porcentaje"] != null)
            {
                dgvDetalle.Columns["Porcentaje"].HeaderText = "Porcentaje (%)";
                dgvDetalle.Columns["Porcentaje"].DefaultCellStyle.Format = "N2";
            }

            decimal suma = _detalles.Sum(x => Math.Round(x.Porcentaje, 2));
            lblSumaPorcentaje.Text = "Suma actual: " + suma.ToString("0.00") + " % (Requerido: 100.00 %)";
        }

        private void Listar()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();
                bool incluirInactivos = chkIncluirInactivos.Checked;

                dgvListado.DataSource = string.IsNullOrEmpty(filtro)
                    ? logFormulaNutricional.Instancia.Listar(incluirInactivos)
                    : logFormulaNutricional.Instancia.Buscar(filtro, null, incluirInactivos);

                FormatearGridPrincipal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar fórmulas nutricionales", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGridPrincipal()
        {
            if (dgvListado.Columns["IdFormula"] != null) dgvListado.Columns["IdFormula"].HeaderText = "ID";
            if (dgvListado.Columns["Codigo"] != null) dgvListado.Columns["Codigo"].HeaderText = "Código";
            if (dgvListado.Columns["Nombre"] != null) dgvListado.Columns["Nombre"].HeaderText = "Nombre Fórmula";
            if (dgvListado.Columns["IdProducto"] != null) dgvListado.Columns["IdProducto"].Visible = false;
            if (dgvListado.Columns["CodigoProducto"] != null) dgvListado.Columns["CodigoProducto"].HeaderText = "Cód. Producto";
            if (dgvListado.Columns["NombreProducto"] != null) dgvListado.Columns["NombreProducto"].HeaderText = "Producto Balanceado";
            if (dgvListado.Columns["EtapaNutricional"] != null) dgvListado.Columns["EtapaNutricional"].HeaderText = "Etapa";
            if (dgvListado.Columns["Observacion"] != null) dgvListado.Columns["Observacion"].HeaderText = "Observación";
            if (dgvListado.Columns["SumaPorcentaje"] != null)
            {
                dgvListado.Columns["SumaPorcentaje"].HeaderText = "Suma (%)";
                dgvListado.Columns["SumaPorcentaje"].DefaultCellStyle.Format = "N2";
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

            entFormulaNutricional item = dgvListado.Rows[rowIndex].DataBoundItem as entFormulaNutricional;
            if (item == null) return;

            txtId.Text = item.IdFormula.ToString();
            txtCodigo.Text = item.Codigo;
            txtNombre.Text = item.Nombre;
            if (_productosActivos.Any(p => p.IdProducto == item.IdProducto))
                cboProducto.SelectedValue = item.IdProducto;
            else
                cboProducto.SelectedIndex = -1;

            txtObservacion.Text = item.Observacion;
            chkEstado.Checked = item.Estado;

            _detalles = logFormulaNutricional.Instancia.ListarDetalle(item.IdFormula);
            RefrescarDetalle();
        }

        private void btnAgregarInsumo_Click(object sender, EventArgs e)
        {
            entMateriaPrima mp = cboMateriaPrima.SelectedItem as entMateriaPrima;
            if (mp == null)
            {
                MessageBox.Show("Debe seleccionar una materia prima activa.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal porcentaje;
            if (!UtilidadesUI.IntentarDecimal(txtPorcentaje.Text, out porcentaje))
            {
                MessageBox.Show("Ingrese un porcentaje numérico válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPorcentaje.Focus();
                return;
            }

            porcentaje = Math.Round(porcentaje, 2);
            if (porcentaje <= 0m || porcentaje > 100.00m)
            {
                MessageBox.Show("El porcentaje debe ser mayor a 0.00 % y menor o igual a 100.00 %.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPorcentaje.Focus();
                return;
            }

            if (_detalles.Any(x => x.IdMateriaPrima == mp.IdMateriaPrima))
            {
                MessageBox.Show("La materia prima seleccionada ya fue agregada al detalle de la fórmula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal sumaActual = _detalles.Sum(x => Math.Round(x.Porcentaje, 2));
            if (sumaActual + porcentaje > 100.00m)
            {
                MessageBox.Show("El porcentaje ingresado excede el 100.00 % (Suma proyectada: " + (sumaActual + porcentaje).ToString("0.00") + " %).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPorcentaje.Focus();
                return;
            }

            _detalles.Add(new entFormulaDetalle
            {
                IdMateriaPrima = mp.IdMateriaPrima,
                CodigoMateriaPrima = mp.Codigo,
                NombreMateriaPrima = mp.Nombre,
                UnidadMedida = mp.UnidadMedida,
                Porcentaje = porcentaje,
                Estado = true
            });

            txtPorcentaje.Clear();
            RefrescarDetalle();
            cboMateriaPrima.Focus();
        }

        private void btnQuitarInsumo_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un insumo del detalle para quitarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            entFormulaDetalle sel = dgvDetalle.CurrentRow.DataBoundItem as entFormulaDetalle;
            if (sel == null) return;

            _detalles.RemoveAll(x => x.IdMateriaPrima == sel.IdMateriaPrima);
            RefrescarDetalle();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            CargarCombos();
            LimpiarCampos();
            _esEdicion = false;
            grpDatos.Enabled = true;
            HabilitarEdicionDetalle(true);
            chkEstado.Checked = true;
            chkEstado.Enabled = false;
            btnGuardar.Enabled = true;
            txtCodigo.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            CargarCombos();
            if (dgvListado.CurrentRow != null)
            {
                CargarFilaSeleccionada(dgvListado.CurrentRow.Index);
            }

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione una fórmula nutricional de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _esEdicion = true;
            grpDatos.Enabled = true;
            HabilitarEdicionDetalle(true);
            chkEstado.Enabled = true;
            btnGuardar.Enabled = true;
            txtCodigo.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboProducto.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un producto balanceado activo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboProducto.Focus();
                    return;
                }

                if (_detalles.Count == 0)
                {
                    MessageBox.Show("Debe agregar al menos una materia prima al detalle de la fórmula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal suma = _detalles.Sum(x => Math.Round(x.Porcentaje, 2));
                if (suma != 100.00m)
                {
                    MessageBox.Show("La suma de los porcentajes de la fórmula debe ser exactamente 100.00 % (actual: " + suma.ToString("0.00") + " %).", "Validación de Fórmula", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entFormulaNutricional ent = new entFormulaNutricional
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    IdProducto = Convert.ToInt32(cboProducto.SelectedValue),
                    Observacion = txtObservacion.Text.Trim(),
                    Estado = chkEstado.Checked,
                    Detalles = new List<entFormulaDetalle>(_detalles)
                };

                if (_esEdicion)
                {
                    int id;
                    if (!UtilidadesUI.IntentarEntero(txtId.Text, out id))
                    {
                        MessageBox.Show("El ID de la fórmula seleccionada no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ent.IdFormula = id;
                    logFormulaNutricional.Instancia.Actualizar(ent);
                    MessageBox.Show("Fórmula nutricional actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logFormulaNutricional.Instancia.Insertar(ent);
                    MessageBox.Show("Fórmula nutricional registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione una fórmula nutricional de la lista para inhabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de inhabilitar la fórmula nutricional seleccionada?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logFormulaNutricional.Instancia.Inhabilitar(id);
                MessageBox.Show("Fórmula nutricional inhabilitada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            HabilitarEdicionDetalle(false);
            btnGuardar.Enabled = false;
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarFilaSeleccionada(e.RowIndex);
            grpDatos.Enabled = false;
            HabilitarEdicionDetalle(false);
            btnGuardar.Enabled = false;
        }
    }
}
