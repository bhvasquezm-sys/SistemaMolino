namespace CapaPresentacion
{
    partial class FrmGuiaRemision
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpEmision = new System.Windows.Forms.GroupBox();
            this.txtPuntoLlegada = new System.Windows.Forms.TextBox();
            this.lblPuntoLlegada = new System.Windows.Forms.Label();
            this.txtPuntoPartida = new System.Windows.Forms.TextBox();
            this.lblPuntoPartida = new System.Windows.Forms.Label();
            this.txtCantidadSacosOrden = new System.Windows.Forms.TextBox();
            this.lblCantidadSacosOrden = new System.Windows.Forms.Label();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.txtTransportista = new System.Windows.Forms.TextBox();
            this.lblTransportista = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.cboOrdenEnvio = new System.Windows.Forms.ComboBox();
            this.lblOrdenEnvio = new System.Windows.Forms.Label();
            this.txtEstadoGuia = new System.Windows.Forms.TextBox();
            this.lblEstadoGuia = new System.Windows.Forms.Label();
            this.txtNumeroGuia = new System.Windows.Forms.TextBox();
            this.lblNumeroGuia = new System.Windows.Forms.Label();
            this.txtIdGuia = new System.Windows.Forms.TextBox();
            this.lblIdGuia = new System.Windows.Forms.Label();
            this.grpControlDespacho = new System.Windows.Forms.GroupBox();
            this.btnRegistrarCargo = new System.Windows.Forms.Button();
            this.txtCodigoCargo = new System.Windows.Forms.TextBox();
            this.lblCodigoCargo = new System.Windows.Forms.Label();
            this.btnAutorizarSalida = new System.Windows.Forms.Button();
            this.txtCantidadFisica = new System.Windows.Forms.TextBox();
            this.lblCantidadFisica = new System.Windows.Forms.Label();
            this.txtSacosEsperados = new System.Windows.Forms.TextBox();
            this.lblSacosEsperados = new System.Windows.Forms.Label();
            this.txtGuiaSeleccionada = new System.Windows.Forms.TextBox();
            this.lblGuiaSeleccionada = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvGuias = new System.Windows.Forms.DataGridView();
            this.grpEmision.SuspendLayout();
            this.grpControlDespacho.SuspendLayout();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuias)).BeginInit();
            this.SuspendLayout();
            // 
            // grpEmision
            // 
            this.grpEmision.Controls.Add(this.txtPuntoLlegada);
            this.grpEmision.Controls.Add(this.lblPuntoLlegada);
            this.grpEmision.Controls.Add(this.txtPuntoPartida);
            this.grpEmision.Controls.Add(this.lblPuntoPartida);
            this.grpEmision.Controls.Add(this.txtCantidadSacosOrden);
            this.grpEmision.Controls.Add(this.lblCantidadSacosOrden);
            this.grpEmision.Controls.Add(this.txtPlaca);
            this.grpEmision.Controls.Add(this.lblPlaca);
            this.grpEmision.Controls.Add(this.txtTransportista);
            this.grpEmision.Controls.Add(this.lblTransportista);
            this.grpEmision.Controls.Add(this.txtCliente);
            this.grpEmision.Controls.Add(this.lblCliente);
            this.grpEmision.Controls.Add(this.cboOrdenEnvio);
            this.grpEmision.Controls.Add(this.lblOrdenEnvio);
            this.grpEmision.Controls.Add(this.txtEstadoGuia);
            this.grpEmision.Controls.Add(this.lblEstadoGuia);
            this.grpEmision.Controls.Add(this.txtNumeroGuia);
            this.grpEmision.Controls.Add(this.lblNumeroGuia);
            this.grpEmision.Controls.Add(this.txtIdGuia);
            this.grpEmision.Controls.Add(this.lblIdGuia);
            this.grpEmision.Location = new System.Drawing.Point(12, 12);
            this.grpEmision.Name = "grpEmision";
            this.grpEmision.Size = new System.Drawing.Size(956, 145);
            this.grpEmision.TabIndex = 0;
            this.grpEmision.TabStop = false;
            this.grpEmision.Text = "Emisión de Guía de Remisión (Orden de Envío Autorizada)";
            // 
            // lblIdGuia
            // 
            this.lblIdGuia.AutoSize = true;
            this.lblIdGuia.Location = new System.Drawing.Point(14, 24);
            this.lblIdGuia.Name = "lblIdGuia";
            this.lblIdGuia.Size = new System.Drawing.Size(21, 13);
            this.lblIdGuia.TabIndex = 0;
            this.lblIdGuia.Text = "ID:";
            // 
            // txtIdGuia
            // 
            this.txtIdGuia.Location = new System.Drawing.Point(41, 21);
            this.txtIdGuia.Name = "txtIdGuia";
            this.txtIdGuia.ReadOnly = true;
            this.txtIdGuia.Size = new System.Drawing.Size(55, 20);
            this.txtIdGuia.TabIndex = 1;
            // 
            // lblNumeroGuia
            // 
            this.lblNumeroGuia.AutoSize = true;
            this.lblNumeroGuia.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroGuia.Name = "lblNumeroGuia";
            this.lblNumeroGuia.Size = new System.Drawing.Size(49, 13);
            this.lblNumeroGuia.TabIndex = 2;
            this.lblNumeroGuia.Text = "N° Guía:";
            // 
            // txtNumeroGuia
            // 
            this.txtNumeroGuia.Location = new System.Drawing.Point(163, 21);
            this.txtNumeroGuia.MaxLength = 25;
            this.txtNumeroGuia.Name = "txtNumeroGuia";
            this.txtNumeroGuia.Size = new System.Drawing.Size(115, 20);
            this.txtNumeroGuia.TabIndex = 3;
            // 
            // lblEstadoGuia
            // 
            this.lblEstadoGuia.AutoSize = true;
            this.lblEstadoGuia.Location = new System.Drawing.Point(290, 24);
            this.lblEstadoGuia.Name = "lblEstadoGuia";
            this.lblEstadoGuia.Size = new System.Drawing.Size(43, 13);
            this.lblEstadoGuia.TabIndex = 4;
            this.lblEstadoGuia.Text = "Estado:";
            // 
            // txtEstadoGuia
            // 
            this.txtEstadoGuia.Location = new System.Drawing.Point(339, 21);
            this.txtEstadoGuia.Name = "txtEstadoGuia";
            this.txtEstadoGuia.ReadOnly = true;
            this.txtEstadoGuia.Size = new System.Drawing.Size(115, 20);
            this.txtEstadoGuia.TabIndex = 5;
            // 
            // lblOrdenEnvio
            // 
            this.lblOrdenEnvio.AutoSize = true;
            this.lblOrdenEnvio.Location = new System.Drawing.Point(466, 24);
            this.lblOrdenEnvio.Name = "lblOrdenEnvio";
            this.lblOrdenEnvio.Size = new System.Drawing.Size(73, 13);
            this.lblOrdenEnvio.TabIndex = 6;
            this.lblOrdenEnvio.Text = "Orden Envío:";
            // 
            // cboOrdenEnvio
            // 
            this.cboOrdenEnvio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrdenEnvio.FormattingEnabled = true;
            this.cboOrdenEnvio.Location = new System.Drawing.Point(545, 21);
            this.cboOrdenEnvio.Name = "cboOrdenEnvio";
            this.cboOrdenEnvio.Size = new System.Drawing.Size(397, 21);
            this.cboOrdenEnvio.TabIndex = 7;
            this.cboOrdenEnvio.SelectedIndexChanged += new System.EventHandler(this.cboOrdenEnvio_SelectedIndexChanged);
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(14, 58);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(42, 13);
            this.lblCliente.TabIndex = 8;
            this.lblCliente.Text = "Cliente:";
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(95, 55);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.ReadOnly = true;
            this.txtCliente.Size = new System.Drawing.Size(260, 20);
            this.txtCliente.TabIndex = 9;
            // 
            // lblTransportista
            // 
            this.lblTransportista.AutoSize = true;
            this.lblTransportista.Location = new System.Drawing.Point(367, 58);
            this.lblTransportista.Name = "lblTransportista";
            this.lblTransportista.Size = new System.Drawing.Size(74, 13);
            this.lblTransportista.TabIndex = 10;
            this.lblTransportista.Text = "Transportista:";
            // 
            // txtTransportista
            // 
            this.txtTransportista.Location = new System.Drawing.Point(447, 55);
            this.txtTransportista.Name = "txtTransportista";
            this.txtTransportista.ReadOnly = true;
            this.txtTransportista.Size = new System.Drawing.Size(220, 20);
            this.txtTransportista.TabIndex = 11;
            // 
            // lblPlaca
            // 
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location = new System.Drawing.Point(679, 58);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(37, 13);
            this.lblPlaca.TabIndex = 12;
            this.lblPlaca.Text = "Placa:";
            // 
            // txtPlaca
            // 
            this.txtPlaca.Location = new System.Drawing.Point(722, 55);
            this.txtPlaca.Name = "txtPlaca";
            this.txtPlaca.ReadOnly = true;
            this.txtPlaca.Size = new System.Drawing.Size(80, 20);
            this.txtPlaca.TabIndex = 13;
            // 
            // lblCantidadSacosOrden
            // 
            this.lblCantidadSacosOrden.AutoSize = true;
            this.lblCantidadSacosOrden.Location = new System.Drawing.Point(814, 58);
            this.lblCantidadSacosOrden.Name = "lblCantidadSacosOrden";
            this.lblCantidadSacosOrden.Size = new System.Drawing.Size(40, 13);
            this.lblCantidadSacosOrden.TabIndex = 14;
            this.lblCantidadSacosOrden.Text = "Sacos:";
            // 
            // txtCantidadSacosOrden
            // 
            this.txtCantidadSacosOrden.Location = new System.Drawing.Point(860, 55);
            this.txtCantidadSacosOrden.Name = "txtCantidadSacosOrden";
            this.txtCantidadSacosOrden.ReadOnly = true;
            this.txtCantidadSacosOrden.Size = new System.Drawing.Size(82, 20);
            this.txtCantidadSacosOrden.TabIndex = 15;
            // 
            // lblPuntoPartida
            // 
            this.lblPuntoPartida.AutoSize = true;
            this.lblPuntoPartida.Location = new System.Drawing.Point(14, 92);
            this.lblPuntoPartida.Name = "lblPuntoPartida";
            this.lblPuntoPartida.Size = new System.Drawing.Size(75, 13);
            this.lblPuntoPartida.TabIndex = 16;
            this.lblPuntoPartida.Text = "Punto Partida:";
            // 
            // txtPuntoPartida
            // 
            this.txtPuntoPartida.Location = new System.Drawing.Point(95, 89);
            this.txtPuntoPartida.MaxLength = 200;
            this.txtPuntoPartida.Name = "txtPuntoPartida";
            this.txtPuntoPartida.Size = new System.Drawing.Size(375, 20);
            this.txtPuntoPartida.TabIndex = 17;
            // 
            // lblPuntoLlegada
            // 
            this.lblPuntoLlegada.AutoSize = true;
            this.lblPuntoLlegada.Location = new System.Drawing.Point(482, 92);
            this.lblPuntoLlegada.Name = "lblPuntoLlegada";
            this.lblPuntoLlegada.Size = new System.Drawing.Size(78, 13);
            this.lblPuntoLlegada.TabIndex = 18;
            this.lblPuntoLlegada.Text = "Punto Llegada:";
            // 
            // txtPuntoLlegada
            // 
            this.txtPuntoLlegada.Location = new System.Drawing.Point(566, 89);
            this.txtPuntoLlegada.MaxLength = 200;
            this.txtPuntoLlegada.Name = "txtPuntoLlegada";
            this.txtPuntoLlegada.Size = new System.Drawing.Size(376, 20);
            this.txtPuntoLlegada.TabIndex = 19;
            // 
            // grpControlDespacho
            // 
            this.grpControlDespacho.Controls.Add(this.btnRegistrarCargo);
            this.grpControlDespacho.Controls.Add(this.txtCodigoCargo);
            this.grpControlDespacho.Controls.Add(this.lblCodigoCargo);
            this.grpControlDespacho.Controls.Add(this.btnAutorizarSalida);
            this.grpControlDespacho.Controls.Add(this.txtCantidadFisica);
            this.grpControlDespacho.Controls.Add(this.lblCantidadFisica);
            this.grpControlDespacho.Controls.Add(this.txtSacosEsperados);
            this.grpControlDespacho.Controls.Add(this.lblSacosEsperados);
            this.grpControlDespacho.Controls.Add(this.txtGuiaSeleccionada);
            this.grpControlDespacho.Controls.Add(this.lblGuiaSeleccionada);
            this.grpControlDespacho.Location = new System.Drawing.Point(12, 163);
            this.grpControlDespacho.Name = "grpControlDespacho";
            this.grpControlDespacho.Size = new System.Drawing.Size(956, 98);
            this.grpControlDespacho.TabIndex = 1;
            this.grpControlDespacho.TabStop = false;
            this.grpControlDespacho.Text = "Validación Obligatoria de Salida Vehicular y Cargo de Entrega";
            // 
            // lblGuiaSeleccionada
            // 
            this.lblGuiaSeleccionada.AutoSize = true;
            this.lblGuiaSeleccionada.Location = new System.Drawing.Point(14, 24);
            this.lblGuiaSeleccionada.Name = "lblGuiaSeleccionada";
            this.lblGuiaSeleccionada.Size = new System.Drawing.Size(99, 13);
            this.lblGuiaSeleccionada.TabIndex = 0;
            this.lblGuiaSeleccionada.Text = "Guía Seleccionada:";
            // 
            // txtGuiaSeleccionada
            // 
            this.txtGuiaSeleccionada.Location = new System.Drawing.Point(119, 21);
            this.txtGuiaSeleccionada.Name = "txtGuiaSeleccionada";
            this.txtGuiaSeleccionada.ReadOnly = true;
            this.txtGuiaSeleccionada.Size = new System.Drawing.Size(210, 20);
            this.txtGuiaSeleccionada.TabIndex = 1;
            // 
            // lblSacosEsperados
            // 
            this.lblSacosEsperados.AutoSize = true;
            this.lblSacosEsperados.Location = new System.Drawing.Point(341, 24);
            this.lblSacosEsperados.Name = "lblSacosEsperados";
            this.lblSacosEsperados.Size = new System.Drawing.Size(65, 13);
            this.lblSacosEsperados.TabIndex = 2;
            this.lblSacosEsperados.Text = "Sacos Guía:";
            // 
            // txtSacosEsperados
            // 
            this.txtSacosEsperados.Location = new System.Drawing.Point(412, 21);
            this.txtSacosEsperados.Name = "txtSacosEsperados";
            this.txtSacosEsperados.ReadOnly = true;
            this.txtSacosEsperados.Size = new System.Drawing.Size(70, 20);
            this.txtSacosEsperados.TabIndex = 3;
            // 
            // lblCantidadFisica
            // 
            this.lblCantidadFisica.AutoSize = true;
            this.lblCantidadFisica.Location = new System.Drawing.Point(494, 24);
            this.lblCantidadFisica.Name = "lblCantidadFisica";
            this.lblCantidadFisica.Size = new System.Drawing.Size(124, 13);
            this.lblCantidadFisica.TabIndex = 4;
            this.lblCantidadFisica.Text = "Cant. Física Validada:";
            // 
            // txtCantidadFisica
            // 
            this.txtCantidadFisica.Location = new System.Drawing.Point(624, 21);
            this.txtCantidadFisica.Name = "txtCantidadFisica";
            this.txtCantidadFisica.Size = new System.Drawing.Size(75, 20);
            this.txtCantidadFisica.TabIndex = 5;
            // 
            // btnAutorizarSalida
            // 
            this.btnAutorizarSalida.Location = new System.Drawing.Point(710, 19);
            this.btnAutorizarSalida.Name = "btnAutorizarSalida";
            this.btnAutorizarSalida.Size = new System.Drawing.Size(232, 24);
            this.btnAutorizarSalida.TabIndex = 6;
            this.btnAutorizarSalida.Text = "Validar Coincidencia y Autorizar Salida";
            this.btnAutorizarSalida.UseVisualStyleBackColor = true;
            this.btnAutorizarSalida.Click += new System.EventHandler(this.btnAutorizarSalida_Click);
            // 
            // lblCodigoCargo
            // 
            this.lblCodigoCargo.AutoSize = true;
            this.lblCodigoCargo.Location = new System.Drawing.Point(14, 58);
            this.lblCodigoCargo.Name = "lblCodigoCargo";
            this.lblCodigoCargo.Size = new System.Drawing.Size(119, 13);
            this.lblCodigoCargo.TabIndex = 7;
            this.lblCodigoCargo.Text = "Código Cargo Entrega:";
            // 
            // txtCodigoCargo
            // 
            this.txtCodigoCargo.Location = new System.Drawing.Point(139, 55);
            this.txtCodigoCargo.MaxLength = 50;
            this.txtCodigoCargo.Name = "txtCodigoCargo";
            this.txtCodigoCargo.Size = new System.Drawing.Size(220, 20);
            this.txtCodigoCargo.TabIndex = 8;
            // 
            // btnRegistrarCargo
            // 
            this.btnRegistrarCargo.Location = new System.Drawing.Point(369, 53);
            this.btnRegistrarCargo.Name = "btnRegistrarCargo";
            this.btnRegistrarCargo.Size = new System.Drawing.Size(185, 24);
            this.btnRegistrarCargo.TabIndex = 9;
            this.btnRegistrarCargo.Text = "Registrar Cargo de Entrega";
            this.btnRegistrarCargo.UseVisualStyleBackColor = true;
            this.btnRegistrarCargo.Click += new System.EventHandler(this.btnRegistrarCargo_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 268);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 26);
            this.btnNuevo.TabIndex = 2;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(108, 268);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(120, 26);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Generar Guía";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(234, 268);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(105, 26);
            this.btnAnular.TabIndex = 4;
            this.btnAnular.Text = "Anular Guía";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(345, 268);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 26);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 268);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 6;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 268);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(92, 26);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // grpListado
            // 
            this.grpListado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpListado.Controls.Add(this.dgvGuias);
            this.grpListado.Location = new System.Drawing.Point(12, 302);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 346);
            this.grpListado.TabIndex = 8;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Listado de Guías de Remisión (clic para validar salida física, registrar cargo o anular)";
            // 
            // dgvGuias
            // 
            this.dgvGuias.AllowUserToAddRows = false;
            this.dgvGuias.AllowUserToDeleteRows = false;
            this.dgvGuias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGuias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGuias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGuias.Location = new System.Drawing.Point(3, 16);
            this.dgvGuias.MultiSelect = false;
            this.dgvGuias.Name = "dgvGuias";
            this.dgvGuias.ReadOnly = true;
            this.dgvGuias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGuias.Size = new System.Drawing.Size(950, 327);
            this.dgvGuias.TabIndex = 0;
            this.dgvGuias.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGuias_CellClick);
            // 
            // FrmGuiaRemision
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 660);
            this.Controls.Add(this.grpListado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAnular);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpControlDespacho);
            this.Controls.Add(this.grpEmision);
            this.Name = "FrmGuiaRemision";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Guías de Remisión y Control de Salida";
            this.Load += new System.EventHandler(this.FrmGuiaRemision_Load);
            this.grpEmision.ResumeLayout(false);
            this.grpEmision.PerformLayout();
            this.grpControlDespacho.ResumeLayout(false);
            this.grpControlDespacho.PerformLayout();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuias)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpEmision;
        private System.Windows.Forms.Label lblIdGuia;
        private System.Windows.Forms.TextBox txtIdGuia;
        private System.Windows.Forms.Label lblNumeroGuia;
        private System.Windows.Forms.TextBox txtNumeroGuia;
        private System.Windows.Forms.Label lblEstadoGuia;
        private System.Windows.Forms.TextBox txtEstadoGuia;
        private System.Windows.Forms.Label lblOrdenEnvio;
        private System.Windows.Forms.ComboBox cboOrdenEnvio;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Label lblTransportista;
        private System.Windows.Forms.TextBox txtTransportista;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label lblCantidadSacosOrden;
        private System.Windows.Forms.TextBox txtCantidadSacosOrden;
        private System.Windows.Forms.Label lblPuntoPartida;
        private System.Windows.Forms.TextBox txtPuntoPartida;
        private System.Windows.Forms.Label lblPuntoLlegada;
        private System.Windows.Forms.TextBox txtPuntoLlegada;
        private System.Windows.Forms.GroupBox grpControlDespacho;
        private System.Windows.Forms.Label lblGuiaSeleccionada;
        private System.Windows.Forms.TextBox txtGuiaSeleccionada;
        private System.Windows.Forms.Label lblSacosEsperados;
        private System.Windows.Forms.TextBox txtSacosEsperados;
        private System.Windows.Forms.Label lblCantidadFisica;
        private System.Windows.Forms.TextBox txtCantidadFisica;
        private System.Windows.Forms.Button btnAutorizarSalida;
        private System.Windows.Forms.Label lblCodigoCargo;
        private System.Windows.Forms.TextBox txtCodigoCargo;
        private System.Windows.Forms.Button btnRegistrarCargo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvGuias;
    }
}
