namespace CapaPresentacion
{
    partial class FrmConstanciaInternamiento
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
            this.txtCantidadSacos = new System.Windows.Forms.TextBox();
            this.lblCantidadSacos = new System.Windows.Forms.Label();
            this.cboUbicacion = new System.Windows.Forms.ComboBox();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.txtSacosNota = new System.Windows.Forms.TextBox();
            this.lblSacosNota = new System.Windows.Forms.Label();
            this.cboNotaTransferencia = new System.Windows.Forms.ComboBox();
            this.lblNotaTransferencia = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNumeroConstancia = new System.Windows.Forms.TextBox();
            this.lblNumeroConstancia = new System.Windows.Forms.Label();
            this.txtIdConstancia = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.grpDetalleNota = new System.Windows.Forms.GroupBox();
            this.dgvDetalleNota = new System.Windows.Forms.DataGridView();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvConstancias = new System.Windows.Forms.DataGridView();
            this.grpDatos.SuspendLayout();
            this.grpDetalleNota.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleNota)).BeginInit();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConstancias)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.txtObservacion);
            this.grpDatos.Controls.Add(this.lblObservacion);
            this.grpDatos.Controls.Add(this.txtCantidadSacos);
            this.grpDatos.Controls.Add(this.lblCantidadSacos);
            this.grpDatos.Controls.Add(this.cboUbicacion);
            this.grpDatos.Controls.Add(this.lblUbicacion);
            this.grpDatos.Controls.Add(this.txtSacosNota);
            this.grpDatos.Controls.Add(this.lblSacosNota);
            this.grpDatos.Controls.Add(this.cboNotaTransferencia);
            this.grpDatos.Controls.Add(this.lblNotaTransferencia);
            this.grpDatos.Controls.Add(this.txtEstado);
            this.grpDatos.Controls.Add(this.lblEstado);
            this.grpDatos.Controls.Add(this.txtNumeroConstancia);
            this.grpDatos.Controls.Add(this.lblNumeroConstancia);
            this.grpDatos.Controls.Add(this.txtIdConstancia);
            this.grpDatos.Controls.Add(this.lblId);
            this.grpDatos.Location = new System.Drawing.Point(12, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(926, 145);
            this.grpDatos.TabIndex = 0;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos de Internamiento de Producto Terminado";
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
            // txtIdConstancia
            // 
            this.txtIdConstancia.Location = new System.Drawing.Point(41, 21);
            this.txtIdConstancia.Name = "txtIdConstancia";
            this.txtIdConstancia.ReadOnly = true;
            this.txtIdConstancia.Size = new System.Drawing.Size(55, 20);
            this.txtIdConstancia.TabIndex = 1;
            // 
            // lblNumeroConstancia
            // 
            this.lblNumeroConstancia.AutoSize = true;
            this.lblNumeroConstancia.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroConstancia.Name = "lblNumeroConstancia";
            this.lblNumeroConstancia.Size = new System.Drawing.Size(78, 13);
            this.lblNumeroConstancia.TabIndex = 2;
            this.lblNumeroConstancia.Text = "N° Constancia:";
            // 
            // txtNumeroConstancia
            // 
            this.txtNumeroConstancia.Location = new System.Drawing.Point(192, 21);
            this.txtNumeroConstancia.MaxLength = 25;
            this.txtNumeroConstancia.Name = "txtNumeroConstancia";
            this.txtNumeroConstancia.Size = new System.Drawing.Size(120, 20);
            this.txtNumeroConstancia.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(324, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(373, 21);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(130, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblNotaTransferencia
            // 
            this.lblNotaTransferencia.AutoSize = true;
            this.lblNotaTransferencia.Location = new System.Drawing.Point(14, 58);
            this.lblNotaTransferencia.Name = "lblNotaTransferencia";
            this.lblNotaTransferencia.Size = new System.Drawing.Size(128, 13);
            this.lblNotaTransferencia.TabIndex = 6;
            this.lblNotaTransferencia.Text = "Nota Transf. (CONFORME):";
            // 
            // cboNotaTransferencia
            // 
            this.cboNotaTransferencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNotaTransferencia.FormattingEnabled = true;
            this.cboNotaTransferencia.Location = new System.Drawing.Point(148, 55);
            this.cboNotaTransferencia.Name = "cboNotaTransferencia";
            this.cboNotaTransferencia.Size = new System.Drawing.Size(420, 21);
            this.cboNotaTransferencia.TabIndex = 7;
            this.cboNotaTransferencia.SelectedIndexChanged += new System.EventHandler(this.cboNotaTransferencia_SelectedIndexChanged);
            // 
            // lblSacosNota
            // 
            this.lblSacosNota.AutoSize = true;
            this.lblSacosNota.Location = new System.Drawing.Point(580, 58);
            this.lblSacosNota.Name = "lblSacosNota";
            this.lblSacosNota.Size = new System.Drawing.Size(66, 13);
            this.lblSacosNota.TabIndex = 8;
            this.lblSacosNota.Text = "Sacos Nota:";
            // 
            // txtSacosNota
            // 
            this.txtSacosNota.Location = new System.Drawing.Point(652, 55);
            this.txtSacosNota.Name = "txtSacosNota";
            this.txtSacosNota.ReadOnly = true;
            this.txtSacosNota.Size = new System.Drawing.Size(70, 20);
            this.txtSacosNota.TabIndex = 9;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Location = new System.Drawing.Point(14, 92);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(102, 13);
            this.lblUbicacion.TabIndex = 10;
            this.lblUbicacion.Text = "Ubicación Almacén:";
            // 
            // cboUbicacion
            // 
            this.cboUbicacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUbicacion.FormattingEnabled = true;
            this.cboUbicacion.Location = new System.Drawing.Point(148, 89);
            this.cboUbicacion.Name = "cboUbicacion";
            this.cboUbicacion.Size = new System.Drawing.Size(420, 21);
            this.cboUbicacion.TabIndex = 11;
            // 
            // lblCantidadSacos
            // 
            this.lblCantidadSacos.AutoSize = true;
            this.lblCantidadSacos.Location = new System.Drawing.Point(580, 92);
            this.lblCantidadSacos.Name = "lblCantidadSacos";
            this.lblCantidadSacos.Size = new System.Drawing.Size(87, 13);
            this.lblCantidadSacos.TabIndex = 12;
            this.lblCantidadSacos.Text = "Sacos a Internar:";
            // 
            // txtCantidadSacos
            // 
            this.txtCantidadSacos.Location = new System.Drawing.Point(673, 89);
            this.txtCantidadSacos.Name = "txtCantidadSacos";
            this.txtCantidadSacos.Size = new System.Drawing.Size(75, 20);
            this.txtCantidadSacos.TabIndex = 13;
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.Location = new System.Drawing.Point(14, 120);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Size = new System.Drawing.Size(70, 13);
            this.lblObservacion.TabIndex = 14;
            this.lblObservacion.Text = "Observación:";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new System.Drawing.Point(148, 117);
            this.txtObservacion.MaxLength = 250;
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(764, 20);
            this.txtObservacion.TabIndex = 15;
            // 
            // grpDetalleNota
            // 
            this.grpDetalleNota.Controls.Add(this.dgvDetalleNota);
            this.grpDetalleNota.Location = new System.Drawing.Point(12, 163);
            this.grpDetalleNota.Name = "grpDetalleNota";
            this.grpDetalleNota.Size = new System.Drawing.Size(926, 160);
            this.grpDetalleNota.TabIndex = 1;
            this.grpDetalleNota.TabStop = false;
            this.grpDetalleNota.Text = "Lotes de Producto Terminado Incluidos en la Nota de Transferencia";
            // 
            // dgvDetalleNota
            // 
            this.dgvDetalleNota.AllowUserToAddRows = false;
            this.dgvDetalleNota.AllowUserToDeleteRows = false;
            this.dgvDetalleNota.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalleNota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleNota.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetalleNota.Location = new System.Drawing.Point(3, 16);
            this.dgvDetalleNota.MultiSelect = false;
            this.dgvDetalleNota.Name = "dgvDetalleNota";
            this.dgvDetalleNota.ReadOnly = true;
            this.dgvDetalleNota.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalleNota.Size = new System.Drawing.Size(920, 141);
            this.dgvDetalleNota.TabIndex = 0;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 330);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 26);
            this.btnNuevo.TabIndex = 2;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(108, 330);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(155, 26);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Registrar Internamiento";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(269, 330);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(120, 26);
            this.btnAnular.TabIndex = 4;
            this.btnAnular.Text = "Anular Constancia";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(395, 330);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 26);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(748, 330);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 6;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(846, 330);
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
            this.grpListado.Controls.Add(this.dgvConstancias);
            this.grpListado.Location = new System.Drawing.Point(12, 363);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(926, 245);
            this.grpListado.TabIndex = 8;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Constancias de Internamiento";
            // 
            // dgvConstancias
            // 
            this.dgvConstancias.AllowUserToAddRows = false;
            this.dgvConstancias.AllowUserToDeleteRows = false;
            this.dgvConstancias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConstancias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConstancias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConstancias.Location = new System.Drawing.Point(3, 16);
            this.dgvConstancias.MultiSelect = false;
            this.dgvConstancias.Name = "dgvConstancias";
            this.dgvConstancias.ReadOnly = true;
            this.dgvConstancias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConstancias.Size = new System.Drawing.Size(920, 226);
            this.dgvConstancias.TabIndex = 0;
            this.dgvConstancias.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvConstancias_CellClick);
            // 
            // FrmConstanciaInternamiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.grpListado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAnular);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpDetalleNota);
            this.Controls.Add(this.grpDatos);
            this.Name = "FrmConstanciaInternamiento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Constancias de Internamiento en Almacén";
            this.Load += new System.EventHandler(this.FrmConstanciaInternamiento_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpDetalleNota.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleNota)).EndInit();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConstancias)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtIdConstancia;
        private System.Windows.Forms.Label lblNumeroConstancia;
        private System.Windows.Forms.TextBox txtNumeroConstancia;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblNotaTransferencia;
        private System.Windows.Forms.ComboBox cboNotaTransferencia;
        private System.Windows.Forms.Label lblSacosNota;
        private System.Windows.Forms.TextBox txtSacosNota;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.ComboBox cboUbicacion;
        private System.Windows.Forms.Label lblCantidadSacos;
        private System.Windows.Forms.TextBox txtCantidadSacos;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.GroupBox grpDetalleNota;
        private System.Windows.Forms.DataGridView dgvDetalleNota;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvConstancias;
    }
}
