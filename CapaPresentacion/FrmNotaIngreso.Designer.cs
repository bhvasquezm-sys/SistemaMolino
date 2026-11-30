namespace CapaPresentacion
{
    partial class FrmNotaIngreso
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
            this.txtObservacionRechazo = new System.Windows.Forms.TextBox();
            this.lblObservacionRechazo = new System.Windows.Forms.Label();
            this.chkDiscrepanciaGuia = new System.Windows.Forms.CheckBox();
            this.dtpFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.lblFechaIngreso = new System.Windows.Forms.Label();
            this.txtGuiaProveedor = new System.Windows.Forms.TextBox();
            this.lblGuiaProveedor = new System.Windows.Forms.Label();
            this.cboOrdenCompra = new System.Windows.Forms.ComboBox();
            this.lblOrdenCompra = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNumeroNotaIngreso = new System.Windows.Forms.TextBox();
            this.lblNumeroNota = new System.Windows.Forms.Label();
            this.txtIdNotaIngreso = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.grpDetalleIngreso = new System.Windows.Forms.GroupBox();
            this.dgvDetalleLotes = new System.Windows.Forms.DataGridView();
            this.btnQuitarLote = new System.Windows.Forms.Button();
            this.btnAgregarLote = new System.Windows.Forms.Button();
            this.txtPorcentajeHumedad = new System.Windows.Forms.TextBox();
            this.lblHumedad = new System.Windows.Forms.Label();
            this.txtCantidadToneladas = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.cboSilo = new System.Windows.Forms.ComboBox();
            this.lblSilo = new System.Windows.Forms.Label();
            this.cboMateriaPrima = new System.Windows.Forms.ComboBox();
            this.lblMateriaPrima = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvNotasIngreso = new System.Windows.Forms.DataGridView();
            this.grpCabecera.SuspendLayout();
            this.grpDetalleIngreso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleLotes)).BeginInit();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotasIngreso)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCabecera
            // 
            this.grpCabecera.Controls.Add(this.txtObservacionRechazo);
            this.grpCabecera.Controls.Add(this.lblObservacionRechazo);
            this.grpCabecera.Controls.Add(this.chkDiscrepanciaGuia);
            this.grpCabecera.Controls.Add(this.dtpFechaIngreso);
            this.grpCabecera.Controls.Add(this.lblFechaIngreso);
            this.grpCabecera.Controls.Add(this.txtGuiaProveedor);
            this.grpCabecera.Controls.Add(this.lblGuiaProveedor);
            this.grpCabecera.Controls.Add(this.cboOrdenCompra);
            this.grpCabecera.Controls.Add(this.lblOrdenCompra);
            this.grpCabecera.Controls.Add(this.txtEstado);
            this.grpCabecera.Controls.Add(this.lblEstado);
            this.grpCabecera.Controls.Add(this.txtNumeroNotaIngreso);
            this.grpCabecera.Controls.Add(this.lblNumeroNota);
            this.grpCabecera.Controls.Add(this.txtIdNotaIngreso);
            this.grpCabecera.Controls.Add(this.lblId);
            this.grpCabecera.Location = new System.Drawing.Point(12, 12);
            this.grpCabecera.Name = "grpCabecera";
            this.grpCabecera.Size = new System.Drawing.Size(956, 130);
            this.grpCabecera.TabIndex = 0;
            this.grpCabecera.TabStop = false;
            this.grpCabecera.Text = "Datos de Recepción e Inspección (Límite Máximo de Humedad: 14.00 %)";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(14, 24);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(21, 13);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "ID:";
            // 
            // txtIdNotaIngreso
            // 
            this.txtIdNotaIngreso.Location = new System.Drawing.Point(41, 21);
            this.txtIdNotaIngreso.Name = "txtIdNotaIngreso";
            this.txtIdNotaIngreso.ReadOnly = true;
            this.txtIdNotaIngreso.Size = new System.Drawing.Size(55, 20);
            this.txtIdNotaIngreso.TabIndex = 1;
            // 
            // lblNumeroNota
            // 
            this.lblNumeroNota.AutoSize = true;
            this.lblNumeroNota.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroNota.Name = "lblNumeroNota";
            this.lblNumeroNota.Size = new System.Drawing.Size(48, 13);
            this.lblNumeroNota.TabIndex = 2;
            this.lblNumeroNota.Text = "N° Nota:";
            // 
            // txtNumeroNotaIngreso
            // 
            this.txtNumeroNotaIngreso.Location = new System.Drawing.Point(162, 21);
            this.txtNumeroNotaIngreso.MaxLength = 25;
            this.txtNumeroNotaIngreso.Name = "txtNumeroNotaIngreso";
            this.txtNumeroNotaIngreso.Size = new System.Drawing.Size(120, 20);
            this.txtNumeroNotaIngreso.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(294, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(343, 21);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(120, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblOrdenCompra
            // 
            this.lblOrdenCompra.AutoSize = true;
            this.lblOrdenCompra.Location = new System.Drawing.Point(475, 24);
            this.lblOrdenCompra.Name = "lblOrdenCompra";
            this.lblOrdenCompra.Size = new System.Drawing.Size(96, 13);
            this.lblOrdenCompra.TabIndex = 6;
            this.lblOrdenCompra.Text = "Orden de Compra:";
            // 
            // cboOrdenCompra
            // 
            this.cboOrdenCompra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrdenCompra.FormattingEnabled = true;
            this.cboOrdenCompra.Location = new System.Drawing.Point(577, 21);
            this.cboOrdenCompra.Name = "cboOrdenCompra";
            this.cboOrdenCompra.Size = new System.Drawing.Size(365, 21);
            this.cboOrdenCompra.TabIndex = 7;
            this.cboOrdenCompra.SelectedIndexChanged += new System.EventHandler(this.cboOrdenCompra_SelectedIndexChanged);
            // 
            // lblGuiaProveedor
            // 
            this.lblGuiaProveedor.AutoSize = true;
            this.lblGuiaProveedor.Location = new System.Drawing.Point(14, 58);
            this.lblGuiaProveedor.Name = "lblGuiaProveedor";
            this.lblGuiaProveedor.Size = new System.Drawing.Size(83, 13);
            this.lblGuiaProveedor.TabIndex = 8;
            this.lblGuiaProveedor.Text = "Guía Proveedor:";
            // 
            // txtGuiaProveedor
            // 
            this.txtGuiaProveedor.Location = new System.Drawing.Point(103, 55);
            this.txtGuiaProveedor.MaxLength = 40;
            this.txtGuiaProveedor.Name = "txtGuiaProveedor";
            this.txtGuiaProveedor.Size = new System.Drawing.Size(179, 20);
            this.txtGuiaProveedor.TabIndex = 9;
            // 
            // lblFechaIngreso
            // 
            this.lblFechaIngreso.AutoSize = true;
            this.lblFechaIngreso.Location = new System.Drawing.Point(294, 58);
            this.lblFechaIngreso.Name = "lblFechaIngreso";
            this.lblFechaIngreso.Size = new System.Drawing.Size(78, 13);
            this.lblFechaIngreso.TabIndex = 10;
            this.lblFechaIngreso.Text = "Fecha Ingreso:";
            // 
            // dtpFechaIngreso
            // 
            this.dtpFechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaIngreso.Location = new System.Drawing.Point(378, 55);
            this.dtpFechaIngreso.Name = "dtpFechaIngreso";
            this.dtpFechaIngreso.Size = new System.Drawing.Size(115, 20);
            this.dtpFechaIngreso.TabIndex = 11;
            // 
            // chkDiscrepanciaGuia
            // 
            this.chkDiscrepanciaGuia.AutoSize = true;
            this.chkDiscrepanciaGuia.Location = new System.Drawing.Point(510, 57);
            this.chkDiscrepanciaGuia.Name = "chkDiscrepanciaGuia";
            this.chkDiscrepanciaGuia.Size = new System.Drawing.Size(277, 17);
            this.chkDiscrepanciaGuia.TabIndex = 12;
            this.chkDiscrepanciaGuia.Text = "Discrepancia física detectada con Guía del Proveedor";
            this.chkDiscrepanciaGuia.UseVisualStyleBackColor = true;
            // 
            // lblObservacionRechazo
            // 
            this.lblObservacionRechazo.AutoSize = true;
            this.lblObservacionRechazo.Location = new System.Drawing.Point(14, 92);
            this.lblObservacionRechazo.Name = "lblObservacionRechazo";
            this.lblObservacionRechazo.Size = new System.Drawing.Size(102, 13);
            this.lblObservacionRechazo.TabIndex = 13;
            this.lblObservacionRechazo.Text = "Motivo de Rechazo:";
            // 
            // txtObservacionRechazo
            // 
            this.txtObservacionRechazo.Location = new System.Drawing.Point(122, 89);
            this.txtObservacionRechazo.MaxLength = 300;
            this.txtObservacionRechazo.Name = "txtObservacionRechazo";
            this.txtObservacionRechazo.Size = new System.Drawing.Size(820, 20);
            this.txtObservacionRechazo.TabIndex = 14;
            // 
            // grpDetalleIngreso
            // 
            this.grpDetalleIngreso.Controls.Add(this.dgvDetalleLotes);
            this.grpDetalleIngreso.Controls.Add(this.btnQuitarLote);
            this.grpDetalleIngreso.Controls.Add(this.btnAgregarLote);
            this.grpDetalleIngreso.Controls.Add(this.txtPorcentajeHumedad);
            this.grpDetalleIngreso.Controls.Add(this.lblHumedad);
            this.grpDetalleIngreso.Controls.Add(this.txtCantidadToneladas);
            this.grpDetalleIngreso.Controls.Add(this.lblCantidad);
            this.grpDetalleIngreso.Controls.Add(this.cboSilo);
            this.grpDetalleIngreso.Controls.Add(this.lblSilo);
            this.grpDetalleIngreso.Controls.Add(this.cboMateriaPrima);
            this.grpDetalleIngreso.Controls.Add(this.lblMateriaPrima);
            this.grpDetalleIngreso.Location = new System.Drawing.Point(12, 148);
            this.grpDetalleIngreso.Name = "grpDetalleIngreso";
            this.grpDetalleIngreso.Size = new System.Drawing.Size(956, 200);
            this.grpDetalleIngreso.TabIndex = 1;
            this.grpDetalleIngreso.TabStop = false;
            this.grpDetalleIngreso.Text = "Lotes de Materia Prima Inspeccionados y Silo Destino";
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
            this.cboMateriaPrima.Size = new System.Drawing.Size(210, 21);
            this.cboMateriaPrima.TabIndex = 1;
            this.cboMateriaPrima.SelectedIndexChanged += new System.EventHandler(this.cboMateriaPrima_SelectedIndexChanged);
            // 
            // lblSilo
            // 
            this.lblSilo.AutoSize = true;
            this.lblSilo.Location = new System.Drawing.Point(319, 24);
            this.lblSilo.Name = "lblSilo";
            this.lblSilo.Size = new System.Drawing.Size(27, 13);
            this.lblSilo.TabIndex = 2;
            this.lblSilo.Text = "Silo:";
            // 
            // cboSilo
            // 
            this.cboSilo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSilo.FormattingEnabled = true;
            this.cboSilo.Location = new System.Drawing.Point(352, 21);
            this.cboSilo.Name = "cboSilo";
            this.cboSilo.Size = new System.Drawing.Size(225, 21);
            this.cboSilo.TabIndex = 3;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(589, 24);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(48, 13);
            this.lblCantidad.TabIndex = 4;
            this.lblCantidad.Text = "Ton. TM:";
            // 
            // txtCantidadToneladas
            // 
            this.txtCantidadToneladas.Location = new System.Drawing.Point(643, 21);
            this.txtCantidadToneladas.Name = "txtCantidadToneladas";
            this.txtCantidadToneladas.Size = new System.Drawing.Size(60, 20);
            this.txtCantidadToneladas.TabIndex = 5;
            // 
            // lblHumedad
            // 
            this.lblHumedad.AutoSize = true;
            this.lblHumedad.Location = new System.Drawing.Point(711, 24);
            this.lblHumedad.Name = "lblHumedad";
            this.lblHumedad.Size = new System.Drawing.Size(61, 13);
            this.lblHumedad.TabIndex = 6;
            this.lblHumedad.Text = "Hum. (%):";
            // 
            // txtPorcentajeHumedad
            // 
            this.txtPorcentajeHumedad.Location = new System.Drawing.Point(778, 21);
            this.txtPorcentajeHumedad.Name = "txtPorcentajeHumedad";
            this.txtPorcentajeHumedad.Size = new System.Drawing.Size(55, 20);
            this.txtPorcentajeHumedad.TabIndex = 7;
            // 
            // btnAgregarLote
            // 
            this.btnAgregarLote.Location = new System.Drawing.Point(842, 19);
            this.btnAgregarLote.Name = "btnAgregarLote";
            this.btnAgregarLote.Size = new System.Drawing.Size(52, 24);
            this.btnAgregarLote.TabIndex = 8;
            this.btnAgregarLote.Text = "+";
            this.btnAgregarLote.UseVisualStyleBackColor = true;
            this.btnAgregarLote.Click += new System.EventHandler(this.btnAgregarLote_Click);
            // 
            // btnQuitarLote
            // 
            this.btnQuitarLote.Location = new System.Drawing.Point(900, 19);
            this.btnQuitarLote.Name = "btnQuitarLote";
            this.btnQuitarLote.Size = new System.Drawing.Size(42, 24);
            this.btnQuitarLote.TabIndex = 9;
            this.btnQuitarLote.Text = "-";
            this.btnQuitarLote.UseVisualStyleBackColor = true;
            this.btnQuitarLote.Click += new System.EventHandler(this.btnQuitarLote_Click);
            // 
            // dgvDetalleLotes
            // 
            this.dgvDetalleLotes.AllowUserToAddRows = false;
            this.dgvDetalleLotes.AllowUserToDeleteRows = false;
            this.dgvDetalleLotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalleLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleLotes.Location = new System.Drawing.Point(14, 52);
            this.dgvDetalleLotes.MultiSelect = false;
            this.dgvDetalleLotes.Name = "dgvDetalleLotes";
            this.dgvDetalleLotes.ReadOnly = true;
            this.dgvDetalleLotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalleLotes.Size = new System.Drawing.Size(928, 136);
            this.dgvDetalleLotes.TabIndex = 10;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 355);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 26);
            this.btnNuevo.TabIndex = 2;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(108, 355);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(175, 26);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Registrar Ingreso / Inspección";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(289, 355);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(105, 26);
            this.btnAnular.TabIndex = 4;
            this.btnAnular.Text = "Anular Nota";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(400, 355);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 26);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 355);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 6;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 355);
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
            this.grpListado.Controls.Add(this.dgvNotasIngreso);
            this.grpListado.Location = new System.Drawing.Point(12, 388);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 260);
            this.grpListado.TabIndex = 8;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Notas de Ingreso (clic para ver lotes generados / anular)";
            // 
            // dgvNotasIngreso
            // 
            this.dgvNotasIngreso.AllowUserToAddRows = false;
            this.dgvNotasIngreso.AllowUserToDeleteRows = false;
            this.dgvNotasIngreso.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotasIngreso.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotasIngreso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNotasIngreso.Location = new System.Drawing.Point(3, 16);
            this.dgvNotasIngreso.MultiSelect = false;
            this.dgvNotasIngreso.Name = "dgvNotasIngreso";
            this.dgvNotasIngreso.ReadOnly = true;
            this.dgvNotasIngreso.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotasIngreso.Size = new System.Drawing.Size(950, 241);
            this.dgvNotasIngreso.TabIndex = 0;
            this.dgvNotasIngreso.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotasIngreso_CellClick);
            // 
            // FrmNotaIngreso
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
            this.Controls.Add(this.grpDetalleIngreso);
            this.Controls.Add(this.grpCabecera);
            this.Name = "FrmNotaIngreso";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Notas de Ingreso de Materia Prima";
            this.Load += new System.EventHandler(this.FrmNotaIngreso_Load);
            this.grpCabecera.ResumeLayout(false);
            this.grpCabecera.PerformLayout();
            this.grpDetalleIngreso.ResumeLayout(false);
            this.grpDetalleIngreso.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleLotes)).EndInit();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotasIngreso)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpCabecera;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtIdNotaIngreso;
        private System.Windows.Forms.Label lblNumeroNota;
        private System.Windows.Forms.TextBox txtNumeroNotaIngreso;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblOrdenCompra;
        private System.Windows.Forms.ComboBox cboOrdenCompra;
        private System.Windows.Forms.Label lblGuiaProveedor;
        private System.Windows.Forms.TextBox txtGuiaProveedor;
        private System.Windows.Forms.Label lblFechaIngreso;
        private System.Windows.Forms.DateTimePicker dtpFechaIngreso;
        private System.Windows.Forms.CheckBox chkDiscrepanciaGuia;
        private System.Windows.Forms.Label lblObservacionRechazo;
        private System.Windows.Forms.TextBox txtObservacionRechazo;
        private System.Windows.Forms.GroupBox grpDetalleIngreso;
        private System.Windows.Forms.Label lblMateriaPrima;
        private System.Windows.Forms.ComboBox cboMateriaPrima;
        private System.Windows.Forms.Label lblSilo;
        private System.Windows.Forms.ComboBox cboSilo;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtCantidadToneladas;
        private System.Windows.Forms.Label lblHumedad;
        private System.Windows.Forms.TextBox txtPorcentajeHumedad;
        private System.Windows.Forms.Button btnAgregarLote;
        private System.Windows.Forms.Button btnQuitarLote;
        private System.Windows.Forms.DataGridView dgvDetalleLotes;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvNotasIngreso;
    }
}
