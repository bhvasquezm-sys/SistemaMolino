namespace CapaPresentacion
{
    partial class FrmSolicitudMateriaPrima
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
            this.btnCalcularDosificacion = new System.Windows.Forms.Button();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.chkEsComplementaria = new System.Windows.Forms.CheckBox();
            this.txtVolumenObjetivo = new System.Windows.Forms.TextBox();
            this.lblVolumenObjetivo = new System.Windows.Forms.Label();
            this.cboFormula = new System.Windows.Forms.ComboBox();
            this.lblFormula = new System.Windows.Forms.Label();
            this.cboOrdenFabricacion = new System.Windows.Forms.ComboBox();
            this.lblOrdenFabricacion = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNumeroSolicitud = new System.Windows.Forms.TextBox();
            this.lblNumeroSolicitud = new System.Windows.Forms.Label();
            this.txtIdSolicitud = new System.Windows.Forms.TextBox();
            this.lblIdSolicitud = new System.Windows.Forms.Label();
            this.grpComplementaria = new System.Windows.Forms.GroupBox();
            this.btnQuitarInsumo = new System.Windows.Forms.Button();
            this.btnAgregarInsumo = new System.Windows.Forms.Button();
            this.txtCantidadComp = new System.Windows.Forms.TextBox();
            this.lblCantidadComp = new System.Windows.Forms.Label();
            this.cboInsumoComp = new System.Windows.Forms.ComboBox();
            this.lblInsumoComp = new System.Windows.Forms.Label();
            this.grpDetalle = new System.Windows.Forms.GroupBox();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvSolicitudes = new System.Windows.Forms.DataGridView();
            this.grpDatos.SuspendLayout();
            this.grpComplementaria.SuspendLayout();
            this.grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudes)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.btnCalcularDosificacion);
            this.grpDatos.Controls.Add(this.txtObservacion);
            this.grpDatos.Controls.Add(this.lblObservacion);
            this.grpDatos.Controls.Add(this.chkEsComplementaria);
            this.grpDatos.Controls.Add(this.txtVolumenObjetivo);
            this.grpDatos.Controls.Add(this.lblVolumenObjetivo);
            this.grpDatos.Controls.Add(this.cboFormula);
            this.grpDatos.Controls.Add(this.lblFormula);
            this.grpDatos.Controls.Add(this.cboOrdenFabricacion);
            this.grpDatos.Controls.Add(this.lblOrdenFabricacion);
            this.grpDatos.Controls.Add(this.txtEstado);
            this.grpDatos.Controls.Add(this.lblEstado);
            this.grpDatos.Controls.Add(this.txtNumeroSolicitud);
            this.grpDatos.Controls.Add(this.lblNumeroSolicitud);
            this.grpDatos.Controls.Add(this.txtIdSolicitud);
            this.grpDatos.Controls.Add(this.lblIdSolicitud);
            this.grpDatos.Location = new System.Drawing.Point(12, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(956, 125);
            this.grpDatos.TabIndex = 0;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Orden de Fabricación Confirmada y Fórmula Nutricional Vigente";
            // 
            // lblIdSolicitud
            // 
            this.lblIdSolicitud.AutoSize = true;
            this.lblIdSolicitud.Location = new System.Drawing.Point(14, 24);
            this.lblIdSolicitud.Name = "lblIdSolicitud";
            this.lblIdSolicitud.Size = new System.Drawing.Size(21, 13);
            this.lblIdSolicitud.TabIndex = 0;
            this.lblIdSolicitud.Text = "ID:";
            // 
            // txtIdSolicitud
            // 
            this.txtIdSolicitud.Location = new System.Drawing.Point(41, 21);
            this.txtIdSolicitud.Name = "txtIdSolicitud";
            this.txtIdSolicitud.ReadOnly = true;
            this.txtIdSolicitud.Size = new System.Drawing.Size(55, 20);
            this.txtIdSolicitud.TabIndex = 1;
            // 
            // lblNumeroSolicitud
            // 
            this.lblNumeroSolicitud.AutoSize = true;
            this.lblNumeroSolicitud.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroSolicitud.Name = "lblNumeroSolicitud";
            this.lblNumeroSolicitud.Size = new System.Drawing.Size(65, 13);
            this.lblNumeroSolicitud.TabIndex = 2;
            this.lblNumeroSolicitud.Text = "N° Solicitud:";
            // 
            // txtNumeroSolicitud
            // 
            this.txtNumeroSolicitud.Location = new System.Drawing.Point(179, 21);
            this.txtNumeroSolicitud.MaxLength = 25;
            this.txtNumeroSolicitud.Name = "txtNumeroSolicitud";
            this.txtNumeroSolicitud.Size = new System.Drawing.Size(110, 20);
            this.txtNumeroSolicitud.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(301, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(350, 21);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(115, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblOrdenFabricacion
            // 
            this.lblOrdenFabricacion.AutoSize = true;
            this.lblOrdenFabricacion.Location = new System.Drawing.Point(477, 24);
            this.lblOrdenFabricacion.Name = "lblOrdenFabricacion";
            this.lblOrdenFabricacion.Size = new System.Drawing.Size(63, 13);
            this.lblOrdenFabricacion.TabIndex = 6;
            this.lblOrdenFabricacion.Text = "Orden Fab.:";
            // 
            // cboOrdenFabricacion
            // 
            this.cboOrdenFabricacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrdenFabricacion.FormattingEnabled = true;
            this.cboOrdenFabricacion.Location = new System.Drawing.Point(546, 21);
            this.cboOrdenFabricacion.Name = "cboOrdenFabricacion";
            this.cboOrdenFabricacion.Size = new System.Drawing.Size(396, 21);
            this.cboOrdenFabricacion.TabIndex = 7;
            this.cboOrdenFabricacion.SelectedIndexChanged += new System.EventHandler(this.cboOrdenFabricacion_SelectedIndexChanged);
            // 
            // lblFormula
            // 
            this.lblFormula.AutoSize = true;
            this.lblFormula.Location = new System.Drawing.Point(14, 58);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(47, 13);
            this.lblFormula.TabIndex = 8;
            this.lblFormula.Text = "Fórmula:";
            // 
            // cboFormula
            // 
            this.cboFormula.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFormula.FormattingEnabled = true;
            this.cboFormula.Location = new System.Drawing.Point(95, 55);
            this.cboFormula.Name = "cboFormula";
            this.cboFormula.Size = new System.Drawing.Size(415, 21);
            this.cboFormula.TabIndex = 9;
            this.cboFormula.SelectedIndexChanged += new System.EventHandler(this.cboFormula_SelectedIndexChanged);
            // 
            // lblVolumenObjetivo
            // 
            this.lblVolumenObjetivo.AutoSize = true;
            this.lblVolumenObjetivo.Location = new System.Drawing.Point(522, 58);
            this.lblVolumenObjetivo.Name = "lblVolumenObjetivo";
            this.lblVolumenObjetivo.Size = new System.Drawing.Size(58, 13);
            this.lblVolumenObjetivo.TabIndex = 10;
            this.lblVolumenObjetivo.Text = "Obj. (TM):";
            // 
            // txtVolumenObjetivo
            // 
            this.txtVolumenObjetivo.Location = new System.Drawing.Point(586, 55);
            this.txtVolumenObjetivo.Name = "txtVolumenObjetivo";
            this.txtVolumenObjetivo.ReadOnly = true;
            this.txtVolumenObjetivo.Size = new System.Drawing.Size(70, 20);
            this.txtVolumenObjetivo.TabIndex = 11;
            // 
            // chkEsComplementaria
            // 
            this.chkEsComplementaria.AutoSize = true;
            this.chkEsComplementaria.Location = new System.Drawing.Point(668, 57);
            this.chkEsComplementaria.Name = "chkEsComplementaria";
            this.chkEsComplementaria.Size = new System.Drawing.Size(124, 17);
            this.chkEsComplementaria.TabIndex = 12;
            this.chkEsComplementaria.Text = "Solicitud complementaria";
            this.chkEsComplementaria.UseVisualStyleBackColor = true;
            this.chkEsComplementaria.CheckedChanged += new System.EventHandler(this.chkEsComplementaria_CheckedChanged);
            // 
            // btnCalcularDosificacion
            // 
            this.btnCalcularDosificacion.Location = new System.Drawing.Point(800, 53);
            this.btnCalcularDosificacion.Name = "btnCalcularDosificacion";
            this.btnCalcularDosificacion.Size = new System.Drawing.Size(142, 24);
            this.btnCalcularDosificacion.TabIndex = 15;
            this.btnCalcularDosificacion.Text = "Calcular Dosificación";
            this.btnCalcularDosificacion.UseVisualStyleBackColor = true;
            this.btnCalcularDosificacion.Click += new System.EventHandler(this.btnCalcularDosificacion_Click);
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.Location = new System.Drawing.Point(14, 92);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Size = new System.Drawing.Size(70, 13);
            this.lblObservacion.TabIndex = 13;
            this.lblObservacion.Text = "Observación:";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new System.Drawing.Point(95, 89);
            this.txtObservacion.MaxLength = 250;
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(847, 20);
            this.txtObservacion.TabIndex = 14;
            // 
            // grpComplementaria
            // 
            this.grpComplementaria.Controls.Add(this.btnQuitarInsumo);
            this.grpComplementaria.Controls.Add(this.btnAgregarInsumo);
            this.grpComplementaria.Controls.Add(this.txtCantidadComp);
            this.grpComplementaria.Controls.Add(this.lblCantidadComp);
            this.grpComplementaria.Controls.Add(this.cboInsumoComp);
            this.grpComplementaria.Controls.Add(this.lblInsumoComp);
            this.grpComplementaria.Location = new System.Drawing.Point(12, 143);
            this.grpComplementaria.Name = "grpComplementaria";
            this.grpComplementaria.Size = new System.Drawing.Size(956, 54);
            this.grpComplementaria.TabIndex = 1;
            this.grpComplementaria.TabStop = false;
            this.grpComplementaria.Text = "Detalle Manual (Solo cuando se marca Solicitud Complementaria por Faltante de Insumos)";
            // 
            // lblInsumoComp
            // 
            this.lblInsumoComp.AutoSize = true;
            this.lblInsumoComp.Location = new System.Drawing.Point(14, 23);
            this.lblInsumoComp.Name = "lblInsumoComp";
            this.lblInsumoComp.Size = new System.Drawing.Size(77, 13);
            this.lblInsumoComp.TabIndex = 0;
            this.lblInsumoComp.Text = "Materia Prima:";
            // 
            // cboInsumoComp
            // 
            this.cboInsumoComp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInsumoComp.FormattingEnabled = true;
            this.cboInsumoComp.Location = new System.Drawing.Point(97, 20);
            this.cboInsumoComp.Name = "cboInsumoComp";
            this.cboInsumoComp.Size = new System.Drawing.Size(340, 21);
            this.cboInsumoComp.TabIndex = 1;
            // 
            // lblCantidadComp
            // 
            this.lblCantidadComp.AutoSize = true;
            this.lblCantidadComp.Location = new System.Drawing.Point(449, 23);
            this.lblCantidadComp.Name = "lblCantidadComp";
            this.lblCantidadComp.Size = new System.Drawing.Size(61, 13);
            this.lblCantidadComp.TabIndex = 2;
            this.lblCantidadComp.Text = "Cant. (TM):";
            // 
            // txtCantidadComp
            // 
            this.txtCantidadComp.Location = new System.Drawing.Point(516, 20);
            this.txtCantidadComp.Name = "txtCantidadComp";
            this.txtCantidadComp.Size = new System.Drawing.Size(85, 20);
            this.txtCantidadComp.TabIndex = 3;
            // 
            // btnAgregarInsumo
            // 
            this.btnAgregarInsumo.Location = new System.Drawing.Point(613, 18);
            this.btnAgregarInsumo.Name = "btnAgregarInsumo";
            this.btnAgregarInsumo.Size = new System.Drawing.Size(85, 24);
            this.btnAgregarInsumo.TabIndex = 4;
            this.btnAgregarInsumo.Text = "Agregar";
            this.btnAgregarInsumo.UseVisualStyleBackColor = true;
            this.btnAgregarInsumo.Click += new System.EventHandler(this.btnAgregarInsumo_Click);
            // 
            // btnQuitarInsumo
            // 
            this.btnQuitarInsumo.Location = new System.Drawing.Point(704, 18);
            this.btnQuitarInsumo.Name = "btnQuitarInsumo";
            this.btnQuitarInsumo.Size = new System.Drawing.Size(85, 24);
            this.btnQuitarInsumo.TabIndex = 5;
            this.btnQuitarInsumo.Text = "Quitar";
            this.btnQuitarInsumo.UseVisualStyleBackColor = true;
            this.btnQuitarInsumo.Click += new System.EventHandler(this.btnQuitarInsumo_Click);
            // 
            // grpDetalle
            // 
            this.grpDetalle.Controls.Add(this.dgvDetalle);
            this.grpDetalle.Location = new System.Drawing.Point(12, 203);
            this.grpDetalle.Name = "grpDetalle";
            this.grpDetalle.Size = new System.Drawing.Size(956, 150);
            this.grpDetalle.TabIndex = 2;
            this.grpDetalle.TabStop = false;
            this.grpDetalle.Text = "Dosificación Calculada de Granos e Insumos (Toneladas y Kilogramos)";
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetalle.Location = new System.Drawing.Point(3, 16);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(950, 131);
            this.dgvDetalle.TabIndex = 0;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 360);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 26);
            this.btnNuevo.TabIndex = 3;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(108, 360);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(145, 26);
            this.btnRegistrar.TabIndex = 4;
            this.btnRegistrar.Text = "Registrar Solicitud MP";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(259, 360);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(110, 26);
            this.btnAnular.TabIndex = 5;
            this.btnAnular.Text = "Anular Solicitud";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(375, 360);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 26);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 360);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 7;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 360);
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
            this.grpListado.Controls.Add(this.dgvSolicitudes);
            this.grpListado.Location = new System.Drawing.Point(12, 392);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 256);
            this.grpListado.TabIndex = 9;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Solicitudes de Materia Prima";
            // 
            // dgvSolicitudes
            // 
            this.dgvSolicitudes.AllowUserToAddRows = false;
            this.dgvSolicitudes.AllowUserToDeleteRows = false;
            this.dgvSolicitudes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSolicitudes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSolicitudes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSolicitudes.Location = new System.Drawing.Point(3, 16);
            this.dgvSolicitudes.MultiSelect = false;
            this.dgvSolicitudes.Name = "dgvSolicitudes";
            this.dgvSolicitudes.ReadOnly = true;
            this.dgvSolicitudes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSolicitudes.Size = new System.Drawing.Size(950, 237);
            this.dgvSolicitudes.TabIndex = 0;
            this.dgvSolicitudes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSolicitudes_CellClick);
            // 
            // FrmSolicitudMateriaPrima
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
            this.Controls.Add(this.grpDetalle);
            this.Controls.Add(this.grpComplementaria);
            this.Controls.Add(this.grpDatos);
            this.Name = "FrmSolicitudMateriaPrima";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Solicitudes de Materia Prima para Planta";
            this.Load += new System.EventHandler(this.FrmSolicitudMateriaPrima_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpComplementaria.ResumeLayout(false);
            this.grpComplementaria.PerformLayout();
            this.grpDetalle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudes)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblIdSolicitud;
        private System.Windows.Forms.TextBox txtIdSolicitud;
        private System.Windows.Forms.Label lblNumeroSolicitud;
        private System.Windows.Forms.TextBox txtNumeroSolicitud;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblOrdenFabricacion;
        private System.Windows.Forms.ComboBox cboOrdenFabricacion;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.ComboBox cboFormula;
        private System.Windows.Forms.Label lblVolumenObjetivo;
        private System.Windows.Forms.TextBox txtVolumenObjetivo;
        private System.Windows.Forms.CheckBox chkEsComplementaria;
        private System.Windows.Forms.Button btnCalcularDosificacion;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.GroupBox grpComplementaria;
        private System.Windows.Forms.Label lblInsumoComp;
        private System.Windows.Forms.ComboBox cboInsumoComp;
        private System.Windows.Forms.Label lblCantidadComp;
        private System.Windows.Forms.TextBox txtCantidadComp;
        private System.Windows.Forms.Button btnAgregarInsumo;
        private System.Windows.Forms.Button btnQuitarInsumo;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvSolicitudes;
    }
}
