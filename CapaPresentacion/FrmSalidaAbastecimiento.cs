using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FrmSalidaAbastecimiento : Form
    {
        private List<entSolicitudMateriaPrima> _solicitudesPendientes = new List<entSolicitudMateriaPrima>();
        private entSalidaAbastecimiento _salidaSeleccionada = null;
        private bool _modoNuevo = false;

        public FrmSalidaAbastecimiento()
        {
            InitializeComponent();
        }

        private void FrmSalidaAbastecimiento_Load(object sender, EventArgs e)
        {
            CargarSolicitudesPendientes();
            ConfigurarEstadoInicial();
            ListarSalidas();
        }

        private void CargarSolicitudesPendientes()
        {
            try
            {
                _solicitudesPendientes = logSalidaAbastecimiento.Instancia.ListarSolicitudesPendientes();
                cboSolicitudMP.DataSource = null;
                cboSolicitudMP.DisplayMember = "DescripcionSelector";
                cboSolicitudMP.ValueMember = "IdSolicitudMP";
                cboSolicitudMP.DataSource = _solicitudesPendientes;

                MostrarDatosSolicitudSeleccionada();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar solicitudes pendientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarDatosSolicitudSeleccionada()
        {
            if (cboSolicitudMP.SelectedItem is entSolicitudMateriaPrima sol)
            {
                txtOrdenFabricacion.Text = sol.NumeroOrdenFab;
                txtProducto.Text = sol.NombreProducto;
                txtFormula.Text = sol.NombreFormula;
                txtVolumenObjetivo.Text = sol.VolumenObjetivoToneladas.ToString("N2");
                txtEstadoSolicitud.Text = sol.Estado;

                List<entDetalleSolicitudMateriaPrima> det = logSalidaAbastecimiento.Instancia.ListarDetalleSolicitud(sol.IdSolicitudMP);
                dgvRequerimientos.DataSource = null;
                dgvRequerimientos.DataSource = det;
                ConfigurarColumnasRequerimientos();
                lblEstadoStock.Text = "Stock: pendiente de validar";
            }
            else
            {
                txtOrdenFabricacion.Clear();
                txtProducto.Clear();
                txtFormula.Clear();
                txtVolumenObjetivo.Clear();
                txtEstadoSolicitud.Clear();
                dgvRequerimientos.DataSource = null;
                lblEstadoStock.Text = "No hay solicitudes pendientes";
            }
        }

        private void ConfigurarColumnasRequerimientos()
        {
            if (dgvRequerimientos.Columns["IdDetalleSMP"] != null) dgvRequerimientos.Columns["IdDetalleSMP"].Visible = false;
            if (dgvRequerimientos.Columns["IdSolicitudMP"] != null) dgvRequerimientos.Columns["IdSolicitudMP"].Visible = false;
            if (dgvRequerimientos.Columns["IdMateriaPrima"] != null) dgvRequerimientos.Columns["IdMateriaPrima"].Visible = false;

            if (dgvRequerimientos.Columns["CodigoMateriaPrima"] != null) dgvRequerimientos.Columns["CodigoMateriaPrima"].HeaderText = "Cód.";
            if (dgvRequerimientos.Columns["NombreMateriaPrima"] != null) dgvRequerimientos.Columns["NombreMateriaPrima"].HeaderText = "Materia Prima";
            if (dgvRequerimientos.Columns["UnidadMedida"] != null) dgvRequerimientos.Columns["UnidadMedida"].HeaderText = "UM";
            if (dgvRequerimientos.Columns["PorcentajeFormula"] != null)
            {
                dgvRequerimientos.Columns["PorcentajeFormula"].HeaderText = "% Fórmula";
                dgvRequerimientos.Columns["PorcentajeFormula"].DefaultCellStyle.Format = "N2";
            }
            if (dgvRequerimientos.Columns["CantidadRequeridaToneladas"] != null)
            {
                dgvRequerimientos.Columns["CantidadRequeridaToneladas"].HeaderText = "Req. (TM)";
                dgvRequerimientos.Columns["CantidadRequeridaToneladas"].DefaultCellStyle.Format = "N2";
            }
            if (dgvRequerimientos.Columns["CantidadRequeridaKilogramos"] != null)
            {
                dgvRequerimientos.Columns["CantidadRequeridaKilogramos"].Visible = false;
            }
        }

        private void ConfigurarEstadoInicial()
        {
            _modoNuevo = false;
            _salidaSeleccionada = null;
            grpSolicitud.Enabled = false;
            btnValidarStock.Enabled = false;
            btnRegistrar.Enabled = false;
            btnAnular.Enabled = false;
        }

        private void LimpiarFormulario()
        {
            _salidaSeleccionada = null;
            txtIdSalida.Clear();
            txtNumeroSalida.Clear();
            txtEstadoSalida.Clear();
            txtObservacionAlerta.Clear();
            dgvLotesConsumidos.DataSource = null;
        }

        private void ListarSalidas()
        {
            try
            {
                List<entSalidaAbastecimiento> lista = logSalidaAbastecimiento.Instancia.Listar();
                dgvSalidas.DataSource = null;
                dgvSalidas.DataSource = lista;

                if (dgvSalidas.Columns["IdSalida"] != null) dgvSalidas.Columns["IdSalida"].Visible = false;
                if (dgvSalidas.Columns["IdSolicitudMP"] != null) dgvSalidas.Columns["IdSolicitudMP"].Visible = false;

                if (dgvSalidas.Columns["NumeroSalida"] != null) dgvSalidas.Columns["NumeroSalida"].HeaderText = "N° Salida";
                if (dgvSalidas.Columns["NumeroSolicitud"] != null) dgvSalidas.Columns["NumeroSolicitud"].HeaderText = "N° Solicitud";
                if (dgvSalidas.Columns["NumeroOrdenFab"] != null) dgvSalidas.Columns["NumeroOrdenFab"].HeaderText = "Orden Fab.";
                if (dgvSalidas.Columns["FechaSalida"] != null)
                {
                    dgvSalidas.Columns["FechaSalida"].HeaderText = "Fecha Salida";
                    dgvSalidas.Columns["FechaSalida"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvSalidas.Columns["TotalExtraidoToneladas"] != null)
                {
                    dgvSalidas.Columns["TotalExtraidoToneladas"].HeaderText = "Extraído (TM)";
                    dgvSalidas.Columns["TotalExtraidoToneladas"].DefaultCellStyle.Format = "N2";
                }
                if (dgvSalidas.Columns["ObservacionAlerta"] != null) dgvSalidas.Columns["ObservacionAlerta"].HeaderText = "Alerta";
                if (dgvSalidas.Columns["Estado"] != null) dgvSalidas.Columns["Estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar salidas de abastecimiento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarLotesConsumidos(int idSalida)
        {
            List<entDetalleSalidaAbastecimiento> detalle = logSalidaAbastecimiento.Instancia.ListarDetalle(idSalida);
            dgvLotesConsumidos.DataSource = null;
            dgvLotesConsumidos.DataSource = detalle;

            if (dgvLotesConsumidos.Columns["IdDetalleSalida"] != null) dgvLotesConsumidos.Columns["IdDetalleSalida"].Visible = false;
            if (dgvLotesConsumidos.Columns["IdSalida"] != null) dgvLotesConsumidos.Columns["IdSalida"].Visible = false;
            if (dgvLotesConsumidos.Columns["IdLoteMP"] != null) dgvLotesConsumidos.Columns["IdLoteMP"].Visible = false;
            if (dgvLotesConsumidos.Columns["IdMateriaPrima"] != null) dgvLotesConsumidos.Columns["IdMateriaPrima"].Visible = false;
            if (dgvLotesConsumidos.Columns["IdSilo"] != null) dgvLotesConsumidos.Columns["IdSilo"].Visible = false;
            if (dgvLotesConsumidos.Columns["CodigoMateriaPrima"] != null) dgvLotesConsumidos.Columns["CodigoMateriaPrima"].Visible = false;
            if (dgvLotesConsumidos.Columns["CodigoSilo"] != null) dgvLotesConsumidos.Columns["CodigoSilo"].Visible = false;

            if (dgvLotesConsumidos.Columns["CodigoLoteMP"] != null) dgvLotesConsumidos.Columns["CodigoLoteMP"].HeaderText = "Lote FIFO";
            if (dgvLotesConsumidos.Columns["FechaIngresoLote"] != null)
            {
                dgvLotesConsumidos.Columns["FechaIngresoLote"].HeaderText = "Ingreso Lote";
                dgvLotesConsumidos.Columns["FechaIngresoLote"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvLotesConsumidos.Columns["NombreMateriaPrima"] != null) dgvLotesConsumidos.Columns["NombreMateriaPrima"].HeaderText = "Materia Prima";
            if (dgvLotesConsumidos.Columns["NombreSilo"] != null) dgvLotesConsumidos.Columns["NombreSilo"].HeaderText = "Silo";
            if (dgvLotesConsumidos.Columns["CantidadExtraidaToneladas"] != null)
            {
                dgvLotesConsumidos.Columns["CantidadExtraidaToneladas"].HeaderText = "Extraído (TM)";
                dgvLotesConsumidos.Columns["CantidadExtraidaToneladas"].DefaultCellStyle.Format = "N2";
            }
        }

        private void cboSolicitudMP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_modoNuevo) return;
            MostrarDatosSolicitudSeleccionada();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarSolicitudesPendientes();
            _modoNuevo = true;
            grpSolicitud.Enabled = true;
            btnValidarStock.Enabled = _solicitudesPendientes.Count > 0;
            btnRegistrar.Enabled = _solicitudesPendientes.Count > 0;
            btnAnular.Enabled = false;
            txtEstadoSalida.Text = "NUEVA SALIDA";
            cboSolicitudMP.Focus();
        }

        private void btnValidarStock_Click(object sender, EventArgs e)
        {
            if (cboSolicitudMP.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una solicitud pendiente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idSolicitud = Convert.ToInt32(cboSolicitudMP.SelectedValue);
                string faltante;
                bool suficiente = logSalidaAbastecimiento.Instancia.VerificarDisponibilidadStock(idSolicitud, out faltante);

                if (suficiente)
                {
                    lblEstadoStock.Text = "Stock: DISPONIBLE para atención FIFO";
                    MessageBox.Show("El stock disponible de lotes cubre todos los requerimientos de la solicitud.", "Validación de Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblEstadoStock.Text = "Stock: INSUFICIENTE";
                    MessageBox.Show("Stock insuficiente para atender la solicitud:" + Environment.NewLine + Environment.NewLine + faltante, "Alerta de Stock Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al validar stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cboSolicitudMP.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una solicitud de materia prima pendiente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idSolicitud = Convert.ToInt32(cboSolicitudMP.SelectedValue);
                string faltante;
                bool suficiente = logSalidaAbastecimiento.Instancia.VerificarDisponibilidadStock(idSolicitud, out faltante);

                if (!suficiente)
                {
                    DialogResult respuesta = MessageBox.Show(
                        "No hay stock suficiente para completar esta solicitud:" + Environment.NewLine + Environment.NewLine +
                        faltante + Environment.NewLine + Environment.NewLine +
                        "¿Desea registrar una ALERTA DE FALTA DE STOCK (sin descontar inventario)?",
                        "Stock Insuficiente - Confirmar Alerta",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (respuesta != DialogResult.Yes)
                        return;
                }

                entSalidaAbastecimiento ent = new entSalidaAbastecimiento
                {
                    IdSolicitudMP = idSolicitud,
                    NumeroSalida = txtNumeroSalida.Text.Trim()
                };

                logSalidaAbastecimiento.Instancia.Registrar(ent);

                ConfigurarEstadoInicial();
                CargarSolicitudesPendientes();
                ListarSalidas();
                CargarLotesConsumidos(ent.IdSalida);

                txtIdSalida.Text = ent.IdSalida.ToString();
                txtEstadoSalida.Text = ent.Estado;

                if (ent.Estado == "ALERTA_FALTA_STOCK")
                {
                    MessageBox.Show("Se registró la salida con estado ALERTA_FALTA_STOCK y la solicitud pasó a SIN_STOCK.", "Alerta Registrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Salida de abastecimiento FIFO ejecutada correctamente (ID: " + ent.IdSalida + "). Observe los lotes consumidos en la grilla.", "Abastecimiento FIFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar salida de abastecimiento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (_salidaSeleccionada == null) return;

            try
            {
                if (MessageBox.Show(
                    "¿Está seguro de anular la salida '" + _salidaSeleccionada.NumeroSalida + "'?\nSolo se permite anular si no existe un Lote de Producto registrado con estos insumos.",
                    "Confirmar Anulación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logSalidaAbastecimiento.Instancia.Anular(_salidaSeleccionada.IdSalida);
                    MessageBox.Show("Salida de abastecimiento anulada y saldos FIFO revertidos.", "Salida de Abastecimiento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConfigurarEstadoInicial();
                    LimpiarFormulario();
                    CargarSolicitudesPendientes();
                    ListarSalidas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo anular la salida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            LimpiarFormulario();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarSolicitudesPendientes();
            ListarSalidas();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvSalidas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSalidas.Rows.Count) return;
            if (!(dgvSalidas.Rows[e.RowIndex].DataBoundItem is entSalidaAbastecimiento item)) return;

            _modoNuevo = false;
            _salidaSeleccionada = item;
            grpSolicitud.Enabled = false;
            btnValidarStock.Enabled = false;
            btnRegistrar.Enabled = false;

            txtIdSalida.Text = item.IdSalida.ToString();
            txtNumeroSalida.Text = item.NumeroSalida;
            txtEstadoSalida.Text = item.Estado;
            txtObservacionAlerta.Text = item.ObservacionAlerta;

            try
            {
                List<entDetalleSolicitudMateriaPrima> req = logSalidaAbastecimiento.Instancia.ListarDetalleSolicitud(item.IdSolicitudMP);
                dgvRequerimientos.DataSource = null;
                dgvRequerimientos.DataSource = req;
                ConfigurarColumnasRequerimientos();
                CargarLotesConsumidos(item.IdSalida);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al consultar detalle de salida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnAnular.Enabled = item.Estado != "ANULADO";
        }
    }
}
