namespace CapaPresentacion
{
    partial class FrmOrdenEnvio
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
            this.grpPedido = new System.Windows.Forms.GroupBox();
            this.lblEstadoConstancia = new System.Windows.Forms.Label();
            this.txtSacosPedido = new System.Windows.Forms.TextBox();
            this.lblSacosPedido = new System.Windows.Forms.Label();
            this.txtVolumenPedido = new System.Windows.Forms.TextBox();
            this.lblVolumenPedido = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.cboPedidoVenta = new System.Windows.Forms.ComboBox();
            this.lblPedidoVenta = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNumeroOrdenEnvio = new System.Windows.Forms.TextBox();
            this.lblNumeroOrdenEnvio = new System.Windows.Forms.Label();
            this.txtIdOrdenEnvio = new System.Windows.Forms.TextBox();
            this.lblIdOrdenEnvio = new System.Windows.Forms.Label();
            this.grpDespacho = new System.Windows.Forms.GroupBox();
            this.txtTarifaFlete = new System.Windows.Forms.TextBox();
            this.lblTarifaFlete = new System.Windows.Forms.Label();
            this.cboUnidadVehicular = new System.Windows.Forms.ComboBox();
            this.lblUnidadVehicular = new System.Windows.Forms.Label();
            this.cboTransportista = new System.Windows.Forms.ComboBox();
            this.lblTransportista = new System.Windows.Forms.Label();
            this.cboConstancia = new System.Windows.Forms.ComboBox();
            this.lblConstancia = new System.Windows.Forms.Label();
            this.grpPostergacion = new System.Windows.Forms.GroupBox();
            this.txtMotivoPostergacion = new System.Windows.Forms.TextBox();
            this.lblMotivoPostergacion = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnPostergar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvOrdenesEnvio = new System.Windows.Forms.DataGridView();
            this.grpPedido.SuspendLayout();
            this.grpDespacho.SuspendLayout();
            this.grpPostergacion.SuspendLayout();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenesEnvio)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPedido
            // 
            this.grpPedido.Controls.Add(this.lblEstadoConstancia);
            this.grpPedido.Controls.Add(this.txtSacosPedido);
            this.grpPedido.Controls.Add(this.lblSacosPedido);
            this.grpPedido.Controls.Add(this.txtVolumenPedido);
            this.grpPedido.Controls.Add(this.lblVolumenPedido);
            this.grpPedido.Controls.Add(this.txtCliente);
            this.grpPedido.Controls.Add(this.lblCliente);
            this.grpPedido.Controls.Add(this.cboPedidoVenta);
            this.grpPedido.Controls.Add(this.lblPedidoVenta);
            this.grpPedido.Controls.Add(this.txtEstado);
            this.grpPedido.Controls.Add(this.lblEstado);
            this.grpPedido.Controls.Add(this.txtNumeroOrdenEnvio);
            this.grpPedido.Controls.Add(this.lblNumeroOrdenEnvio);
            this.grpPedido.Controls.Add(this.txtIdOrdenEnvio);
            this.grpPedido.Controls.Add(this.lblIdOrdenEnvio);
            this.grpPedido.Location = new System.Drawing.Point(12, 12);
            this.grpPedido.Name = "grpPedido";
            this.grpPedido.Size = new System.Drawing.Size(956, 112);
            this.grpPedido.TabIndex = 0;
            this.grpPedido.TabStop = false;
            this.grpPedido.Text = "Verificación de Pedido y Lote Completo en Almacén";
            // 
            // lblIdOrdenEnvio
            // 
            this.lblIdOrdenEnvio.AutoSize = true;
            this.lblIdOrdenEnvio.Location = new System.Drawing.Point(14, 24);
            this.lblIdOrdenEnvio.Name = "lblIdOrdenEnvio";
            this.lblIdOrdenEnvio.Size = new System.Drawing.Size(21, 13);
            this.lblIdOrdenEnvio.TabIndex = 0;
            this.lblIdOrdenEnvio.Text = "ID:";
            // 
            // txtIdOrdenEnvio
            // 
            this.txtIdOrdenEnvio.Location = new System.Drawing.Point(41, 21);
            this.txtIdOrdenEnvio.Name = "txtIdOrdenEnvio";
            this.txtIdOrdenEnvio.ReadOnly = true;
            this.txtIdOrdenEnvio.Size = new System.Drawing.Size(55, 20);
            this.txtIdOrdenEnvio.TabIndex = 1;
            // 
            // lblNumeroOrdenEnvio
            // 
            this.lblNumeroOrdenEnvio.AutoSize = true;
            this.lblNumeroOrdenEnvio.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroOrdenEnvio.Name = "lblNumeroOrdenEnvio";
            this.lblNumeroOrdenEnvio.Size = new System.Drawing.Size(55, 13);
            this.lblNumeroOrdenEnvio.TabIndex = 2;
            this.lblNumeroOrdenEnvio.Text = "N° Orden:";
            // 
            // txtNumeroOrdenEnvio
            // 
            this.txtNumeroOrdenEnvio.Location = new System.Drawing.Point(169, 21);
            this.txtNumeroOrdenEnvio.MaxLength = 25;
            this.txtNumeroOrdenEnvio.Name = "txtNumeroOrdenEnvio";
            this.txtNumeroOrdenEnvio.Size = new System.Drawing.Size(115, 20);
            this.txtNumeroOrdenEnvio.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(296, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(345, 21);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(125, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblPedidoVenta
            // 
            this.lblPedidoVenta.AutoSize = true;
            this.lblPedidoVenta.Location = new System.Drawing.Point(482, 24);
            this.lblPedidoVenta.Name = "lblPedidoVenta";
            this.lblPedidoVenta.Size = new System.Drawing.Size(74, 13);
            this.lblPedidoVenta.TabIndex = 6;
            this.lblPedidoVenta.Text = "Pedido Venta:";
            // 
            // cboPedidoVenta
            // 
            this.cboPedidoVenta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPedidoVenta.FormattingEnabled = true;
            this.cboPedidoVenta.Location = new System.Drawing.Point(562, 21);
            this.cboPedidoVenta.Name = "cboPedidoVenta";
            this.cboPedidoVenta.Size = new System.Drawing.Size(380, 21);
            this.cboPedidoVenta.TabIndex = 7;
            this.cboPedidoVenta.SelectedIndexChanged += new System.EventHandler(this.cboPedidoVenta_SelectedIndexChanged);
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
            this.txtCliente.Location = new System.Drawing.Point(62, 55);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.ReadOnly = true;
            this.txtCliente.Size = new System.Drawing.Size(305, 20);
            this.txtCliente.TabIndex = 9;
            // 
            // lblVolumenPedido
            // 
            this.lblVolumenPedido.AutoSize = true;
            this.lblVolumenPedido.Location = new System.Drawing.Point(379, 58);
            this.lblVolumenPedido.Name = "lblVolumenPedido";
            this.lblVolumenPedido.Size = new System.Drawing.Size(50, 13);
            this.lblVolumenPedido.TabIndex = 10;
            this.lblVolumenPedido.Text = "Vol. (TM):";
            // 
            // txtVolumenPedido
            // 
            this.txtVolumenPedido.Location = new System.Drawing.Point(435, 55);
            this.txtVolumenPedido.Name = "txtVolumenPedido";
            this.txtVolumenPedido.ReadOnly = true;
            this.txtVolumenPedido.Size = new System.Drawing.Size(70, 20);
            this.txtVolumenPedido.TabIndex = 11;
            // 
            // lblSacosPedido
            // 
            this.lblSacosPedido.AutoSize = true;
            this.lblSacosPedido.Location = new System.Drawing.Point(517, 58);
            this.lblSacosPedido.Name = "lblSacosPedido";
            this.lblSacosPedido.Size = new System.Drawing.Size(40, 13);
            this.lblSacosPedido.TabIndex = 12;
            this.lblSacosPedido.Text = "Sacos:";
            // 
            // txtSacosPedido
            // 
            this.txtSacosPedido.Location = new System.Drawing.Point(563, 55);
            this.txtSacosPedido.Name = "txtSacosPedido";
            this.txtSacosPedido.ReadOnly = true;
            this.txtSacosPedido.Size = new System.Drawing.Size(70, 20);
            this.txtSacosPedido.TabIndex = 13;
            // 
            // lblEstadoConstancia
            // 
            this.lblEstadoConstancia.AutoSize = true;
            this.lblEstadoConstancia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoConstancia.Location = new System.Drawing.Point(14, 88);
            this.lblEstadoConstancia.Name = "lblEstadoConstancia";
            this.lblEstadoConstancia.Size = new System.Drawing.Size(356, 13);
            this.lblEstadoConstancia.TabIndex = 14;
            this.lblEstadoConstancia.Text = "Seleccione 'Nuevo' para verificar constancia en almacén.";
            // 
            // grpDespacho
            // 
            this.grpDespacho.Controls.Add(this.txtTarifaFlete);
            this.grpDespacho.Controls.Add(this.lblTarifaFlete);
            this.grpDespacho.Controls.Add(this.cboUnidadVehicular);
            this.grpDespacho.Controls.Add(this.lblUnidadVehicular);
            this.grpDespacho.Controls.Add(this.cboTransportista);
            this.grpDespacho.Controls.Add(this.lblTransportista);
            this.grpDespacho.Controls.Add(this.cboConstancia);
            this.grpDespacho.Controls.Add(this.lblConstancia);
            this.grpDespacho.Location = new System.Drawing.Point(12, 130);
            this.grpDespacho.Name = "grpDespacho";
            this.grpDespacho.Size = new System.Drawing.Size(956, 92);
            this.grpDespacho.TabIndex = 1;
            this.grpDespacho.TabStop = false;
            this.grpDespacho.Text = "Programación Logística (Solo con Constancia de Internamiento Completa)";
            // 
            // lblConstancia
            // 
            this.lblConstancia.AutoSize = true;
            this.lblConstancia.Location = new System.Drawing.Point(14, 24);
            this.lblConstancia.Name = "lblConstancia";
            this.lblConstancia.Size = new System.Drawing.Size(63, 13);
            this.lblConstancia.TabIndex = 0;
            this.lblConstancia.Text = "Constancia:";
            // 
            // cboConstancia
            // 
            this.cboConstancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConstancia.FormattingEnabled = true;
            this.cboConstancia.Location = new System.Drawing.Point(95, 21);
            this.cboConstancia.Name = "cboConstancia";
            this.cboConstancia.Size = new System.Drawing.Size(420, 21);
            this.cboConstancia.TabIndex = 1;
            // 
            // lblTransportista
            // 
            this.lblTransportista.AutoSize = true;
            this.lblTransportista.Location = new System.Drawing.Point(527, 24);
            this.lblTransportista.Name = "lblTransportista";
            this.lblTransportista.Size = new System.Drawing.Size(74, 13);
            this.lblTransportista.TabIndex = 2;
            this.lblTransportista.Text = "Transportista:";
            // 
            // cboTransportista
            // 
            this.cboTransportista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTransportista.FormattingEnabled = true;
            this.cboTransportista.Location = new System.Drawing.Point(607, 21);
            this.cboTransportista.Name = "cboTransportista";
            this.cboTransportista.Size = new System.Drawing.Size(335, 21);
            this.cboTransportista.TabIndex = 3;
            this.cboTransportista.SelectedIndexChanged += new System.EventHandler(this.cboTransportista_SelectedIndexChanged);
            // 
            // lblUnidadVehicular
            // 
            this.lblUnidadVehicular.AutoSize = true;
            this.lblUnidadVehicular.Location = new System.Drawing.Point(14, 58);
            this.lblUnidadVehicular.Name = "lblUnidadVehicular";
            this.lblUnidadVehicular.Size = new System.Drawing.Size(75, 13);
            this.lblUnidadVehicular.TabIndex = 4;
            this.lblUnidadVehicular.Text = "Unidad Vehic.:";
            // 
            // cboUnidadVehicular
            // 
            this.cboUnidadVehicular.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnidadVehicular.FormattingEnabled = true;
            this.cboUnidadVehicular.Location = new System.Drawing.Point(95, 55);
            this.cboUnidadVehicular.Name = "cboUnidadVehicular";
            this.cboUnidadVehicular.Size = new System.Drawing.Size(420, 21);
            this.cboUnidadVehicular.TabIndex = 5;
            // 
            // lblTarifaFlete
            // 
            this.lblTarifaFlete.AutoSize = true;
            this.lblTarifaFlete.Location = new System.Drawing.Point(527, 58);
            this.lblTarifaFlete.Name = "lblTarifaFlete";
            this.lblTarifaFlete.Size = new System.Drawing.Size(87, 13);
            this.lblTarifaFlete.TabIndex = 6;
            this.lblTarifaFlete.Text = "Tarifa Flete (S/):";
            // 
            // txtTarifaFlete
            // 
            this.txtTarifaFlete.Location = new System.Drawing.Point(620, 55);
            this.txtTarifaFlete.Name = "txtTarifaFlete";
            this.txtTarifaFlete.Size = new System.Drawing.Size(120, 20);
            this.txtTarifaFlete.TabIndex = 7;
            // 
            // grpPostergacion
            // 
            this.grpPostergacion.Controls.Add(this.txtMotivoPostergacion);
            this.grpPostergacion.Controls.Add(this.lblMotivoPostergacion);
            this.grpPostergacion.Location = new System.Drawing.Point(12, 228);
            this.grpPostergacion.Name = "grpPostergacion";
            this.grpPostergacion.Size = new System.Drawing.Size(956, 56);
            this.grpPostergacion.TabIndex = 2;
            this.grpPostergacion.TabStop = false;
            this.grpPostergacion.Text = "Registro de Postergación (Cuando NO existe Constancia Completa en Almacén)";
            // 
            // lblMotivoPostergacion
            // 
            this.lblMotivoPostergacion.AutoSize = true;
            this.lblMotivoPostergacion.Location = new System.Drawing.Point(14, 24);
            this.lblMotivoPostergacion.Name = "lblMotivoPostergacion";
            this.lblMotivoPostergacion.Size = new System.Drawing.Size(112, 13);
            this.lblMotivoPostergacion.TabIndex = 0;
            this.lblMotivoPostergacion.Text = "Motivo Postergación:";
            // 
            // txtMotivoPostergacion
            // 
            this.txtMotivoPostergacion.Location = new System.Drawing.Point(132, 21);
            this.txtMotivoPostergacion.MaxLength = 300;
            this.txtMotivoPostergacion.Name = "txtMotivoPostergacion";
            this.txtMotivoPostergacion.Size = new System.Drawing.Size(810, 20);
            this.txtMotivoPostergacion.TabIndex = 1;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 292);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(86, 26);
            this.btnNuevo.TabIndex = 3;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(104, 292);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(155, 26);
            this.btnRegistrar.TabIndex = 4;
            this.btnRegistrar.Text = "Registrar Orden de Envío";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnPostergar
            // 
            this.btnPostergar.Location = new System.Drawing.Point(265, 292);
            this.btnPostergar.Name = "btnPostergar";
            this.btnPostergar.Size = new System.Drawing.Size(150, 26);
            this.btnPostergar.TabIndex = 5;
            this.btnPostergar.Text = "Registrar Postergación";
            this.btnPostergar.UseVisualStyleBackColor = true;
            this.btnPostergar.Click += new System.EventHandler(this.btnPostergar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(421, 292);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(105, 26);
            this.btnAnular.TabIndex = 6;
            this.btnAnular.Text = "Anular Envío";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(532, 292);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(86, 26);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 292);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 8;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 292);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(92, 26);
            this.btnSalir.TabIndex = 9;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // grpListado
            // 
            this.grpListado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpListado.Controls.Add(this.dgvOrdenesEnvio);
            this.grpListado.Location = new System.Drawing.Point(12, 326);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 322);
            this.grpListado.TabIndex = 10;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Órdenes de Envío (Autorizadas / Postergadas / Anuladas)";
            // 
            // dgvOrdenesEnvio
            // 
            this.dgvOrdenesEnvio.AllowUserToAddRows = false;
            this.dgvOrdenesEnvio.AllowUserToDeleteRows = false;
            this.dgvOrdenesEnvio.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrdenesEnvio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrdenesEnvio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrdenesEnvio.Location = new System.Drawing.Point(3, 16);
            this.dgvOrdenesEnvio.MultiSelect = false;
            this.dgvOrdenesEnvio.Name = "dgvOrdenesEnvio";
            this.dgvOrdenesEnvio.ReadOnly = true;
            this.dgvOrdenesEnvio.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrdenesEnvio.Size = new System.Drawing.Size(950, 303);
            this.dgvOrdenesEnvio.TabIndex = 0;
            this.dgvOrdenesEnvio.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrdenesEnvio_CellClick);
            // 
            // FrmOrdenEnvio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 660);
            this.Controls.Add(this.grpListado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAnular);
            this.Controls.Add(this.btnPostergar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpPostergacion);
            this.Controls.Add(this.grpDespacho);
            this.Controls.Add(this.grpPedido);
            this.Name = "FrmOrdenEnvio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Órdenes de Envío y Programación de Transporte";
            this.Load += new System.EventHandler(this.FrmOrdenEnvio_Load);
            this.grpPedido.ResumeLayout(false);
            this.grpPedido.PerformLayout();
            this.grpDespacho.ResumeLayout(false);
            this.grpDespacho.PerformLayout();
            this.grpPostergacion.ResumeLayout(false);
            this.grpPostergacion.PerformLayout();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenesEnvio)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpPedido;
        private System.Windows.Forms.Label lblIdOrdenEnvio;
        private System.Windows.Forms.TextBox txtIdOrdenEnvio;
        private System.Windows.Forms.Label lblNumeroOrdenEnvio;
        private System.Windows.Forms.TextBox txtNumeroOrdenEnvio;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblPedidoVenta;
        private System.Windows.Forms.ComboBox cboPedidoVenta;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Label lblVolumenPedido;
        private System.Windows.Forms.TextBox txtVolumenPedido;
        private System.Windows.Forms.Label lblSacosPedido;
        private System.Windows.Forms.TextBox txtSacosPedido;
        private System.Windows.Forms.Label lblEstadoConstancia;
        private System.Windows.Forms.GroupBox grpDespacho;
        private System.Windows.Forms.Label lblConstancia;
        private System.Windows.Forms.ComboBox cboConstancia;
        private System.Windows.Forms.Label lblTransportista;
        private System.Windows.Forms.ComboBox cboTransportista;
        private System.Windows.Forms.Label lblUnidadVehicular;
        private System.Windows.Forms.ComboBox cboUnidadVehicular;
        private System.Windows.Forms.Label lblTarifaFlete;
        private System.Windows.Forms.TextBox txtTarifaFlete;
        private System.Windows.Forms.GroupBox grpPostergacion;
        private System.Windows.Forms.Label lblMotivoPostergacion;
        private System.Windows.Forms.TextBox txtMotivoPostergacion;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnPostergar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvOrdenesEnvio;
    }
}
