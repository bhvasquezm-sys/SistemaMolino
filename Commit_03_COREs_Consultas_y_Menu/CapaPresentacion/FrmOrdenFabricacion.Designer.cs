namespace CapaPresentacion
{
    partial class FrmOrdenFabricacion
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
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.txtFechaConfirmacion = new System.Windows.Forms.TextBox();
            this.lblFechaConfirmacion = new System.Windows.Forms.Label();
            this.txtFechaLimite = new System.Windows.Forms.TextBox();
            this.lblFechaLimite = new System.Windows.Forms.Label();
            this.txtSacos = new System.Windows.Forms.TextBox();
            this.lblSacos = new System.Windows.Forms.Label();
            this.txtVolumen = new System.Windows.Forms.TextBox();
            this.lblVolumen = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.cboPedidoVenta = new System.Windows.Forms.ComboBox();
            this.lblPedidoVenta = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNumeroOrdenFab = new System.Windows.Forms.TextBox();
            this.lblNumeroOrdenFab = new System.Windows.Forms.Label();
            this.txtIdOrdenFab = new System.Windows.Forms.TextBox();
            this.lblIdOrdenFab = new System.Windows.Forms.Label();
            this.grpDetallePedido = new System.Windows.Forms.GroupBox();
            this.dgvDetallePedido = new System.Windows.Forms.DataGridView();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnConfirmarRecepcion = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvOrdenes = new System.Windows.Forms.DataGridView();
            this.grpDatos.SuspendLayout();
            this.grpDetallePedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallePedido)).BeginInit();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.txtObservacion);
            this.grpDatos.Controls.Add(this.lblObservacion);
            this.grpDatos.Controls.Add(this.txtFechaConfirmacion);
            this.grpDatos.Controls.Add(this.lblFechaConfirmacion);
            this.grpDatos.Controls.Add(this.txtFechaLimite);
            this.grpDatos.Controls.Add(this.lblFechaLimite);
            this.grpDatos.Controls.Add(this.txtSacos);
            this.grpDatos.Controls.Add(this.lblSacos);
            this.grpDatos.Controls.Add(this.txtVolumen);
            this.grpDatos.Controls.Add(this.lblVolumen);
            this.grpDatos.Controls.Add(this.txtCliente);
            this.grpDatos.Controls.Add(this.lblCliente);
            this.grpDatos.Controls.Add(this.cboPedidoVenta);
            this.grpDatos.Controls.Add(this.lblPedidoVenta);
            this.grpDatos.Controls.Add(this.txtEstado);
            this.grpDatos.Controls.Add(this.lblEstado);
            this.grpDatos.Controls.Add(this.txtNumeroOrdenFab);
            this.grpDatos.Controls.Add(this.lblNumeroOrdenFab);
            this.grpDatos.Controls.Add(this.txtIdOrdenFab);
            this.grpDatos.Controls.Add(this.lblIdOrdenFab);
            this.grpDatos.Location = new System.Drawing.Point(12, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(956, 150);
            this.grpDatos.TabIndex = 0;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos de Orden de Fabricación (Emisión Ventas / Confirmación Producción)";
            // 
            // lblIdOrdenFab
            // 
            this.lblIdOrdenFab.AutoSize = true;
            this.lblIdOrdenFab.Location = new System.Drawing.Point(14, 24);
            this.lblIdOrdenFab.Name = "lblIdOrdenFab";
            this.lblIdOrdenFab.Size = new System.Drawing.Size(21, 13);
            this.lblIdOrdenFab.TabIndex = 0;
            this.lblIdOrdenFab.Text = "ID:";
            // 
            // txtIdOrdenFab
            // 
            this.txtIdOrdenFab.Location = new System.Drawing.Point(41, 21);
            this.txtIdOrdenFab.Name = "txtIdOrdenFab";
            this.txtIdOrdenFab.ReadOnly = true;
            this.txtIdOrdenFab.Size = new System.Drawing.Size(55, 20);
            this.txtIdOrdenFab.TabIndex = 1;
            // 
            // lblNumeroOrdenFab
            // 
            this.lblNumeroOrdenFab.AutoSize = true;
            this.lblNumeroOrdenFab.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroOrdenFab.Name = "lblNumeroOrdenFab";
            this.lblNumeroOrdenFab.Size = new System.Drawing.Size(49, 13);
            this.lblNumeroOrdenFab.TabIndex = 2;
            this.lblNumeroOrdenFab.Text = "N° Orden:";
            // 
            // txtNumeroOrdenFab
            // 
            this.txtNumeroOrdenFab.Location = new System.Drawing.Point(163, 21);
            this.txtNumeroOrdenFab.MaxLength = 25;
            this.txtNumeroOrdenFab.Name = "txtNumeroOrdenFab";
            this.txtNumeroOrdenFab.Size = new System.Drawing.Size(115, 20);
            this.txtNumeroOrdenFab.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(290, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(339, 21);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(120, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblPedidoVenta
            // 
            this.lblPedidoVenta.AutoSize = true;
            this.lblPedidoVenta.Location = new System.Drawing.Point(471, 24);
            this.lblPedidoVenta.Name = "lblPedidoVenta";
            this.lblPedidoVenta.Size = new System.Drawing.Size(74, 13);
            this.lblPedidoVenta.TabIndex = 6;
            this.lblPedidoVenta.Text = "Pedido Venta:";
            // 
            // cboPedidoVenta
            // 
            this.cboPedidoVenta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPedidoVenta.FormattingEnabled = true;
            this.cboPedidoVenta.Location = new System.Drawing.Point(551, 21);
            this.cboPedidoVenta.Name = "cboPedidoVenta";
            this.cboPedidoVenta.Size = new System.Drawing.Size(391, 21);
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
            this.txtCliente.Location = new System.Drawing.Point(95, 55);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.ReadOnly = true;
            this.txtCliente.Size = new System.Drawing.Size(270, 20);
            this.txtCliente.TabIndex = 9;
            // 
            // lblVolumen
            // 
            this.lblVolumen.AutoSize = true;
            this.lblVolumen.Location = new System.Drawing.Point(377, 58);
            this.lblVolumen.Name = "lblVolumen";
            this.lblVolumen.Size = new System.Drawing.Size(50, 13);
            this.lblVolumen.TabIndex = 10;
            this.lblVolumen.Text = "Vol. (TM):";
            // 
            // txtVolumen
            // 
            this.txtVolumen.Location = new System.Drawing.Point(433, 55);
            this.txtVolumen.Name = "txtVolumen";
            this.txtVolumen.ReadOnly = true;
            this.txtVolumen.Size = new System.Drawing.Size(70, 20);
            this.txtVolumen.TabIndex = 11;
            // 
            // lblSacos
            // 
            this.lblSacos.AutoSize = true;
            this.lblSacos.Location = new System.Drawing.Point(515, 58);
            this.lblSacos.Name = "lblSacos";
            this.lblSacos.Size = new System.Drawing.Size(40, 13);
            this.lblSacos.TabIndex = 12;
            this.lblSacos.Text = "Sacos:";
            // 
            // txtSacos
            // 
            this.txtSacos.Location = new System.Drawing.Point(561, 55);
            this.txtSacos.Name = "txtSacos";
            this.txtSacos.ReadOnly = true;
            this.txtSacos.Size = new System.Drawing.Size(70, 20);
            this.txtSacos.TabIndex = 13;
            // 
            // lblFechaLimite
            // 
            this.lblFechaLimite.AutoSize = true;
            this.lblFechaLimite.Location = new System.Drawing.Point(643, 58);
            this.lblFechaLimite.Name = "lblFechaLimite";
            this.lblFechaLimite.Size = new System.Drawing.Size(80, 13);
            this.lblFechaLimite.TabIndex = 14;
            this.lblFechaLimite.Text = "Límite Entrega:";
            // 
            // txtFechaLimite
            // 
            this.txtFechaLimite.Location = new System.Drawing.Point(729, 55);
            this.txtFechaLimite.Name = "txtFechaLimite";
            this.txtFechaLimite.ReadOnly = true;
            this.txtFechaLimite.Size = new System.Drawing.Size(90, 20);
            this.txtFechaLimite.TabIndex = 15;
            // 
            // lblFechaConfirmacion
            // 
            this.lblFechaConfirmacion.AutoSize = true;
            this.lblFechaConfirmacion.Location = new System.Drawing.Point(14, 92);
            this.lblFechaConfirmacion.Name = "lblFechaConfirmacion";
            this.lblFechaConfirmacion.Size = new System.Drawing.Size(102, 13);
            this.lblFechaConfirmacion.TabIndex = 16;
            this.lblFechaConfirmacion.Text = "Confirmación Prod.:";
            // 
            // txtFechaConfirmacion
            // 
            this.txtFechaConfirmacion.Location = new System.Drawing.Point(122, 89);
            this.txtFechaConfirmacion.Name = "txtFechaConfirmacion";
            this.txtFechaConfirmacion.ReadOnly = true;
            this.txtFechaConfirmacion.Size = new System.Drawing.Size(185, 20);
            this.txtFechaConfirmacion.TabIndex = 17;
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.Location = new System.Drawing.Point(320, 92);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Size = new System.Drawing.Size(70, 13);
            this.lblObservacion.TabIndex = 18;
            this.lblObservacion.Text = "Observación:";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new System.Drawing.Point(396, 89);
            this.txtObservacion.MaxLength = 250;
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(546, 20);
            this.txtObservacion.TabIndex = 19;
            // 
            // grpDetallePedido
            // 
            this.grpDetallePedido.Controls.Add(this.dgvDetallePedido);
            this.grpDetallePedido.Location = new System.Drawing.Point(12, 168);
            this.grpDetallePedido.Name = "grpDetallePedido";
            this.grpDetallePedido.Size = new System.Drawing.Size(956, 150);
            this.grpDetallePedido.TabIndex = 1;
            this.grpDetallePedido.TabStop = false;
            this.grpDetallePedido.Text = "Productos Balanceados Requeridos en el Pedido Vinculado";
            // 
            // dgvDetallePedido
            // 
            this.dgvDetallePedido.AllowUserToAddRows = false;
            this.dgvDetallePedido.AllowUserToDeleteRows = false;
            this.dgvDetallePedido.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetallePedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetallePedido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetallePedido.Location = new System.Drawing.Point(3, 16);
            this.dgvDetallePedido.MultiSelect = false;
            this.dgvDetallePedido.Name = "dgvDetallePedido";
            this.dgvDetallePedido.ReadOnly = true;
            this.dgvDetallePedido.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetallePedido.Size = new System.Drawing.Size(950, 131);
            this.dgvDetallePedido.TabIndex = 0;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 325);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(85, 26);
            this.btnNuevo.TabIndex = 2;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(103, 325);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(175, 26);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Generar Orden (Asesor Ventas)";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnConfirmarRecepcion
            // 
            this.btnConfirmarRecepcion.Location = new System.Drawing.Point(284, 325);
            this.btnConfirmarRecepcion.Name = "btnConfirmarRecepcion";
            this.btnConfirmarRecepcion.Size = new System.Drawing.Size(215, 26);
            this.btnConfirmarRecepcion.TabIndex = 4;
            this.btnConfirmarRecepcion.Text = "Confirmar Recepción (Jefe Producción)";
            this.btnConfirmarRecepcion.UseVisualStyleBackColor = true;
            this.btnConfirmarRecepcion.Click += new System.EventHandler(this.btnConfirmarRecepcion_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(505, 325);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(95, 26);
            this.btnAnular.TabIndex = 5;
            this.btnAnular.Text = "Anular Orden";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(606, 325);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 26);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 325);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 7;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 325);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(92, 26);
            this.btnSalir.TabIndex = 8;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // grpListado
            // 
            this.grpListado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpListado.Controls.Add(this.dgvOrdenes);
            this.grpListado.Location = new System.Drawing.Point(12, 358);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 290);
            this.grpListado.TabIndex = 9;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Órdenes de Fabricación (clic para confirmar recepción en planta o anular)";
            // 
            // dgvOrdenes
            // 
            this.dgvOrdenes.AllowUserToAddRows = false;
            this.dgvOrdenes.AllowUserToDeleteRows = false;
            this.dgvOrdenes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrdenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrdenes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrdenes.Location = new System.Drawing.Point(3, 16);
            this.dgvOrdenes.MultiSelect = false;
            this.dgvOrdenes.Name = "dgvOrdenes";
            this.dgvOrdenes.ReadOnly = true;
            this.dgvOrdenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrdenes.Size = new System.Drawing.Size(950, 271);
            this.dgvOrdenes.TabIndex = 0;
            this.dgvOrdenes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrdenes_CellClick);
            // 
            // FrmOrdenFabricacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 660);
            this.Controls.Add(this.grpListado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAnular);
            this.Controls.Add(this.btnConfirmarRecepcion);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpDetallePedido);
            this.Controls.Add(this.grpDatos);
            this.Name = "FrmOrdenFabricacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Órdenes de Fabricación (Ventas / Producción)";
            this.Load += new System.EventHandler(this.FrmOrdenFabricacion_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpDetallePedido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallePedido)).EndInit();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblIdOrdenFab;
        private System.Windows.Forms.TextBox txtIdOrdenFab;
        private System.Windows.Forms.Label lblNumeroOrdenFab;
        private System.Windows.Forms.TextBox txtNumeroOrdenFab;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblPedidoVenta;
        private System.Windows.Forms.ComboBox cboPedidoVenta;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Label lblVolumen;
        private System.Windows.Forms.TextBox txtVolumen;
        private System.Windows.Forms.Label lblSacos;
        private System.Windows.Forms.TextBox txtSacos;
        private System.Windows.Forms.Label lblFechaLimite;
        private System.Windows.Forms.TextBox txtFechaLimite;
        private System.Windows.Forms.Label lblFechaConfirmacion;
        private System.Windows.Forms.TextBox txtFechaConfirmacion;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.GroupBox grpDetallePedido;
        private System.Windows.Forms.DataGridView dgvDetallePedido;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnConfirmarRecepcion;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvOrdenes;
    }
}
