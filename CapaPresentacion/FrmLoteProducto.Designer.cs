namespace CapaPresentacion
{
    partial class FrmLoteProducto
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
            this.txtCantidadSacos = new System.Windows.Forms.TextBox();
            this.lblCantidadSacos = new System.Windows.Forms.Label();
            this.txtTemperatura = new System.Windows.Forms.TextBox();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.chkInsumosCompletos = new System.Windows.Forms.CheckBox();
            this.txtCobertura = new System.Windows.Forms.TextBox();
            this.lblCobertura = new System.Windows.Forms.Label();
            this.cboOperario = new System.Windows.Forms.ComboBox();
            this.lblOperario = new System.Windows.Forms.Label();
            this.cboSalida = new System.Windows.Forms.ComboBox();
            this.lblSalida = new System.Windows.Forms.Label();
            this.cboOrdenFabricacion = new System.Windows.Forms.ComboBox();
            this.lblOrdenFabricacion = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtCodigoLote = new System.Windows.Forms.TextBox();
            this.lblCodigoLote = new System.Windows.Forms.Label();
            this.txtIdLote = new System.Windows.Forms.TextBox();
            this.lblIdLote = new System.Windows.Forms.Label();
            this.grpComplementaria = new System.Windows.Forms.GroupBox();
            this.btnGenerarComplementaria = new System.Windows.Forms.Button();
            this.txtToneladasFaltantes = new System.Windows.Forms.TextBox();
            this.lblToneladasFaltantes = new System.Windows.Forms.Label();
            this.cboInsumoFaltante = new System.Windows.Forms.ComboBox();
            this.lblInsumoFaltante = new System.Windows.Forms.Label();
            this.grpConsumos = new System.Windows.Forms.GroupBox();
            this.dgvConsumos = new System.Windows.Forms.DataGridView();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpListado = new System.Windows.Forms.GroupBox();
            this.dgvLotes = new System.Windows.Forms.DataGridView();
            this.grpDatos.SuspendLayout();
            this.grpComplementaria.SuspendLayout();
            this.grpConsumos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsumos)).BeginInit();
            this.grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.txtCantidadSacos);
            this.grpDatos.Controls.Add(this.lblCantidadSacos);
            this.grpDatos.Controls.Add(this.txtTemperatura);
            this.grpDatos.Controls.Add(this.lblTemperatura);
            this.grpDatos.Controls.Add(this.chkInsumosCompletos);
            this.grpDatos.Controls.Add(this.txtCobertura);
            this.grpDatos.Controls.Add(this.lblCobertura);
            this.grpDatos.Controls.Add(this.cboOperario);
            this.grpDatos.Controls.Add(this.lblOperario);
            this.grpDatos.Controls.Add(this.cboSalida);
            this.grpDatos.Controls.Add(this.lblSalida);
            this.grpDatos.Controls.Add(this.cboOrdenFabricacion);
            this.grpDatos.Controls.Add(this.lblOrdenFabricacion);
            this.grpDatos.Controls.Add(this.txtEstado);
            this.grpDatos.Controls.Add(this.lblEstado);
            this.grpDatos.Controls.Add(this.txtCodigoLote);
            this.grpDatos.Controls.Add(this.lblCodigoLote);
            this.grpDatos.Controls.Add(this.txtIdLote);
            this.grpDatos.Controls.Add(this.lblIdLote);
            this.grpDatos.Location = new System.Drawing.Point(12, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(956, 152);
            this.grpDatos.TabIndex = 0;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Registro y Cierre de Lote de Producto (Control Térmico: 80.00 °C a 85.00 °C)";
            // 
            // lblIdLote
            // 
            this.lblIdLote.AutoSize = true;
            this.lblIdLote.Location = new System.Drawing.Point(14, 24);
            this.lblIdLote.Name = "lblIdLote";
            this.lblIdLote.Size = new System.Drawing.Size(21, 13);
            this.lblIdLote.TabIndex = 0;
            this.lblIdLote.Text = "ID:";
            // 
            // txtIdLote
            // 
            this.txtIdLote.Location = new System.Drawing.Point(41, 21);
            this.txtIdLote.Name = "txtIdLote";
            this.txtIdLote.ReadOnly = true;
            this.txtIdLote.Size = new System.Drawing.Size(55, 20);
            this.txtIdLote.TabIndex = 1;
            // 
            // lblCodigoLote
            // 
            this.lblCodigoLote.AutoSize = true;
            this.lblCodigoLote.Location = new System.Drawing.Point(108, 24);
            this.lblCodigoLote.Name = "lblCodigoLote";
            this.lblCodigoLote.Size = new System.Drawing.Size(57, 13);
            this.lblCodigoLote.TabIndex = 2;
            this.lblCodigoLote.Text = "Cód. Lote:";
            // 
            // txtCodigoLote
            // 
            this.txtCodigoLote.Location = new System.Drawing.Point(171, 21);
            this.txtCodigoLote.MaxLength = 30;
            this.txtCodigoLote.Name = "txtCodigoLote";
            this.txtCodigoLote.Size = new System.Drawing.Size(115, 20);
            this.txtCodigoLote.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(298, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(347, 21);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(115, 20);
            this.txtEstado.TabIndex = 5;
            // 
            // lblOrdenFabricacion
            // 
            this.lblOrdenFabricacion.AutoSize = true;
            this.lblOrdenFabricacion.Location = new System.Drawing.Point(474, 24);
            this.lblOrdenFabricacion.Name = "lblOrdenFabricacion";
            this.lblOrdenFabricacion.Size = new System.Drawing.Size(63, 13);
            this.lblOrdenFabricacion.TabIndex = 6;
            this.lblOrdenFabricacion.Text = "Orden Fab.:";
            // 
            // cboOrdenFabricacion
            // 
            this.cboOrdenFabricacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrdenFabricacion.FormattingEnabled = true;
            this.cboOrdenFabricacion.Location = new System.Drawing.Point(543, 21);
            this.cboOrdenFabricacion.Name = "cboOrdenFabricacion";
            this.cboOrdenFabricacion.Size = new System.Drawing.Size(399, 21);
            this.cboOrdenFabricacion.TabIndex = 7;
            this.cboOrdenFabricacion.SelectedIndexChanged += new System.EventHandler(this.cboOrdenFabricacion_SelectedIndexChanged);
            // 
            // lblSalida
            // 
            this.lblSalida.AutoSize = true;
            this.lblSalida.Location = new System.Drawing.Point(14, 58);
            this.lblSalida.Name = "lblSalida";
            this.lblSalida.Size = new System.Drawing.Size(76, 13);
            this.lblSalida.TabIndex = 8;
            this.lblSalida.Text = "Salida Abast.:";
            // 
            // cboSalida
            // 
            this.cboSalida.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSalida.FormattingEnabled = true;
            this.cboSalida.Location = new System.Drawing.Point(96, 55);
            this.cboSalida.Name = "cboSalida";
            this.cboSalida.Size = new System.Drawing.Size(415, 21);
            this.cboSalida.TabIndex = 9;
            this.cboSalida.SelectedIndexChanged += new System.EventHandler(this.cboSalida_SelectedIndexChanged);
            // 
            // lblOperario
            // 
            this.lblOperario.AutoSize = true;
            this.lblOperario.Location = new System.Drawing.Point(523, 58);
            this.lblOperario.Name = "lblOperario";
            this.lblOperario.Size = new System.Drawing.Size(50, 13);
            this.lblOperario.TabIndex = 10;
            this.lblOperario.Text = "Operario:";
            // 
            // cboOperario
            // 
            this.cboOperario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOperario.FormattingEnabled = true;
            this.cboOperario.Location = new System.Drawing.Point(579, 55);
            this.cboOperario.Name = "cboOperario";
            this.cboOperario.Size = new System.Drawing.Size(363, 21);
            this.cboOperario.TabIndex = 11;
            // 
            // lblCobertura
            // 
            this.lblCobertura.AutoSize = true;
            this.lblCobertura.Location = new System.Drawing.Point(14, 92);
            this.lblCobertura.Name = "lblCobertura";
            this.lblCobertura.Size = new System.Drawing.Size(59, 13);
            this.lblCobertura.TabIndex = 12;
            this.lblCobertura.Text = "Cobertura:";
            // 
            // txtCobertura
            // 
            this.txtCobertura.Location = new System.Drawing.Point(96, 89);
            this.txtCobertura.Name = "txtCobertura";
            this.txtCobertura.ReadOnly = true;
            this.txtCobertura.Size = new System.Drawing.Size(846, 20);
            this.txtCobertura.TabIndex = 13;
            // 
            // chkInsumosCompletos
            // 
            this.chkInsumosCompletos.AutoSize = true;
            this.chkInsumosCompletos.Location = new System.Drawing.Point(17, 123);
            this.chkInsumosCompletos.Name = "chkInsumosCompletos";
            this.chkInsumosCompletos.Size = new System.Drawing.Size(218, 17);
            this.chkInsumosCompletos.TabIndex = 14;
            this.chkInsumosCompletos.Text = "Insumos completos al 100 % en planta";
            this.chkInsumosCompletos.UseVisualStyleBackColor = true;
            this.chkInsumosCompletos.CheckedChanged += new System.EventHandler(this.chkInsumosCompletos_CheckedChanged);
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Location = new System.Drawing.Point(255, 124);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(169, 13);
            this.lblTemperatura.TabIndex = 15;
            this.lblTemperatura.Text = "Temp. Peletizado (80 - 85 °C):";
            // 
            // txtTemperatura
            // 
            this.txtTemperatura.Location = new System.Drawing.Point(430, 121);
            this.txtTemperatura.Name = "txtTemperatura";
            this.txtTemperatura.Size = new System.Drawing.Size(75, 20);
            this.txtTemperatura.TabIndex = 16;
            // 
            // lblCantidadSacos
            // 
            this.lblCantidadSacos.AutoSize = true;
            this.lblCantidadSacos.Location = new System.Drawing.Point(523, 124);
            this.lblCantidadSacos.Name = "lblCantidadSacos";
            this.lblCantidadSacos.Size = new System.Drawing.Size(107, 13);
            this.lblCantidadSacos.TabIndex = 17;
            this.lblCantidadSacos.Text = "Cantidad Sacos Fin.:";
            // 
            // txtCantidadSacos
            // 
            this.txtCantidadSacos.Location = new System.Drawing.Point(636, 121);
            this.txtCantidadSacos.Name = "txtCantidadSacos";
            this.txtCantidadSacos.Size = new System.Drawing.Size(80, 20);
            this.txtCantidadSacos.TabIndex = 18;
            // 
            // grpComplementaria
            // 
            this.grpComplementaria.Controls.Add(this.btnGenerarComplementaria);
            this.grpComplementaria.Controls.Add(this.txtToneladasFaltantes);
            this.grpComplementaria.Controls.Add(this.lblToneladasFaltantes);
            this.grpComplementaria.Controls.Add(this.cboInsumoFaltante);
            this.grpComplementaria.Controls.Add(this.lblInsumoFaltante);
            this.grpComplementaria.Location = new System.Drawing.Point(12, 170);
            this.grpComplementaria.Name = "grpComplementaria";
            this.grpComplementaria.Size = new System.Drawing.Size(956, 54);
            this.grpComplementaria.TabIndex = 1;
            this.grpComplementaria.TabStop = false;
            this.grpComplementaria.Text = "Faltante de Insumos: Generar Solicitud de Materia Prima Complementaria";
            // 
            // lblInsumoFaltante
            // 
            this.lblInsumoFaltante.AutoSize = true;
            this.lblInsumoFaltante.Location = new System.Drawing.Point(14, 23);
            this.lblInsumoFaltante.Name = "lblInsumoFaltante";
            this.lblInsumoFaltante.Size = new System.Drawing.Size(86, 13);
            this.lblInsumoFaltante.TabIndex = 0;
            this.lblInsumoFaltante.Text = "Insumo Faltante:";
            // 
            // cboInsumoFaltante
            // 
            this.cboInsumoFaltante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInsumoFaltante.FormattingEnabled = true;
            this.cboInsumoFaltante.Location = new System.Drawing.Point(106, 20);
            this.cboInsumoFaltante.Name = "cboInsumoFaltante";
            this.cboInsumoFaltante.Size = new System.Drawing.Size(340, 21);
            this.cboInsumoFaltante.TabIndex = 1;
            // 
            // lblToneladasFaltantes
            // 
            this.lblToneladasFaltantes.AutoSize = true;
            this.lblToneladasFaltantes.Location = new System.Drawing.Point(458, 23);
            this.lblToneladasFaltantes.Name = "lblToneladasFaltantes";
            this.lblToneladasFaltantes.Size = new System.Drawing.Size(78, 13);
            this.lblToneladasFaltantes.TabIndex = 2;
            this.lblToneladasFaltantes.Text = "Faltante (TM):";
            // 
            // txtToneladasFaltantes
            // 
            this.txtToneladasFaltantes.Location = new System.Drawing.Point(542, 20);
            this.txtToneladasFaltantes.Name = "txtToneladasFaltantes";
            this.txtToneladasFaltantes.Size = new System.Drawing.Size(80, 20);
            this.txtToneladasFaltantes.TabIndex = 3;
            // 
            // btnGenerarComplementaria
            // 
            this.btnGenerarComplementaria.Location = new System.Drawing.Point(634, 18);
            this.btnGenerarComplementaria.Name = "btnGenerarComplementaria";
            this.btnGenerarComplementaria.Size = new System.Drawing.Size(225, 24);
            this.btnGenerarComplementaria.TabIndex = 4;
            this.btnGenerarComplementaria.Text = "Generar Solicitud Complementaria";
            this.btnGenerarComplementaria.UseVisualStyleBackColor = true;
            this.btnGenerarComplementaria.Click += new System.EventHandler(this.btnGenerarComplementaria_Click);
            // 
            // grpConsumos
            // 
            this.grpConsumos.Controls.Add(this.dgvConsumos);
            this.grpConsumos.Location = new System.Drawing.Point(12, 230);
            this.grpConsumos.Name = "grpConsumos";
            this.grpConsumos.Size = new System.Drawing.Size(956, 122);
            this.grpConsumos.TabIndex = 2;
            this.grpConsumos.TabStop = false;
            this.grpConsumos.Text = "Trazabilidad de Lotes de Grano Consumidos en el Lote de Producto";
            // 
            // dgvConsumos
            // 
            this.dgvConsumos.AllowUserToAddRows = false;
            this.dgvConsumos.AllowUserToDeleteRows = false;
            this.dgvConsumos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConsumos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsumos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConsumos.Location = new System.Drawing.Point(3, 16);
            this.dgvConsumos.MultiSelect = false;
            this.dgvConsumos.Name = "dgvConsumos";
            this.dgvConsumos.ReadOnly = true;
            this.dgvConsumos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConsumos.Size = new System.Drawing.Size(950, 103);
            this.dgvConsumos.TabIndex = 0;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(12, 359);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 26);
            this.btnNuevo.TabIndex = 3;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(108, 359);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(145, 26);
            this.btnRegistrar.TabIndex = 4;
            this.btnRegistrar.Text = "Cerrar Lote de Sacos";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Location = new System.Drawing.Point(259, 359);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(105, 26);
            this.btnAnular.TabIndex = 5;
            this.btnAnular.Text = "Anular Lote";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(370, 359);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 26);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(778, 359);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(92, 26);
            this.btnRefrescar.TabIndex = 7;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(876, 359);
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
            this.grpListado.Controls.Add(this.dgvLotes);
            this.grpListado.Location = new System.Drawing.Point(12, 392);
            this.grpListado.Name = "grpListado";
            this.grpListado.Size = new System.Drawing.Size(956, 256);
            this.grpListado.TabIndex = 9;
            this.grpListado.TabStop = false;
            this.grpListado.Text = "Historial de Lotes de Producto Elaborado";
            // 
            // dgvLotes
            // 
            this.dgvLotes.AllowUserToAddRows = false;
            this.dgvLotes.AllowUserToDeleteRows = false;
            this.dgvLotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLotes.Location = new System.Drawing.Point(3, 16);
            this.dgvLotes.MultiSelect = false;
            this.dgvLotes.Name = "dgvLotes";
            this.dgvLotes.ReadOnly = true;
            this.dgvLotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLotes.Size = new System.Drawing.Size(950, 237);
            this.dgvLotes.TabIndex = 0;
            this.dgvLotes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLotes_CellClick);
            // 
            // FrmLoteProducto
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
            this.Controls.Add(this.grpConsumos);
            this.Controls.Add(this.grpComplementaria);
            this.Controls.Add(this.grpDatos);
            this.Name = "FrmLoteProducto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lotes de Producto Elaborado y Peletizado";
            this.Load += new System.EventHandler(this.FrmLoteProducto_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpComplementaria.ResumeLayout(false);
            this.grpComplementaria.PerformLayout();
            this.grpConsumos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsumos)).EndInit();
            this.grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblIdLote;
        private System.Windows.Forms.TextBox txtIdLote;
        private System.Windows.Forms.Label lblCodigoLote;
        private System.Windows.Forms.TextBox txtCodigoLote;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblOrdenFabricacion;
        private System.Windows.Forms.ComboBox cboOrdenFabricacion;
        private System.Windows.Forms.Label lblSalida;
        private System.Windows.Forms.ComboBox cboSalida;
        private System.Windows.Forms.Label lblOperario;
        private System.Windows.Forms.ComboBox cboOperario;
        private System.Windows.Forms.Label lblCobertura;
        private System.Windows.Forms.TextBox txtCobertura;
        private System.Windows.Forms.CheckBox chkInsumosCompletos;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.TextBox txtTemperatura;
        private System.Windows.Forms.Label lblCantidadSacos;
        private System.Windows.Forms.TextBox txtCantidadSacos;
        private System.Windows.Forms.GroupBox grpComplementaria;
        private System.Windows.Forms.Label lblInsumoFaltante;
        private System.Windows.Forms.ComboBox cboInsumoFaltante;
        private System.Windows.Forms.Label lblToneladasFaltantes;
        private System.Windows.Forms.TextBox txtToneladasFaltantes;
        private System.Windows.Forms.Button btnGenerarComplementaria;
        private System.Windows.Forms.GroupBox grpConsumos;
        private System.Windows.Forms.DataGridView dgvConsumos;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvLotes;
    }
}
