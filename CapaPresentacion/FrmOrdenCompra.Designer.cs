namespace CapaPresentacion
{
    partial class FrmOrdenCompra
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
            this.grpCabecera = new System.Windows.Forms.GroupBox();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.cboFormaPago = new System.Windows.Forms.ComboBox();
            this.lblFormaPago = new System.Windows.Forms.Label();
            this.cboProveedor = new System.Windows.Forms.ComboBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNumeroOrden = new System.Windows.Forms.TextBox();
            this.lblNumeroOrden = new System.Windows.Forms.Label();
            this.txtIdOrden = new System.Windows.Forms.TextBox();
            this.lblIdOrden = new System.Windows.Forms.Label();
            this.grpStockBajo = new System.Windows.Forms.GroupBox();
            this.dgvStockBajo = new System.Windows.Forms.DataGridView();
            this.btnCargarStockBajo = new System.Windows.Forms.Button();
            this.btnConsultarStockBajo = new System.Windows.Forms.Button();
            this.grpDetalle = new System.Windows.Forms.GroupBox();
            this.lblImporteTotal = new System.Windows.Forms.Label();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.btnQuitarDetalle = new System.Windows.Forms.Button();
            this.btnAgregarDetalle = new System.Windows.Forms.Button();
            this.txtPrecioUnitario = new System.Windows.Forms.TextBox();
            this.lblPrecioUnitario = new System.Windows.Forms.Label();
            this.txtCantidadToneladas = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.cboMateriaPrima = new System.Windows.Forms.ComboBox();
            this.lblMateriaPrima = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnEnviarProveedor = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvOrdenesCompra = new System.Windows.Forms.DataGridView();
            this.grpCabecera.SuspendLayout();
            this.grpStockBajo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockBajo)).BeginInit();
            this.grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenesCompra)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCabecera
            // 
            this.grpCabecera.Controls.Add(this.txtObservacion);
            this.grpCabecera.Controls.Add(this.lblObservacion);
            this.grpCabecera.Controls.Add(this.cboFormaPago);
            this.grpCabecera.Controls.Add(this.lblFormaPago);
            this.grpCabecera.Controls.Add(this.cboProveedor);
            this.grpCabecera.Controls.Add(this.lblProveedor);
            this.grpCabecera.Controls.Add(this.txtEstado);
            this.grpCabecera.Controls.Add(this.lblEstado);
            this.grpCabecera.Controls.Add(this.txtNumeroOrden);
            this.grpCabecera.Controls.Add(this.lblNumeroOrden);
            this.grpCabecera.Controls.Add(this.txtIdOrden);
            this.grpCabecera.Controls.Add(this.lblIdOrden);
            this.grpCabecera.Location = new System.Drawing.Point(12, 12);
            this.grpCabecera.Name = "grpCabecera";
            this.grpCabecera.Size = new System.Drawing.Size(470, 152);
            this.grpCabecera.TabIndex = 0;
            this.grpCabecera.TabStop = false;
            this.grpCabecera.Text = "Cabecera de Orden de Compra";
            // 
            // lblIdOrden
            // 
            this.lblIdOrden.AutoSize = true;
            this.lblIdOrden.Location = new System.Drawing.Point(14, 24);
            this.lblIdOrden.Name = "lblIdOrden";
            this.lblIdOrden.Size = new System.Drawing.Size(21, 13);
            this.lblIdOrden.TabIndex = 0;
            this.lblIdOrden.Text = "ID:";
            // 
            // txtIdOrden
            // 
            this.txtIdOrden.Location = new System.Drawing.Point(41, 21);
            this.txtIdOrden.Name = "txtIdOrden";
            this.txtIdOrden.ReadOnly = true;
            this.txtIdOrden.Size = new System.Drawing.Size(55, 20);
            this.txtIdOrden.TabIndex = 1;
            // 
            // lblNumeroOrden
            // 
            this.lblNumeroOrden.AutoSize = true;
            this.lblNumeroOrden.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroOrden.Name = "lblNumeroOrden";
            this.lblNumeroOrden.Size = new System.Drawing.Size(55, 13);
            this.lblNumeroOrden.TabIndex = 2;
            this.lblNumeroOrden.Text = "N° Orden:";
            // 
            // txtNumeroOrden
            // 
            this.txtNumeroOrden.Location = new System.Drawing.Point(169, 21);
            this.txtNumeroOrden.MaxLength = 25;
            this.txtNumeroOrden.Name = "txtNumeroOrden";
            this.txtNumeroOrden.Size = new System.Drawing.Size(118, 20);
            this.txtNumeroOrden.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(297, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(346, 21);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(110, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(14, 56);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(59, 13);
            this.lblProveedor.TabIndex = 6;
            this.lblProveedor.Text = "Proveedor:";
            // 
            // cboProveedor
            // 
            this.cboProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProveedor.FormattingEnabled = true;
            this.cboProveedor.Location = new System.Drawing.Point(100, 53);
            this.cboProveedor.Name = "cboProveedor";
            this.cboProveedor.Size = new System.Drawing.Size(356, 21);
            this.cboProveedor.TabIndex = 7;
            // 
            // lblFormaPago
            // 
            this.lblFormaPago.AutoSize = true;
            this.lblFormaPago.Location = new System.Drawing.Point(14, 88);
            this.lblFormaPago.Name = "lblFormaPago";
            this.lblFormaPago.Size = new System.Drawing.Size(79, 13);
            this.lblFormaPago.TabIndex = 8;
            this.lblFormaPago.Text = "Forma de Pago:";
            // 
            // cboFormaPago
            // 
            this.cboFormaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFormaPago.FormattingEnabled = true;
            this.cboFormaPago.Location = new System.Drawing.Point(100, 85);
            this.cboFormaPago.Name = "cboFormaPago";
            this.cboFormaPago.Size = new System.Drawing.Size(356, 21);
            this.cboFormaPago.TabIndex = 9;
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.Location = new System.Drawing.Point(14, 120);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Size = new System.Drawing.Size(70, 13);
            this.lblObservacion.TabIndex = 10;
            this.lblObservacion.Text = "Observación:";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new System.Drawing.Point(100, 117);
            this.txtObservacion.MaxLength = 250;
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(356, 20);
            this.txtObservacion.TabIndex = 11;
            // 
            // grpStockBajo
            // 
            this.grpStockBajo.Controls.Add(this.dgvStockBajo);
            this.grpStockBajo.Controls.Add(this.btnCargarStockBajo);
            this.grpStockBajo.Controls.Add(this.btnConsultarStockBajo);
            this.grpStockBajo.Location = new System.Drawing.Point(490, 12);
            this.grpStockBajo.Name = "grpStockBajo";
            this.grpStockBajo.Size = new System.Drawing.Size(478, 152);
            this.grpStockBajo.TabIndex = 1;
            this.grpStockBajo.TabStop = false;
            this.grpStockBajo.Text = "Insumos Bajo Stock Mínimo (Alerta de Reposición)";
            // 
            // btnConsultarStockBajo
            // 
            this.btnConsultarStockBajo.Location = new System.Drawing.Point(12, 20);
            this.btnConsultarStockBajo.Name = "btnConsultarStockBajo";
            this.btnConsultarStockBajo.Size = new System.Drawing.Size(175, 24);
            this.btnConsultarStockBajo.TabIndex = 0;
            this.btnConsultarStockBajo.Text = "Consultar Stock Bajo Mínimo";
            this.btnConsultarStockBajo.UseVisualStyleBackColor = true;
            this.btnConsultarStockBajo.Click += new System.EventHandler(this.btnConsultarStockBajo_Click);
            // 
            // btnCargarStockBajo
            // 
            this.btnCargarStockBajo.Location = new System.Drawing.Point(195, 20);
            this.btnCargarStockBajo.Name = "btnCargarStockBajo";
            this.btnCargarStockBajo.Size = new System.Drawing.Size(175, 24);
            this.btnCargarStockBajo.TabIndex = 1;
            this.btnCargarStockBajo.Text = "Preparar en Detalle de OC";
            this.btnCargarStockBajo.UseVisualStyleBackColor = true;
            this.btnCargarStockBajo.Click += new System.EventHandler(this.btnCargarStockBajo_Click);
            // 
            // dgvStockBajo
            // 
            this.dgvStockBajo.AllowUserToAddRows = false;
            this.dgvStockBajo.AllowUserToDeleteRows = false;
            this.dgvStockBajo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStockBajo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockBajo.Location = new System.Drawing.Point(12, 50);
            this.dgvStockBajo.MultiSelect = false;
            this.dgvStockBajo.Name = "dgvStockBajo";
            this.dgvStockBajo.ReadOnly = true;
            this.dgvStockBajo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStockBajo.Size = new System.Drawing.Size(454, 92);
            this.dgvStockBajo.TabIndex = 2;
            // 
            // grpDetalle
            // 
            this.grpDetalle.Controls.Add(this.lblImporteTotal);
            this.grpDetalle.Controls.Add(this.dgvDetalle);
            this.grpDetalle.Controls.Add(this.btnQuitarDetalle);
            this.grpDetalle.Controls.Add(this.btnAgregarDetalle);
            this.grpDetalle.Controls.Add(this.txtPrecioUnitario);
            this.grpDetalle.Controls.Add(this.lblPrecioUnitario);
            this.grpDetalle.Controls.Add(this.txtCantidadToneladas);
            this.grpDetalle.Controls.Add(this.lblCantidad);
            this.grpDetalle.Controls.Add(this.cboMateriaPrima);
            this.grpDetalle.Controls.Add(this.lblMateriaPrima);
            this.grpDetalle.Location = new System.Drawing.Point(12, 170);
            this.grpDetalle.Name = "grpDetalle";
            this.grpDetalle.Size = new System.Drawing.Size(956, 178);
            this.grpDetalle.TabIndex = 2;
            this.grpDetalle.TabStop = false;
            this.grpDetalle.Text = "Detalle de Materias Primas de la Orden";
            // 
            // lblMateriaPrima
            // 
            this.lblMateriaPrima.AutoSize = true;
            this.lblMateriaPrima.Location = new System.Drawing.Point(14, 24);
            this.lblMateriaPrima.Name = "lblMateriaPrima";
            this.lblMateriaPrima.Size = new System.Drawing.Size(77, 13);
            this.lblMateriaPrima.TabIndex = 0;
            this.lblMateriaPrima.Text = "Materia Prima:";
            // 
            // cboMateriaPrima
            // 
            this.cboMateriaPrima.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMateriaPrima.FormattingEnabled = true;
            this.cboMateriaPrima.Location = new System.Drawing.Point(97, 21);
            this.cboMateriaPrima.Name = "cboMateriaPrima";
            this.cboMateriaPrima.Size = new System.Drawing.Size(240, 21);
            this.cboMateriaPrima.TabIndex = 1;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(349, 24);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(61, 13);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "Cant. (TM):";
            // 
            // txtCantidadToneladas
            // 
            this.txtCantidadToneladas.Location = new System.Drawing.Point(416, 21);
            this.txtCantidadToneladas.Name = "txtCantidadToneladas";
            this.txtCantidadToneladas.Size = new System.Drawing.Size(75, 20);
            this.txtCantidadToneladas.TabIndex = 3;
            // 
            // lblPrecioUnitario
            // 
            this.lblPrecioUnitario.AutoSize = true;
            this.lblPrecioUnitario.Location = new System.Drawing.Point(503, 24);
            this.lblPrecioUnitario.Name = "lblPrecioUnitario";
            this.lblPrecioUnitario.Size = new System.Drawing.Size(74, 13);
            this.lblPrecioUnitario.TabIndex = 4;
            this.lblPrecioUnitario.Text = "Precio / TM:";
            // 
            // txtPrecioUnitario
            // 
            this.txtPrecioUnitario.Location = new System.Drawing.Point(583, 21);
            this.txtPrecioUnitario.Name = "txtPrecioUnitario";
            this.txtPrecioUnitario.Size = new System.Drawing.Size(80, 20);
            this.txtPrecioUnitario.TabIndex = 5;
            // 
            // btnAgregarDetalle
            // 
            this.btnAgregarDetalle.Location = new System.Drawing.Point(675, 19);
            this.btnAgregarDetalle.Name = "btnAgregarDetalle";
            this.btnAgregarDetalle.Size = new System.Drawing.Size(78, 24);
            this.btnAgregarDetalle.TabIndex = 6;
            this.btnAgregarDetalle.Text = "Agregar";
            this.btnAgregarDetalle.UseVisualStyleBackColor = true;
            this.btnAgregarDetalle.Click += new System.EventHandler(this.btnAgregarDetalle_Click);
            // 
            // btnQuitarDetalle
            // 
            this.btnQuitarDetalle.Location = new System.Drawing.Point(759, 19);
            this.btnQuitarDetalle.Name = "btnQuitarDetalle";
            this.btnQuitarDetalle.Size = new System.Drawing.Size(75, 24);
            this.btnQuitarDetalle.TabIndex = 7;
            this.btnQuitarDetalle.Text = "Quitar";
            this.btnQuitarDetalle.UseVisualStyleBackColor = true;
            this.btnQuitarDetalle.Click += new System.EventHandler(this.btnQuitarDetalle_Click);
            // 
            // lblImporteTotal
            // 
            this.lblImporteTotal.AutoSize = true;
            this.lblImporteTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporteTotal.Location = new System.Drawing.Point(780, 156);
            this.lblImporteTotal.Name = "lblImporteTotal";
            this.lblImporteTotal.Size = new System.Drawing.Size(134, 13);
            this.lblImporteTotal.TabIndex = 9;
            this.lblImporteTotal.Text = "Importe Total: S/ 0.00";
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Location = new System.Drawing.Point(14, 49);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(928, 102);
            this.dgvDetalle.TabIndex = 8;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 355);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 26);
            this.btnNuevo.TabIndex = 3;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(108, 355);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(110, 26);
            this.btnRegistrar.TabIndex = 4;
            this.btnRegistrar.Text = "Registrar OC";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnEnviarProveedor
            // 
            this.btnEnviarProveedor.Location = new System.Drawing.Point(224, 355);
            this.btnEnviarProveedor.Name = "btnEnviarProveedor";
            this.btnEnviarProveedor.Size = new System.Drawing.Size(130, 26);
            this.btnEnviarProveedor.TabIndex = 5;
            this.btnEnviarProveedor.Text = "Enviar a Proveedor";
            this.btnEnviarProveedor.UseVisualStyleBackColor = true;
            this.btnEnviarProveedor.Click += new System.EventHandler(this.btnEnviarProveedor_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(360, 355);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(95, 26);
            this.btnAnular.TabIndex = 6;
            this.btnAnular.Text = "Anular OC";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(461, 355);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 26);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 355);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 8;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 355);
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
            this.grpListado.Controls.Add(this.dgvOrdenesCompra);
            this.grpListado.Location = new System.Drawing.Point(12, 388);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 260);
            this.grpListado.TabIndex = 10;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Órdenes de Compra (clic para ver detalle / enviar / anular)";
            // 
            // dgvOrdenesCompra
            // 
            this.dgvOrdenesCompra.AllowUserToAddRows = false;
            this.dgvOrdenesCompra.AllowUserToDeleteRows = false;
            this.dgvOrdenesCompra.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrdenesCompra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrdenesCompra.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrdenesCompra.Location = new System.Drawing.Point(3, 16);
            this.dgvOrdenesCompra.MultiSelect = false;
            this.dgvOrdenesCompra.Name = "dgvOrdenesCompra";
            this.dgvOrdenesCompra.ReadOnly = true;
            this.dgvOrdenesCompra.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrdenesCompra.Size = new System.Drawing.Size(950, 241);
            this.dgvOrdenesCompra.TabIndex = 0;
            this.dgvOrdenesCompra.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrdenesCompra_CellClick);
            // 
            // FrmOrdenCompra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 660);
            this.Controls.Add(this.grpListado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAnular);
            this.Controls.Add(this.btnEnviarProveedor);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpDetalle);
            this.Controls.Add(this.grpStockBajo);
            this.Controls.Add(this.grpCabecera);
            this.Name = "FrmOrdenCompra";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Órdenes de Compra de Materia Prima";
            this.Load += new System.EventHandler(this.FrmOrdenCompra_Load);
            this.grpCabecera.ResumeLayout(false);
            this.grpCabecera.PerformLayout();
            this.grpStockBajo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockBajo)).EndInit();
            this.grpDetalle.ResumeLayout(false);
            this.grpDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenesCompra)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpCabecera;
        private System.Windows.Forms.Label lblIdOrden;
        private System.Windows.Forms.TextBox txtIdOrden;
        private System.Windows.Forms.Label lblNumeroOrden;
        private System.Windows.Forms.TextBox txtNumeroOrden;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.ComboBox cboProveedor;
        private System.Windows.Forms.Label lblFormaPago;
        private System.Windows.Forms.ComboBox cboFormaPago;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.GroupBox grpStockBajo;
        private System.Windows.Forms.Button btnConsultarStockBajo;
        private System.Windows.Forms.Button btnCargarStockBajo;
        private System.Windows.Forms.DataGridView dgvStockBajo;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.Label lblMateriaPrima;
        private System.Windows.Forms.ComboBox cboMateriaPrima;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtCantidadToneladas;
        private System.Windows.Forms.Label lblPrecioUnitario;
        private System.Windows.Forms.TextBox txtPrecioUnitario;
        private System.Windows.Forms.Button btnAgregarDetalle;
        private System.Windows.Forms.Button btnQuitarDetalle;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.Label lblImporteTotal;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnEnviarProveedor;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvOrdenesCompra;
    }
}
