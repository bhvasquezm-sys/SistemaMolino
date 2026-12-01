namespace CapaPresentacion
{
    partial class FrmNotaTransferencia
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
            this.lblTotalSacos = new System.Windows.Forms.Label();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.btnQuitarLote = new System.Windows.Forms.Button();
            this.btnAgregarLote = new System.Windows.Forms.Button();
            this.cboLoteDisponible = new System.Windows.Forms.ComboBox();
            this.lblLoteDisponible = new System.Windows.Forms.Label();
            this.txtEstadoRecepcion = new System.Windows.Forms.TextBox();
            this.lblEstadoRecepcion = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNumeroNota = new System.Windows.Forms.TextBox();
            this.lblNumeroNota = new System.Windows.Forms.Label();
            this.txtIdNota = new System.Windows.Forms.TextBox();
            this.lblIdNota = new System.Windows.Forms.Label();
            this.grpRecepcionAlmacen = new System.Windows.Forms.GroupBox();
            this.btnDisconformidad = new System.Windows.Forms.Button();
            this.btnConformidad = new System.Windows.Forms.Button();
            this.txtObservacionAlmacen = new System.Windows.Forms.TextBox();
            this.lblObservacionAlmacen = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvNotas = new System.Windows.Forms.DataGridView();
            this.grpEmision.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.grpRecepcionAlmacen.SuspendLayout();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotas)).BeginInit();
            this.SuspendLayout();
            // 
            // grpEmision
            // 
            this.grpEmision.Controls.Add(this.lblTotalSacos);
            this.grpEmision.Controls.Add(this.dgvDetalle);
            this.grpEmision.Controls.Add(this.btnQuitarLote);
            this.grpEmision.Controls.Add(this.btnAgregarLote);
            this.grpEmision.Controls.Add(this.cboLoteDisponible);
            this.grpEmision.Controls.Add(this.lblLoteDisponible);
            this.grpEmision.Controls.Add(this.txtEstadoRecepcion);
            this.grpEmision.Controls.Add(this.lblEstadoRecepcion);
            this.grpEmision.Controls.Add(this.txtEstado);
            this.grpEmision.Controls.Add(this.lblEstado);
            this.grpEmision.Controls.Add(this.txtNumeroNota);
            this.grpEmision.Controls.Add(this.lblNumeroNota);
            this.grpEmision.Controls.Add(this.txtIdNota);
            this.grpEmision.Controls.Add(this.lblIdNota);
            this.grpEmision.Location = new System.Drawing.Point(12, 12);
            this.grpEmision.Name = "grpEmision";
            this.grpEmision.Size = new System.Drawing.Size(956, 208);
            this.grpEmision.TabIndex = 0;
            this.grpEmision.TabStop = false;
            this.grpEmision.Text = "Agrupación de Lotes Cerrados hacia Almacén";
            // 
            // lblIdNota
            // 
            this.lblIdNota.AutoSize = true;
            this.lblIdNota.Location = new System.Drawing.Point(14, 24);
            this.lblIdNota.Name = "lblIdNota";
            this.lblIdNota.Size = new System.Drawing.Size(21, 13);
            this.lblIdNota.TabIndex = 0;
            this.lblIdNota.Text = "ID:";
            // 
            // txtIdNota
            // 
            this.txtIdNota.Location = new System.Drawing.Point(41, 21);
            this.txtIdNota.Name = "txtIdNota";
            this.txtIdNota.ReadOnly = true;
            this.txtIdNota.Size = new System.Drawing.Size(55, 20);
            this.txtIdNota.TabIndex = 1;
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
            // txtNumeroNota
            // 
            this.txtNumeroNota.Location = new System.Drawing.Point(162, 21);
            this.txtNumeroNota.MaxLength = 25;
            this.txtNumeroNota.Name = "txtNumeroNota";
            this.txtNumeroNota.Size = new System.Drawing.Size(120, 20);
            this.txtNumeroNota.TabIndex = 3;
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
            this.txtEstado.Size = new System.Drawing.Size(125, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblEstadoRecepcion
            // 
            this.lblEstadoRecepcion.AutoSize = true;
            this.lblEstadoRecepcion.Location = new System.Drawing.Point(480, 24);
            this.lblEstadoRecepcion.Name = "lblEstadoRecepcion";
            this.lblEstadoRecepcion.Size = new System.Drawing.Size(102, 13);
            this.lblEstadoRecepcion.TabIndex = 6;
            this.lblEstadoRecepcion.Text = "Recepción Almacén:";
            // 
            // txtEstadoRecepcion
            // 
            this.txtEstadoRecepcion.Location = new System.Drawing.Point(588, 21);
            this.txtEstadoRecepcion.Name = "txtEstadoRecepcion";
            this.txtEstadoRecepcion.ReadOnly = true;
            this.txtEstadoRecepcion.Size = new System.Drawing.Size(130, 20);
            this.txtEstadoRecepcion.TabIndex = 7;
            // 
            // lblLoteDisponible
            // 
            this.lblLoteDisponible.AutoSize = true;
            this.lblLoteDisponible.Location = new System.Drawing.Point(14, 58);
            this.lblLoteDisponible.Name = "lblLoteDisponible";
            this.lblLoteDisponible.Size = new System.Drawing.Size(96, 13);
            this.lblLoteDisponible.TabIndex = 8;
            this.lblLoteDisponible.Text = "Lote Cerrado Disp.:";
            // 
            // cboLoteDisponible
            // 
            this.cboLoteDisponible.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoteDisponible.FormattingEnabled = true;
            this.cboLoteDisponible.Location = new System.Drawing.Point(116, 55);
            this.cboLoteDisponible.Name = "cboLoteDisponible";
            this.cboLoteDisponible.Size = new System.Drawing.Size(630, 21);
            this.cboLoteDisponible.TabIndex = 9;
            // 
            // btnAgregarLote
            // 
            this.btnAgregarLote.Location = new System.Drawing.Point(756, 53);
            this.btnAgregarLote.Name = "btnAgregarLote";
            this.btnAgregarLote.Size = new System.Drawing.Size(90, 24);
            this.btnAgregarLote.TabIndex = 10;
            this.btnAgregarLote.Text = "Agregar Lote";
            this.btnAgregarLote.UseVisualStyleBackColor = true;
            this.btnAgregarLote.Click += new System.EventHandler(this.btnAgregarLote_Click);
            // 
            // btnQuitarLote
            // 
            this.btnQuitarLote.Location = new System.Drawing.Point(852, 53);
            this.btnQuitarLote.Name = "btnQuitarLote";
            this.btnQuitarLote.Size = new System.Drawing.Size(90, 24);
            this.btnQuitarLote.TabIndex = 11;
            this.btnQuitarLote.Text = "Quitar Lote";
            this.btnQuitarLote.UseVisualStyleBackColor = true;
            this.btnQuitarLote.Click += new System.EventHandler(this.btnQuitarLote_Click);
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Location = new System.Drawing.Point(14, 84);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(928, 98);
            this.dgvDetalle.TabIndex = 12;
            // 
            // lblTotalSacos
            // 
            this.lblTotalSacos.AutoSize = true;
            this.lblTotalSacos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSacos.Location = new System.Drawing.Point(14, 187);
            this.lblTotalSacos.Name = "lblTotalSacos";
            this.lblTotalSacos.Size = new System.Drawing.Size(166, 13);
            this.lblTotalSacos.TabIndex = 13;
            this.lblTotalSacos.Text = "Total Sacos Agrupados: 0";
            // 
            // grpRecepcionAlmacen
            // 
            this.grpRecepcionAlmacen.Controls.Add(this.btnDisconformidad);
            this.grpRecepcionAlmacen.Controls.Add(this.btnConformidad);
            this.grpRecepcionAlmacen.Controls.Add(this.txtObservacionAlmacen);
            this.grpRecepcionAlmacen.Controls.Add(this.lblObservacionAlmacen);
            this.grpRecepcionAlmacen.Location = new System.Drawing.Point(12, 226);
            this.grpRecepcionAlmacen.Name = "grpRecepcionAlmacen";
            this.grpRecepcionAlmacen.Size = new System.Drawing.Size(956, 62);
            this.grpRecepcionAlmacen.TabIndex = 1;
            this.grpRecepcionAlmacen.TabStop = false;
            this.grpRecepcionAlmacen.Text = "Validación de Recepción por Encargado de Almacén (Conformidad / Disconformidad)";
            // 
            // lblObservacionAlmacen
            // 
            this.lblObservacionAlmacen.AutoSize = true;
            this.lblObservacionAlmacen.Location = new System.Drawing.Point(14, 26);
            this.lblObservacionAlmacen.Name = "lblObservacionAlmacen";
            this.lblObservacionAlmacen.Size = new System.Drawing.Size(113, 13);
            this.lblObservacionAlmacen.TabIndex = 0;
            this.lblObservacionAlmacen.Text = "Observación Almacén:";
            // 
            // txtObservacionAlmacen
            // 
            this.txtObservacionAlmacen.Location = new System.Drawing.Point(133, 23);
            this.txtObservacionAlmacen.MaxLength = 300;
            this.txtObservacionAlmacen.Name = "txtObservacionAlmacen";
            this.txtObservacionAlmacen.Size = new System.Drawing.Size(445, 20);
            this.txtObservacionAlmacen.TabIndex = 1;
            // 
            // btnConformidad
            // 
            this.btnConformidad.Location = new System.Drawing.Point(588, 21);
            this.btnConformidad.Name = "btnConformidad";
            this.btnConformidad.Size = new System.Drawing.Size(165, 24);
            this.btnConformidad.TabIndex = 2;
            this.btnConformidad.Text = "Registrar Conformidad";
            this.btnConformidad.UseVisualStyleBackColor = true;
            this.btnConformidad.Click += new System.EventHandler(this.btnConformidad_Click);
            // 
            // btnDisconformidad
            // 
            this.btnDisconformidad.Location = new System.Drawing.Point(759, 21);
            this.btnDisconformidad.Name = "btnDisconformidad";
            this.btnDisconformidad.Size = new System.Drawing.Size(183, 24);
            this.btnDisconformidad.TabIndex = 3;
            this.btnDisconformidad.Text = "Registrar Disconformidad";
            this.btnDisconformidad.UseVisualStyleBackColor = true;
            this.btnDisconformidad.Click += new System.EventHandler(this.btnDisconformidad_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 295);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 26);
            this.btnNuevo.TabIndex = 2;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(108, 295);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(165, 26);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Registrar Transferencia";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(279, 295);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(105, 26);
            this.btnAnular.TabIndex = 4;
            this.btnAnular.Text = "Anular Nota";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(390, 295);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 26);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 295);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 6;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 295);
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
            this.grpListado.Controls.Add(this.dgvNotas);
            this.grpListado.Location = new System.Drawing.Point(12, 328);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 320);
            this.grpListado.TabIndex = 8;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Notas de Transferencia Interna (clic para validar recepción en Almacén o anular)";
            // 
            // dgvNotas
            // 
            this.dgvNotas.AllowUserToAddRows = false;
            this.dgvNotas.AllowUserToDeleteRows = false;
            this.dgvNotas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNotas.Location = new System.Drawing.Point(3, 16);
            this.dgvNotas.MultiSelect = false;
            this.dgvNotas.Name = "dgvNotas";
            this.dgvNotas.ReadOnly = true;
            this.dgvNotas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotas.Size = new System.Drawing.Size(950, 301);
            this.dgvNotas.TabIndex = 0;
            this.dgvNotas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotas_CellClick);
            // 
            // FrmNotaTransferencia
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
            this.Controls.Add(this.grpRecepcionAlmacen);
            this.Controls.Add(this.grpEmision);
            this.Name = "FrmNotaTransferencia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Notas de Transferencia Interna a Almacén";
            this.Load += new System.EventHandler(this.FrmNotaTransferencia_Load);
            this.grpEmision.ResumeLayout(false);
            this.grpEmision.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.grpRecepcionAlmacen.ResumeLayout(false);
            this.grpRecepcionAlmacen.PerformLayout();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotas)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpEmision;
        private System.Windows.Forms.Label lblIdNota;
        private System.Windows.Forms.TextBox txtIdNota;
        private System.Windows.Forms.Label lblNumeroNota;
        private System.Windows.Forms.TextBox txtNumeroNota;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblEstadoRecepcion;
        private System.Windows.Forms.TextBox txtEstadoRecepcion;
        private System.Windows.Forms.Label lblLoteDisponible;
        private System.Windows.Forms.ComboBox cboLoteDisponible;
        private System.Windows.Forms.Button btnAgregarLote;
        private System.Windows.Forms.Button btnQuitarLote;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.Label lblTotalSacos;
        private System.Windows.Forms.GroupBox grpRecepcionAlmacen;
        private System.Windows.Forms.Label lblObservacionAlmacen;
        private System.Windows.Forms.TextBox txtObservacionAlmacen;
        private System.Windows.Forms.Button btnConformidad;
        private System.Windows.Forms.Button btnDisconformidad;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvNotas;
    }
}
