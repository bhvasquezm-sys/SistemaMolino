namespace CapaPresentacion
{
    partial class FrmSalidaAbastecimiento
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
            this.grpSolicitud = new System.Windows.Forms.GroupBox();
            this.txtObservacionAlerta = new System.Windows.Forms.TextBox();
            this.lblObservacionAlerta = new System.Windows.Forms.Label();
            this.txtEstadoSolicitud = new System.Windows.Forms.TextBox();
            this.lblEstadoSolicitud = new System.Windows.Forms.Label();
            this.txtVolumenObjetivo = new System.Windows.Forms.TextBox();
            this.lblVolumen = new System.Windows.Forms.Label();
            this.txtFormula = new System.Windows.Forms.TextBox();
            this.lblFormula = new System.Windows.Forms.Label();
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.lblProducto = new System.Windows.Forms.Label();
            this.txtOrdenFabricacion = new System.Windows.Forms.TextBox();
            this.lblOrdenFab = new System.Windows.Forms.Label();
            this.cboSolicitudMP = new System.Windows.Forms.ComboBox();
            this.lblSolicitudMP = new System.Windows.Forms.Label();
            this.txtEstadoSalida = new System.Windows.Forms.TextBox();
            this.lblEstadoSalida = new System.Windows.Forms.Label();
            this.txtNumeroSalida = new System.Windows.Forms.TextBox();
            this.lblNumeroSalida = new System.Windows.Forms.Label();
            this.txtIdSalida = new System.Windows.Forms.TextBox();
            this.lblIdSalida = new System.Windows.Forms.Label();
            this.grpRequerimientos = new System.Windows.Forms.GroupBox();
            this.dgvRequerimientos = new System.Windows.Forms.DataGridView();
            this.grpLotesConsumidos = new System.Windows.Forms.GroupBox();
            this.dgvLotesConsumidos = new System.Windows.Forms.DataGridView();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnValidarStock = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblEstadoStock = new System.Windows.Forms.Label();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvSalidas = new System.Windows.Forms.DataGridView();
            this.grpSolicitud.SuspendLayout();
            this.grpRequerimientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequerimientos)).BeginInit();
            this.grpLotesConsumidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotesConsumidos)).BeginInit();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalidas)).BeginInit();
            this.SuspendLayout();
            // 
            // grpSolicitud
            // 
            this.grpSolicitud.Controls.Add(this.txtObservacionAlerta);
            this.grpSolicitud.Controls.Add(this.lblObservacionAlerta);
            this.grpSolicitud.Controls.Add(this.txtEstadoSolicitud);
            this.grpSolicitud.Controls.Add(this.lblEstadoSolicitud);
            this.grpSolicitud.Controls.Add(this.txtVolumenObjetivo);
            this.grpSolicitud.Controls.Add(this.lblVolumen);
            this.grpSolicitud.Controls.Add(this.txtFormula);
            this.grpSolicitud.Controls.Add(this.lblFormula);
            this.grpSolicitud.Controls.Add(this.txtProducto);
            this.grpSolicitud.Controls.Add(this.lblProducto);
            this.grpSolicitud.Controls.Add(this.txtOrdenFabricacion);
            this.grpSolicitud.Controls.Add(this.lblOrdenFab);
            this.grpSolicitud.Controls.Add(this.cboSolicitudMP);
            this.grpSolicitud.Controls.Add(this.lblSolicitudMP);
            this.grpSolicitud.Controls.Add(this.txtEstadoSalida);
            this.grpSolicitud.Controls.Add(this.lblEstadoSalida);
            this.grpSolicitud.Controls.Add(this.txtNumeroSalida);
            this.grpSolicitud.Controls.Add(this.lblNumeroSalida);
            this.grpSolicitud.Controls.Add(this.txtIdSalida);
            this.grpSolicitud.Controls.Add(this.lblIdSalida);
            this.grpSolicitud.Location = new System.Drawing.Point(12, 12);
            this.grpSolicitud.Name = "grpSolicitud";
            this.grpSolicitud.Size = new System.Drawing.Size(956, 145);
            this.grpSolicitud.TabIndex = 0;
            this.grpSolicitud.TabStop = false;
            this.grpSolicitud.Text = "Solicitud de Materia Prima y Datos de Salida FIFO";
            // 
            // lblIdSalida
            // 
            this.lblIdSalida.AutoSize = true;
            this.lblIdSalida.Location = new System.Drawing.Point(14, 24);
            this.lblIdSalida.Name = "lblIdSalida";
            this.lblIdSalida.Size = new System.Drawing.Size(21, 13);
            this.lblIdSalida.TabIndex = 0;
            this.lblIdSalida.Text = "ID:";
            // 
            // txtIdSalida
            // 
            this.txtIdSalida.Location = new System.Drawing.Point(41, 21);
            this.txtIdSalida.Name = "txtIdSalida";
            this.txtIdSalida.ReadOnly = true;
            this.txtIdSalida.Size = new System.Drawing.Size(55, 20);
            this.txtIdSalida.TabIndex = 1;
            // 
            // lblNumeroSalida
            // 
            this.lblNumeroSalida.AutoSize = true;
            this.lblNumeroSalida.Location = new System.Drawing.Point(108, 24);
            this.lblNumeroSalida.Name = "lblNumeroSalida";
            this.lblNumeroSalida.Size = new System.Drawing.Size(54, 13);
            this.lblNumeroSalida.TabIndex = 2;
            this.lblNumeroSalida.Text = "N° Salida:";
            // 
            // txtNumeroSalida
            // 
            this.txtNumeroSalida.Location = new System.Drawing.Point(168, 21);
            this.txtNumeroSalida.MaxLength = 25;
            this.txtNumeroSalida.Name = "txtNumeroSalida";
            this.txtNumeroSalida.Size = new System.Drawing.Size(115, 20);
            this.txtNumeroSalida.TabIndex = 3;
            // 
            // lblEstadoSalida
            // 
            this.lblEstadoSalida.AutoSize = true;
            this.lblEstadoSalida.Location = new System.Drawing.Point(295, 24);
            this.lblEstadoSalida.Name = "lblEstadoSalida";
            this.lblEstadoSalida.Size = new System.Drawing.Size(43, 13);
            this.lblEstadoSalida.TabIndex = 4;
            this.lblEstadoSalida.Text = "Estado:";
            // 
            // txtEstadoSalida
            // 
            this.txtEstadoSalida.Location = new System.Drawing.Point(344, 21);
            this.txtEstadoSalida.Name = "txtEstadoSalida";
            this.txtEstadoSalida.ReadOnly = true;
            this.txtEstadoSalida.Size = new System.Drawing.Size(130, 20);
            this.txtEstadoSalida.TabIndex = 5;
            // 
            // lblSolicitudMP
            // 
            this.lblSolicitudMP.AutoSize = true;
            this.lblSolicitudMP.Location = new System.Drawing.Point(486, 24);
            this.lblSolicitudMP.Name = "lblSolicitudMP";
            this.lblSolicitudMP.Size = new System.Drawing.Size(70, 13);
            this.lblSolicitudMP.TabIndex = 6;
            this.lblSolicitudMP.Text = "Solicitud MP:";
            // 
            // cboSolicitudMP
            // 
            this.cboSolicitudMP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSolicitudMP.FormattingEnabled = true;
            this.cboSolicitudMP.Location = new System.Drawing.Point(562, 21);
            this.cboSolicitudMP.Name = "cboSolicitudMP";
            this.cboSolicitudMP.Size = new System.Drawing.Size(380, 21);
            this.cboSolicitudMP.TabIndex = 7;
            this.cboSolicitudMP.SelectedIndexChanged += new System.EventHandler(this.cboSolicitudMP_SelectedIndexChanged);
            // 
            // lblOrdenFab
            // 
            this.lblOrdenFab.AutoSize = true;
            this.lblOrdenFab.Location = new System.Drawing.Point(14, 58);
            this.lblOrdenFab.Name = "lblOrdenFab";
            this.lblOrdenFab.Size = new System.Drawing.Size(63, 13);
            this.lblOrdenFab.TabIndex = 8;
            this.lblOrdenFab.Text = "Orden Fab.:";
            // 
            // txtOrdenFabricacion
            // 
            this.txtOrdenFabricacion.Location = new System.Drawing.Point(83, 55);
            this.txtOrdenFabricacion.Name = "txtOrdenFabricacion";
            this.txtOrdenFabricacion.ReadOnly = true;
            this.txtOrdenFabricacion.Size = new System.Drawing.Size(115, 20);
            this.txtOrdenFabricacion.TabIndex = 9;
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.Location = new System.Drawing.Point(210, 58);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(53, 13);
            this.lblProducto.TabIndex = 10;
            this.lblProducto.Text = "Producto:";
            // 
            // txtProducto
            // 
            this.txtProducto.Location = new System.Drawing.Point(269, 55);
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.ReadOnly = true;
            this.txtProducto.Size = new System.Drawing.Size(205, 20);
            this.txtProducto.TabIndex = 11;
            // 
            // lblFormula
            // 
            this.lblFormula.AutoSize = true;
            this.lblFormula.Location = new System.Drawing.Point(486, 58);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(47, 13);
            this.lblFormula.TabIndex = 12;
            this.lblFormula.Text = "Fórmula:";
            // 
            // txtFormula
            // 
            this.txtFormula.Location = new System.Drawing.Point(539, 55);
            this.txtFormula.Name = "txtFormula";
            this.txtFormula.ReadOnly = true;
            this.txtFormula.Size = new System.Drawing.Size(200, 20);
            this.txtFormula.TabIndex = 13;
            // 
            // lblVolumen
            // 
            this.lblVolumen.AutoSize = true;
            this.lblVolumen.Location = new System.Drawing.Point(751, 58);
            this.lblVolumen.Name = "lblVolumen";
            this.lblVolumen.Size = new System.Drawing.Size(50, 13);
            this.lblVolumen.TabIndex = 14;
            this.lblVolumen.Text = "Vol. (TM):";
            // 
            // txtVolumenObjetivo
            // 
            this.txtVolumenObjetivo.Location = new System.Drawing.Point(807, 55);
            this.txtVolumenObjetivo.Name = "txtVolumenObjetivo";
            this.txtVolumenObjetivo.ReadOnly = true;
            this.txtVolumenObjetivo.Size = new System.Drawing.Size(55, 20);
            this.txtVolumenObjetivo.TabIndex = 15;
            // 
            // lblEstadoSolicitud
            // 
            this.lblEstadoSolicitud.AutoSize = true;
            this.lblEstadoSolicitud.Location = new System.Drawing.Point(14, 92);
            this.lblEstadoSolicitud.Name = "lblEstadoSolicitud";
            this.lblEstadoSolicitud.Size = new System.Drawing.Size(64, 13);
            this.lblEstadoSolicitud.TabIndex = 16;
            this.lblEstadoSolicitud.Text = "Est. Solic.:";
            // 
            // txtEstadoSolicitud
            // 
            this.txtEstadoSolicitud.Location = new System.Drawing.Point(83, 89);
            this.txtEstadoSolicitud.Name = "txtEstadoSolicitud";
            this.txtEstadoSolicitud.ReadOnly = true;
            this.txtEstadoSolicitud.Size = new System.Drawing.Size(115, 20);
            this.txtEstadoSolicitud.TabIndex = 17;
            // 
            // lblObservacionAlerta
            // 
            this.lblObservacionAlerta.AutoSize = true;
            this.lblObservacionAlerta.Location = new System.Drawing.Point(210, 92);
            this.lblObservacionAlerta.Name = "lblObservacionAlerta";
            this.lblObservacionAlerta.Size = new System.Drawing.Size(96, 13);
            this.lblObservacionAlerta.TabIndex = 18;
            this.lblObservacionAlerta.Text = "Obs. / Alerta Stock:";
            // 
            // txtObservacionAlerta
            // 
            this.txtObservacionAlerta.Location = new System.Drawing.Point(312, 89);
            this.txtObservacionAlerta.Name = "txtObservacionAlerta";
            this.txtObservacionAlerta.ReadOnly = true;
            this.txtObservacionAlerta.Size = new System.Drawing.Size(630, 20);
            this.txtObservacionAlerta.TabIndex = 19;
            // 
            // grpRequerimientos
            // 
            this.grpRequerimientos.Controls.Add(this.dgvRequerimientos);
            this.grpRequerimientos.Location = new System.Drawing.Point(12, 163);
            this.grpRequerimientos.Name = "grpRequerimientos";
            this.grpRequerimientos.Size = new System.Drawing.Size(446, 185);
            this.grpRequerimientos.TabIndex = 1;
            this.grpRequerimientos.TabStop = false;
            this.grpRequerimientos.Text = "Insumos Requeridos por la Solicitud";
            // 
            // dgvRequerimientos
            // 
            this.dgvRequerimientos.AllowUserToAddRows = false;
            this.dgvRequerimientos.AllowUserToDeleteRows = false;
            this.dgvRequerimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequerimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequerimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRequerimientos.Location = new System.Drawing.Point(3, 16);
            this.dgvRequerimientos.MultiSelect = false;
            this.dgvRequerimientos.Name = "dgvRequerimientos";
            this.dgvRequerimientos.ReadOnly = true;
            this.dgvRequerimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequerimientos.Size = new System.Drawing.Size(440, 166);
            this.dgvRequerimientos.TabIndex = 0;
            // 
            // grpLotesConsumidos
            // 
            this.grpLotesConsumidos.Controls.Add(this.dgvLotesConsumidos);
            this.grpLotesConsumidos.Location = new System.Drawing.Point(466, 163);
            this.grpLotesConsumidos.Name = "grpLotesConsumidos";
            this.grpLotesConsumidos.Size = new System.Drawing.Size(502, 185);
            this.grpLotesConsumidos.TabIndex = 2;
            this.grpLotesConsumidos.TabStop = false;
            this.grpLotesConsumidos.Text = "Detalle de Lotes Consumidos (Prioridad FIFO - Lotes Más Antiguos)";
            // 
            // dgvLotesConsumidos
            // 
            this.dgvLotesConsumidos.AllowUserToAddRows = false;
            this.dgvLotesConsumidos.AllowUserToDeleteRows = false;
            this.dgvLotesConsumidos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLotesConsumidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLotesConsumidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLotesConsumidos.Location = new System.Drawing.Point(3, 16);
            this.dgvLotesConsumidos.MultiSelect = false;
            this.dgvLotesConsumidos.Name = "dgvLotesConsumidos";
            this.dgvLotesConsumidos.ReadOnly = true;
            this.dgvLotesConsumidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLotesConsumidos.Size = new System.Drawing.Size(496, 166);
            this.dgvLotesConsumidos.TabIndex = 0;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 355);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(86, 26);
            this.btnNuevo.TabIndex = 3;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnValidarStock
            // 
            this.btnValidarStock.Location = new System.Drawing.Point(104, 355);
            this.btnValidarStock.Name = "btnValidarStock";
            this.btnValidarStock.Size = new System.Drawing.Size(115, 26);
            this.btnValidarStock.TabIndex = 4;
            this.btnValidarStock.Text = "Validar Stock";
            this.btnValidarStock.UseVisualStyleBackColor = true;
            this.btnValidarStock.Click += new System.EventHandler(this.btnValidarStock_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(225, 355);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(140, 26);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Ejecutar Salida FIFO";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(371, 355);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(100, 26);
            this.btnAnular.TabIndex = 6;
            this.btnAnular.Text = "Anular Salida";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(477, 355);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 26);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // lblEstadoStock
            // 
            this.lblEstadoStock.AutoSize = true;
            this.lblEstadoStock.Location = new System.Drawing.Point(570, 362);
            this.lblEstadoStock.Name = "lblEstadoStock";
            this.lblEstadoStock.Size = new System.Drawing.Size(140, 13);
            this.lblEstadoStock.TabIndex = 8;
            this.lblEstadoStock.Text = "Stock: pendiente de validar";
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 355);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 9;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 355);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(92, 26);
            this.btnSalir.TabIndex = 10;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // grpListado
            // 
            this.grpListado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpListado.Controls.Add(this.dgvSalidas);
            this.grpListado.Location = new System.Drawing.Point(12, 388);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 260);
            this.grpListado.TabIndex = 11;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Salidas de Abastecimiento (clic para ver lotes consumidos FIFO / anular)";
            // 
            // dgvSalidas
            // 
            this.dgvSalidas.AllowUserToAddRows = false;
            this.dgvSalidas.AllowUserToDeleteRows = false;
            this.dgvSalidas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSalidas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalidas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalidas.Location = new System.Drawing.Point(3, 16);
            this.dgvSalidas.MultiSelect = false;
            this.dgvSalidas.Name = "dgvSalidas";
            this.dgvSalidas.ReadOnly = true;
            this.dgvSalidas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSalidas.Size = new System.Drawing.Size(950, 241);
            this.dgvSalidas.TabIndex = 0;
            this.dgvSalidas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSalidas_CellClick);
            // 
            // FrmSalidaAbastecimiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 660);
            this.Controls.Add(this.grpListado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.lblEstadoStock);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAnular);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnValidarStock);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpLotesConsumidos);
            this.Controls.Add(this.grpRequerimientos);
            this.Controls.Add(this.grpSolicitud);
            this.Name = "FrmSalidaAbastecimiento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Salidas de Abastecimiento de Materia Prima (FIFO)";
            this.Load += new System.EventHandler(this.FrmSalidaAbastecimiento_Load);
            this.grpSolicitud.ResumeLayout(false);
            this.grpSolicitud.PerformLayout();
            this.grpRequerimientos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequerimientos)).EndInit();
            this.grpLotesConsumidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotesConsumidos)).EndInit();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalidas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpSolicitud;
        private System.Windows.Forms.Label lblIdSalida;
        private System.Windows.Forms.TextBox txtIdSalida;
        private System.Windows.Forms.Label lblNumeroSalida;
        private System.Windows.Forms.TextBox txtNumeroSalida;
        private System.Windows.Forms.Label lblEstadoSalida;
        private System.Windows.Forms.TextBox txtEstadoSalida;
        private System.Windows.Forms.Label lblSolicitudMP;
        private System.Windows.Forms.ComboBox cboSolicitudMP;
        private System.Windows.Forms.Label lblOrdenFab;
        private System.Windows.Forms.TextBox txtOrdenFabricacion;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.TextBox txtFormula;
        private System.Windows.Forms.Label lblVolumen;
        private System.Windows.Forms.TextBox txtVolumenObjetivo;
        private System.Windows.Forms.Label lblEstadoSolicitud;
        private System.Windows.Forms.TextBox txtEstadoSolicitud;
        private System.Windows.Forms.Label lblObservacionAlerta;
        private System.Windows.Forms.TextBox txtObservacionAlerta;
        private System.Windows.Forms.GroupBox grpRequerimientos;
        private System.Windows.Forms.DataGridView dgvRequerimientos;
        private System.Windows.Forms.GroupBox grpLotesConsumidos;
        private System.Windows.Forms.DataGridView dgvLotesConsumidos;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnValidarStock;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblEstadoStock;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvSalidas;
    }
}
