namespace CapaPresentacion
{
    partial class FrmProductoBalanceado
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
            this.chkEstado = new System.Windows.Forms.CheckBox();
            this.txtStockSacos = new System.Windows.Forms.TextBox();
            this.lblStockSacos = new System.Windows.Forms.Label();
            this.txtPrecioPorTonelada = new System.Windows.Forms.TextBox();
            this.lblPrecioPorTonelada = new System.Windows.Forms.Label();
            this.txtPesoSacoKg = new System.Windows.Forms.TextBox();
            this.lblPesoSacoKg = new System.Windows.Forms.Label();
            this.cboEtapaNutricional = new System.Windows.Forms.ComboBox();
            this.lblEtapaNutricional = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnInhabilitar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.chkIncluirInactivos = new System.Windows.Forms.CheckBox();
            this.btnSalir = new System.Windows.Forms.Button();
            this.dgvListado = new System.Windows.Forms.DataGridView();
            this.grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListado)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.chkEstado);
            this.grpDatos.Controls.Add(this.txtStockSacos);
            this.grpDatos.Controls.Add(this.lblStockSacos);
            this.grpDatos.Controls.Add(this.txtPrecioPorTonelada);
            this.grpDatos.Controls.Add(this.lblPrecioPorTonelada);
            this.grpDatos.Controls.Add(this.txtPesoSacoKg);
            this.grpDatos.Controls.Add(this.lblPesoSacoKg);
            this.grpDatos.Controls.Add(this.cboEtapaNutricional);
            this.grpDatos.Controls.Add(this.lblEtapaNutricional);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Controls.Add(this.txtCodigo);
            this.grpDatos.Controls.Add(this.lblCodigo);
            this.grpDatos.Controls.Add(this.txtId);
            this.grpDatos.Controls.Add(this.lblId);
            this.grpDatos.Location = new System.Drawing.Point(12, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(690, 175);
            this.grpDatos.TabIndex = 0;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del Producto Balanceado";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(15, 28);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(21, 13);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "ID:";
            // 
            // txtId
            // 
            this.txtId.Enabled = false;
            this.txtId.Location = new System.Drawing.Point(18, 44);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(65, 20);
            this.txtId.TabIndex = 1;
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(95, 28);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(43, 13);
            this.lblCodigo.TabIndex = 2;
            this.lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(98, 44);
            this.txtCodigo.MaxLength = 20;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(130, 20);
            this.txtCodigo.TabIndex = 3;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(242, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(47, 13);
            this.lblNombre.TabIndex = 4;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(245, 44);
            this.txtNombre.MaxLength = 120;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(345, 20);
            this.txtNombre.TabIndex = 5;
            // 
            // chkEstado
            // 
            this.chkEstado.AutoSize = true;
            this.chkEstado.Checked = true;
            this.chkEstado.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEstado.Location = new System.Drawing.Point(608, 46);
            this.chkEstado.Name = "chkEstado";
            this.chkEstado.Size = new System.Drawing.Size(56, 17);
            this.chkEstado.TabIndex = 6;
            this.chkEstado.Text = "Activo";
            this.chkEstado.UseVisualStyleBackColor = true;
            // 
            // lblEtapaNutricional
            // 
            this.lblEtapaNutricional.AutoSize = true;
            this.lblEtapaNutricional.Location = new System.Drawing.Point(15, 86);
            this.lblEtapaNutricional.Name = "lblEtapaNutricional";
            this.lblEtapaNutricional.Size = new System.Drawing.Size(91, 13);
            this.lblEtapaNutricional.TabIndex = 7;
            this.lblEtapaNutricional.Text = "Etapa Nutricional:";
            // 
            // cboEtapaNutricional
            // 
            this.cboEtapaNutricional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEtapaNutricional.FormattingEnabled = true;
            this.cboEtapaNutricional.Items.AddRange(new object[] {
            "INICIO",
            "CRECIMIENTO",
            "ENGORDE",
            "POSTURA",
            "MANTENIMIENTO"});
            this.cboEtapaNutricional.Location = new System.Drawing.Point(18, 102);
            this.cboEtapaNutricional.Name = "cboEtapaNutricional";
            this.cboEtapaNutricional.Size = new System.Drawing.Size(210, 21);
            this.cboEtapaNutricional.TabIndex = 8;
            // 
            // lblPesoSacoKg
            // 
            this.lblPesoSacoKg.AutoSize = true;
            this.lblPesoSacoKg.Location = new System.Drawing.Point(242, 86);
            this.lblPesoSacoKg.Name = "lblPesoSacoKg";
            this.lblPesoSacoKg.Size = new System.Drawing.Size(83, 13);
            this.lblPesoSacoKg.TabIndex = 9;
            this.lblPesoSacoKg.Text = "Peso Saco (kg):";
            // 
            // txtPesoSacoKg
            // 
            this.txtPesoSacoKg.Location = new System.Drawing.Point(245, 102);
            this.txtPesoSacoKg.MaxLength = 5;
            this.txtPesoSacoKg.Name = "txtPesoSacoKg";
            this.txtPesoSacoKg.Size = new System.Drawing.Size(110, 20);
            this.txtPesoSacoKg.TabIndex = 10;
            // 
            // lblPrecioPorTonelada
            // 
            this.lblPrecioPorTonelada.AutoSize = true;
            this.lblPrecioPorTonelada.Location = new System.Drawing.Point(372, 86);
            this.lblPrecioPorTonelada.Name = "lblPrecioPorTonelada";
            this.lblPrecioPorTonelada.Size = new System.Drawing.Size(107, 13);
            this.lblPrecioPorTonelada.TabIndex = 11;
            this.lblPrecioPorTonelada.Text = "Precio por Tonelada:";
            // 
            // txtPrecioPorTonelada
            // 
            this.txtPrecioPorTonelada.Location = new System.Drawing.Point(375, 102);
            this.txtPrecioPorTonelada.MaxLength = 15;
            this.txtPrecioPorTonelada.Name = "txtPrecioPorTonelada";
            this.txtPrecioPorTonelada.Size = new System.Drawing.Size(140, 20);
            this.txtPrecioPorTonelada.TabIndex = 12;
            // 
            // lblStockSacos
            // 
            this.lblStockSacos.AutoSize = true;
            this.lblStockSacos.Location = new System.Drawing.Point(532, 86);
            this.lblStockSacos.Name = "lblStockSacos";
            this.lblStockSacos.Size = new System.Drawing.Size(70, 13);
            this.lblStockSacos.TabIndex = 13;
            this.lblStockSacos.Text = "Stock Sacos:";
            // 
            // txtStockSacos
            // 
            this.txtStockSacos.Enabled = false;
            this.txtStockSacos.Location = new System.Drawing.Point(535, 102);
            this.txtStockSacos.Name = "txtStockSacos";
            this.txtStockSacos.Size = new System.Drawing.Size(130, 20);
            this.txtStockSacos.TabIndex = 14;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(718, 18);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(125, 28);
            this.btnNuevo.TabIndex = 1;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(718, 52);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(125, 28);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(718, 86);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(125, 28);
            this.btnEditar.TabIndex = 3;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnInhabilitar
            // 
            this.btnInhabilitar.Location = new System.Drawing.Point(718, 120);
            this.btnInhabilitar.Name = "btnInhabilitar";
            this.btnInhabilitar.Size = new System.Drawing.Size(125, 28);
            this.btnInhabilitar.TabIndex = 4;
            this.btnInhabilitar.Text = "Inhabilitar";
            this.btnInhabilitar.UseVisualStyleBackColor = true;
            this.btnInhabilitar.Click += new System.EventHandler(this.btnInhabilitar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(718, 154);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(125, 28);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(12, 204);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(43, 13);
            this.lblBuscar.TabIndex = 6;
            this.lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(61, 201);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(280, 20);
            this.txtBuscar.TabIndex = 7;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(348, 199);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 24);
            this.btnBuscar.TabIndex = 8;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // chkIncluirInactivos
            // 
            this.chkIncluirInactivos.AutoSize = true;
            this.chkIncluirInactivos.Location = new System.Drawing.Point(464, 203);
            this.chkIncluirInactivos.Name = "chkIncluirInactivos";
            this.chkIncluirInactivos.Size = new System.Drawing.Size(126, 17);
            this.chkIncluirInactivos.TabIndex = 9;
            this.chkIncluirInactivos.Text = "Mostrar inhabilitados";
            this.chkIncluirInactivos.UseVisualStyleBackColor = true;
            this.chkIncluirInactivos.CheckedChanged += new System.EventHandler(this.chkIncluirInactivos_CheckedChanged);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(718, 199);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(125, 24);
            this.btnSalir.TabIndex = 10;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // dgvListado
            // 
            this.dgvListado.AllowUserToAddRows = false;
            this.dgvListado.AllowUserToDeleteRows = false;
            this.dgvListado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvListado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListado.Location = new System.Drawing.Point(12, 232);
            this.dgvListado.MultiSelect = false;
            this.dgvListado.Name = "dgvListado";
            this.dgvListado.ReadOnly = true;
            this.dgvListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListado.Size = new System.Drawing.Size(831, 276);
            this.dgvListado.TabIndex = 11;
            this.dgvListado.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListado_CellClick);
            this.dgvListado.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListado_CellDoubleClick);
            // 
            // FrmProductoBalanceado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(855, 520);
            this.Controls.Add(this.dgvListado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.chkIncluirInactivos);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnInhabilitar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpDatos);
            this.Name = "FrmProductoBalanceado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mantenedor de Productos Balanceados";
            this.Load += new System.EventHandler(this.FrmProductoBalanceado_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.CheckBox chkEstado;
        private System.Windows.Forms.Label lblEtapaNutricional;
        private System.Windows.Forms.ComboBox cboEtapaNutricional;
        private System.Windows.Forms.Label lblPesoSacoKg;
        private System.Windows.Forms.TextBox txtPesoSacoKg;
        private System.Windows.Forms.Label lblPrecioPorTonelada;
        private System.Windows.Forms.TextBox txtPrecioPorTonelada;
        private System.Windows.Forms.Label lblStockSacos;
        private System.Windows.Forms.TextBox txtStockSacos;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnInhabilitar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.CheckBox chkIncluirInactivos;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.DataGridView dgvListado;
    }
}
