namespace CapaPresentacion
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.mnuAlmacen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAlmacenMantenedores = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantProveedor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantFormaPago = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantMateriaPrima = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantSilo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantUbicacionAlmacen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAlmacenOperaciones = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpOrdenCompra = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpNotaIngreso = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpSalidaAbastecimiento = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpConstanciaInternamiento = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpGuiaRemision = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAlmacenConsultas = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsOrdenesCompra = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsExistenciasSilo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsMovimientosAlmacen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVentasMantenedores = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantCliente = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantProductoBalanceado = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantTransportista = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantUnidadVehicular = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVentasOperaciones = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpPedidoVenta = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpOrdenFabricacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpOrdenEnvio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVentasConsultas = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsPedidosVenta = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsConstanciasDisponibles = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsOrdenesEnvio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProduccion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProduccionMantenedores = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantFormulaNutricional = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMantOperarioProduccion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProduccionOperaciones = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpSolicitudMateriaPrima = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpLoteProducto = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpNotaTransferencia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProduccionConsultas = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsOrdenesFabricacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsLotesProducto = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsNotasTransferencia = new System.Windows.Forms.ToolStripMenuItem();
            this.grpEstadoSistema = new System.Windows.Forms.GroupBox();
            this.lblTituloSistema = new System.Windows.Forms.Label();
            this.lblEstadoConexion = new System.Windows.Forms.Label();
            this.btnProbarConexion = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpFase1 = new System.Windows.Forms.GroupBox();
            this.btnFase1OrdenCompra = new System.Windows.Forms.Button();
            this.btnFase1NotaIngreso = new System.Windows.Forms.Button();
            this.grpFase2 = new System.Windows.Forms.GroupBox();
            this.btnFase2PedidoVenta = new System.Windows.Forms.Button();
            this.btnFase2OrdenFabricacion = new System.Windows.Forms.Button();
            this.btnFase2SolicitudMP = new System.Windows.Forms.Button();
            this.btnFase2SalidaAbastecimiento = new System.Windows.Forms.Button();
            this.btnFase2LoteProducto = new System.Windows.Forms.Button();
            this.btnFase2NotaTransferencia = new System.Windows.Forms.Button();
            this.grpFase3 = new System.Windows.Forms.GroupBox();
            this.btnFase3ConstanciaInternamiento = new System.Windows.Forms.Button();
            this.btnFase3OrdenEnvio = new System.Windows.Forms.Button();
            this.btnFase3GuiaRemision = new System.Windows.Forms.Button();
            this.menuPrincipal.SuspendLayout();
            this.grpEstadoSistema.SuspendLayout();
            this.grpFase1.SuspendLayout();
            this.grpFase2.SuspendLayout();
            this.grpFase3.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAlmacen,
            this.mnuVentas,
            this.mnuProduccion});
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Size = new System.Drawing.Size(980, 24);
            this.menuPrincipal.TabIndex = 0;
            this.menuPrincipal.Text = "Menu Principal";
            // 
            // mnuAlmacen
            // 
            this.mnuAlmacen.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAlmacenMantenedores,
            this.mnuAlmacenOperaciones,
            this.mnuAlmacenConsultas});
            this.mnuAlmacen.Name = "mnuAlmacen";
            this.mnuAlmacen.Size = new System.Drawing.Size(65, 20);
            this.mnuAlmacen.Text = "Almacén";
            // 
            // mnuAlmacenMantenedores
            // 
            this.mnuAlmacenMantenedores.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMantProveedor,
            this.mnuMantFormaPago,
            this.mnuMantMateriaPrima,
            this.mnuMantSilo,
            this.mnuMantUbicacionAlmacen});
            this.mnuAlmacenMantenedores.Name = "mnuAlmacenMantenedores";
            this.mnuAlmacenMantenedores.Size = new System.Drawing.Size(180, 22);
            this.mnuAlmacenMantenedores.Text = "Mantenedores";
            // 
            // mnuMantProveedor
            // 
            this.mnuMantProveedor.Name = "mnuMantProveedor";
            this.mnuMantProveedor.Size = new System.Drawing.Size(210, 22);
            this.mnuMantProveedor.Text = "Proveedores";
            this.mnuMantProveedor.Click += new System.EventHandler(this.mnuMantProveedor_Click);
            // 
            // mnuMantFormaPago
            // 
            this.mnuMantFormaPago.Name = "mnuMantFormaPago";
            this.mnuMantFormaPago.Size = new System.Drawing.Size(210, 22);
            this.mnuMantFormaPago.Text = "Formas de Pago";
            this.mnuMantFormaPago.Click += new System.EventHandler(this.mnuMantFormaPago_Click);
            // 
            // mnuMantMateriaPrima
            // 
            this.mnuMantMateriaPrima.Name = "mnuMantMateriaPrima";
            this.mnuMantMateriaPrima.Size = new System.Drawing.Size(210, 22);
            this.mnuMantMateriaPrima.Text = "Materias Primas";
            this.mnuMantMateriaPrima.Click += new System.EventHandler(this.mnuMantMateriaPrima_Click);
            // 
            // mnuMantSilo
            // 
            this.mnuMantSilo.Name = "mnuMantSilo";
            this.mnuMantSilo.Size = new System.Drawing.Size(210, 22);
            this.mnuMantSilo.Text = "Silos de Acopio";
            this.mnuMantSilo.Click += new System.EventHandler(this.mnuMantSilo_Click);
            // 
            // mnuMantUbicacionAlmacen
            // 
            this.mnuMantUbicacionAlmacen.Name = "mnuMantUbicacionAlmacen";
            this.mnuMantUbicacionAlmacen.Size = new System.Drawing.Size(210, 22);
            this.mnuMantUbicacionAlmacen.Text = "Ubicaciones de Almacén";
            this.mnuMantUbicacionAlmacen.Click += new System.EventHandler(this.mnuMantUbicacionAlmacen_Click);
            // 
            // mnuAlmacenOperaciones
            // 
            this.mnuAlmacenOperaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOpOrdenCompra,
            this.mnuOpNotaIngreso,
            this.mnuOpSalidaAbastecimiento,
            this.mnuOpConstanciaInternamiento,
            this.mnuOpGuiaRemision});
            this.mnuAlmacenOperaciones.Name = "mnuAlmacenOperaciones";
            this.mnuAlmacenOperaciones.Size = new System.Drawing.Size(180, 22);
            this.mnuAlmacenOperaciones.Text = "Operaciones";
            // 
            // mnuOpOrdenCompra
            // 
            this.mnuOpOrdenCompra.Name = "mnuOpOrdenCompra";
            this.mnuOpOrdenCompra.Size = new System.Drawing.Size(260, 22);
            this.mnuOpOrdenCompra.Text = "Órdenes de Compra";
            this.mnuOpOrdenCompra.Click += new System.EventHandler(this.mnuOpOrdenCompra_Click);
            // 
            // mnuOpNotaIngreso
            // 
            this.mnuOpNotaIngreso.Name = "mnuOpNotaIngreso";
            this.mnuOpNotaIngreso.Size = new System.Drawing.Size(260, 22);
            this.mnuOpNotaIngreso.Text = "Notas de Ingreso de Materia Prima";
            this.mnuOpNotaIngreso.Click += new System.EventHandler(this.mnuOpNotaIngreso_Click);
            // 
            // mnuOpSalidaAbastecimiento
            // 
            this.mnuOpSalidaAbastecimiento.Name = "mnuOpSalidaAbastecimiento";
            this.mnuOpSalidaAbastecimiento.Size = new System.Drawing.Size(260, 22);
            this.mnuOpSalidaAbastecimiento.Text = "Salidas de Abastecimiento";
            this.mnuOpSalidaAbastecimiento.Click += new System.EventHandler(this.mnuOpSalidaAbastecimiento_Click);
            // 
            // mnuOpConstanciaInternamiento
            // 
            this.mnuOpConstanciaInternamiento.Name = "mnuOpConstanciaInternamiento";
            this.mnuOpConstanciaInternamiento.Size = new System.Drawing.Size(260, 22);
            this.mnuOpConstanciaInternamiento.Text = "Constancias de Internamiento";
            this.mnuOpConstanciaInternamiento.Click += new System.EventHandler(this.mnuOpConstanciaInternamiento_Click);
            // 
            // mnuOpGuiaRemision
            // 
            this.mnuOpGuiaRemision.Name = "mnuOpGuiaRemision";
            this.mnuOpGuiaRemision.Size = new System.Drawing.Size(260, 22);
            this.mnuOpGuiaRemision.Text = "Guías de Remisión";
            this.mnuOpGuiaRemision.Click += new System.EventHandler(this.mnuOpGuiaRemision_Click);
            // 
            // mnuAlmacenConsultas
            // 
            this.mnuAlmacenConsultas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuConsOrdenesCompra,
            this.mnuConsExistenciasSilo,
            this.mnuConsMovimientosAlmacen});
            this.mnuAlmacenConsultas.Name = "mnuAlmacenConsultas";
            this.mnuAlmacenConsultas.Size = new System.Drawing.Size(180, 22);
            this.mnuAlmacenConsultas.Text = "Consultas";
            // 
            // mnuConsOrdenesCompra
            // 
            this.mnuConsOrdenesCompra.Name = "mnuConsOrdenesCompra";
            this.mnuConsOrdenesCompra.Size = new System.Drawing.Size(250, 22);
            this.mnuConsOrdenesCompra.Text = "Órdenes de Compra";
            this.mnuConsOrdenesCompra.Click += new System.EventHandler(this.mnuConsOrdenesCompra_Click);
            // 
            // mnuConsExistenciasSilo
            // 
            this.mnuConsExistenciasSilo.Name = "mnuConsExistenciasSilo";
            this.mnuConsExistenciasSilo.Size = new System.Drawing.Size(250, 22);
            this.mnuConsExistenciasSilo.Text = "Existencias por Silo";
            this.mnuConsExistenciasSilo.Click += new System.EventHandler(this.mnuConsExistenciasSilo_Click);
            // 
            // mnuConsMovimientosAlmacen
            // 
            this.mnuConsMovimientosAlmacen.Name = "mnuConsMovimientosAlmacen";
            this.mnuConsMovimientosAlmacen.Size = new System.Drawing.Size(250, 22);
            this.mnuConsMovimientosAlmacen.Text = "Movimientos de Almacén";
            this.mnuConsMovimientosAlmacen.Click += new System.EventHandler(this.mnuConsMovimientosAlmacen_Click);
            // 
            // mnuVentas
            // 
            this.mnuVentas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuVentasMantenedores,
            this.mnuVentasOperaciones,
            this.mnuVentasConsultas});
            this.mnuVentas.Name = "mnuVentas";
            this.mnuVentas.Size = new System.Drawing.Size(53, 20);
            this.mnuVentas.Text = "Ventas";
            // 
            // mnuVentasMantenedores
            // 
            this.mnuVentasMantenedores.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMantCliente,
            this.mnuMantProductoBalanceado,
            this.mnuMantTransportista,
            this.mnuMantUnidadVehicular});
            this.mnuVentasMantenedores.Name = "mnuVentasMantenedores";
            this.mnuVentasMantenedores.Size = new System.Drawing.Size(180, 22);
            this.mnuVentasMantenedores.Text = "Mantenedores";
            // 
            // mnuMantCliente
            // 
            this.mnuMantCliente.Name = "mnuMantCliente";
            this.mnuMantCliente.Size = new System.Drawing.Size(210, 22);
            this.mnuMantCliente.Text = "Clientes";
            this.mnuMantCliente.Click += new System.EventHandler(this.mnuMantCliente_Click);
            // 
            // mnuMantProductoBalanceado
            // 
            this.mnuMantProductoBalanceado.Name = "mnuMantProductoBalanceado";
            this.mnuMantProductoBalanceado.Size = new System.Drawing.Size(210, 22);
            this.mnuMantProductoBalanceado.Text = "Productos Balanceados";
            this.mnuMantProductoBalanceado.Click += new System.EventHandler(this.mnuMantProductoBalanceado_Click);
            // 
            // mnuMantTransportista
            // 
            this.mnuMantTransportista.Name = "mnuMantTransportista";
            this.mnuMantTransportista.Size = new System.Drawing.Size(210, 22);
            this.mnuMantTransportista.Text = "Transportistas";
            this.mnuMantTransportista.Click += new System.EventHandler(this.mnuMantTransportista_Click);
            // 
            // mnuMantUnidadVehicular
            // 
            this.mnuMantUnidadVehicular.Name = "mnuMantUnidadVehicular";
            this.mnuMantUnidadVehicular.Size = new System.Drawing.Size(210, 22);
            this.mnuMantUnidadVehicular.Text = "Unidades Vehiculares";
            this.mnuMantUnidadVehicular.Click += new System.EventHandler(this.mnuMantUnidadVehicular_Click);
            // 
            // mnuVentasOperaciones
            // 
            this.mnuVentasOperaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOpPedidoVenta,
            this.mnuOpOrdenFabricacion,
            this.mnuOpOrdenEnvio});
            this.mnuVentasOperaciones.Name = "mnuVentasOperaciones";
            this.mnuVentasOperaciones.Size = new System.Drawing.Size(180, 22);
            this.mnuVentasOperaciones.Text = "Operaciones";
            // 
            // mnuOpPedidoVenta
            // 
            this.mnuOpPedidoVenta.Name = "mnuOpPedidoVenta";
            this.mnuOpPedidoVenta.Size = new System.Drawing.Size(210, 22);
            this.mnuOpPedidoVenta.Text = "Pedidos de Venta";
            this.mnuOpPedidoVenta.Click += new System.EventHandler(this.mnuOpPedidoVenta_Click);
            // 
            // mnuOpOrdenFabricacion
            // 
            this.mnuOpOrdenFabricacion.Name = "mnuOpOrdenFabricacion";
            this.mnuOpOrdenFabricacion.Size = new System.Drawing.Size(210, 22);
            this.mnuOpOrdenFabricacion.Text = "Órdenes de Fabricación";
            this.mnuOpOrdenFabricacion.Click += new System.EventHandler(this.mnuOpOrdenFabricacion_Click);
            // 
            // mnuOpOrdenEnvio
            // 
            this.mnuOpOrdenEnvio.Name = "mnuOpOrdenEnvio";
            this.mnuOpOrdenEnvio.Size = new System.Drawing.Size(210, 22);
            this.mnuOpOrdenEnvio.Text = "Órdenes de Envío";
            this.mnuOpOrdenEnvio.Click += new System.EventHandler(this.mnuOpOrdenEnvio_Click);
            // 
            // mnuVentasConsultas
            // 
            this.mnuVentasConsultas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuConsPedidosVenta,
            this.mnuConsConstanciasDisponibles,
            this.mnuConsOrdenesEnvio});
            this.mnuVentasConsultas.Name = "mnuVentasConsultas";
            this.mnuVentasConsultas.Size = new System.Drawing.Size(180, 22);
            this.mnuVentasConsultas.Text = "Consultas";
            // 
            // mnuConsPedidosVenta
            // 
            this.mnuConsPedidosVenta.Name = "mnuConsPedidosVenta";
            this.mnuConsPedidosVenta.Size = new System.Drawing.Size(230, 22);
            this.mnuConsPedidosVenta.Text = "Pedidos de Venta";
            this.mnuConsPedidosVenta.Click += new System.EventHandler(this.mnuConsPedidosVenta_Click);
            // 
            // mnuConsConstanciasDisponibles
            // 
            this.mnuConsConstanciasDisponibles.Name = "mnuConsConstanciasDisponibles";
            this.mnuConsConstanciasDisponibles.Size = new System.Drawing.Size(230, 22);
            this.mnuConsConstanciasDisponibles.Text = "Constancias Disponibles";
            this.mnuConsConstanciasDisponibles.Click += new System.EventHandler(this.mnuConsConstanciasDisponibles_Click);
            // 
            // mnuConsOrdenesEnvio
            // 
            this.mnuConsOrdenesEnvio.Name = "mnuConsOrdenesEnvio";
            this.mnuConsOrdenesEnvio.Size = new System.Drawing.Size(230, 22);
            this.mnuConsOrdenesEnvio.Text = "Órdenes de Envío";
            this.mnuConsOrdenesEnvio.Click += new System.EventHandler(this.mnuConsOrdenesEnvio_Click);
            // 
            // mnuProduccion
            // 
            this.mnuProduccion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuProduccionMantenedores,
            this.mnuProduccionOperaciones,
            this.mnuProduccionConsultas});
            this.mnuProduccion.Name = "mnuProduccion";
            this.mnuProduccion.Size = new System.Drawing.Size(80, 20);
            this.mnuProduccion.Text = "Producción";
            // 
            // mnuProduccionMantenedores
            // 
            this.mnuProduccionMantenedores.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMantFormulaNutricional,
            this.mnuMantOperarioProduccion});
            this.mnuProduccionMantenedores.Name = "mnuProduccionMantenedores";
            this.mnuProduccionMantenedores.Size = new System.Drawing.Size(180, 22);
            this.mnuProduccionMantenedores.Text = "Mantenedores";
            // 
            // mnuMantFormulaNutricional
            // 
            this.mnuMantFormulaNutricional.Name = "mnuMantFormulaNutricional";
            this.mnuMantFormulaNutricional.Size = new System.Drawing.Size(210, 22);
            this.mnuMantFormulaNutricional.Text = "Fórmulas Nutricionales";
            this.mnuMantFormulaNutricional.Click += new System.EventHandler(this.mnuMantFormulaNutricional_Click);
            // 
            // mnuMantOperarioProduccion
            // 
            this.mnuMantOperarioProduccion.Name = "mnuMantOperarioProduccion";
            this.mnuMantOperarioProduccion.Size = new System.Drawing.Size(210, 22);
            this.mnuMantOperarioProduccion.Text = "Operarios de Producción";
            this.mnuMantOperarioProduccion.Click += new System.EventHandler(this.mnuMantOperarioProduccion_Click);
            // 
            // mnuProduccionOperaciones
            // 
            this.mnuProduccionOperaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOpSolicitudMateriaPrima,
            this.mnuOpLoteProducto,
            this.mnuOpNotaTransferencia});
            this.mnuProduccionOperaciones.Name = "mnuProduccionOperaciones";
            this.mnuProduccionOperaciones.Size = new System.Drawing.Size(180, 22);
            this.mnuProduccionOperaciones.Text = "Operaciones";
            // 
            // mnuOpSolicitudMateriaPrima
            // 
            this.mnuOpSolicitudMateriaPrima.Name = "mnuOpSolicitudMateriaPrima";
            this.mnuOpSolicitudMateriaPrima.Size = new System.Drawing.Size(240, 22);
            this.mnuOpSolicitudMateriaPrima.Text = "Solicitudes de Materia Prima";
            this.mnuOpSolicitudMateriaPrima.Click += new System.EventHandler(this.mnuOpSolicitudMateriaPrima_Click);
            // 
            // mnuOpLoteProducto
            // 
            this.mnuOpLoteProducto.Name = "mnuOpLoteProducto";
            this.mnuOpLoteProducto.Size = new System.Drawing.Size(240, 22);
            this.mnuOpLoteProducto.Text = "Lotes de Producto Elaborado";
            this.mnuOpLoteProducto.Click += new System.EventHandler(this.mnuOpLoteProducto_Click);
            // 
            // mnuOpNotaTransferencia
            // 
            this.mnuOpNotaTransferencia.Name = "mnuOpNotaTransferencia";
            this.mnuOpNotaTransferencia.Size = new System.Drawing.Size(240, 22);
            this.mnuOpNotaTransferencia.Text = "Notas de Transferencia Interna";
            this.mnuOpNotaTransferencia.Click += new System.EventHandler(this.mnuOpNotaTransferencia_Click);
            // 
            // mnuProduccionConsultas
            // 
            this.mnuProduccionConsultas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuConsOrdenesFabricacion,
            this.mnuConsLotesProducto,
            this.mnuConsNotasTransferencia});
            this.mnuProduccionConsultas.Name = "mnuProduccionConsultas";
            this.mnuProduccionConsultas.Size = new System.Drawing.Size(180, 22);
            this.mnuProduccionConsultas.Text = "Consultas";
            // 
            // mnuConsOrdenesFabricacion
            // 
            this.mnuConsOrdenesFabricacion.Name = "mnuConsOrdenesFabricacion";
            this.mnuConsOrdenesFabricacion.Size = new System.Drawing.Size(230, 22);
            this.mnuConsOrdenesFabricacion.Text = "Órdenes de Fabricación";
            this.mnuConsOrdenesFabricacion.Click += new System.EventHandler(this.mnuConsOrdenesFabricacion_Click);
            // 
            // mnuConsLotesProducto
            // 
            this.mnuConsLotesProducto.Name = "mnuConsLotesProducto";
            this.mnuConsLotesProducto.Size = new System.Drawing.Size(230, 22);
            this.mnuConsLotesProducto.Text = "Lotes de Producto";
            this.mnuConsLotesProducto.Click += new System.EventHandler(this.mnuConsLotesProducto_Click);
            // 
            // mnuConsNotasTransferencia
            // 
            this.mnuConsNotasTransferencia.Name = "mnuConsNotasTransferencia";
            this.mnuConsNotasTransferencia.Size = new System.Drawing.Size(230, 22);
            this.mnuConsNotasTransferencia.Text = "Notas de Transferencia";
            this.mnuConsNotasTransferencia.Click += new System.EventHandler(this.mnuConsNotasTransferencia_Click);
            // 
            // grpEstadoSistema
            // 
            this.grpEstadoSistema.Controls.Add(this.lblTituloSistema);
            this.grpEstadoSistema.Controls.Add(this.lblEstadoConexion);
            this.grpEstadoSistema.Controls.Add(this.btnProbarConexion);
            this.grpEstadoSistema.Controls.Add(this.btnSalir);
            this.grpEstadoSistema.Location = new System.Drawing.Point(20, 38);
            this.grpEstadoSistema.Name = "grpEstadoSistema";
            this.grpEstadoSistema.Size = new System.Drawing.Size(940, 115);
            this.grpEstadoSistema.TabIndex = 1;
            this.grpEstadoSistema.TabStop = false;
            this.grpEstadoSistema.Text = "Estado de Conexión del Sistema";
            // 
            // lblTituloSistema
            // 
            this.lblTituloSistema.AutoSize = true;
            this.lblTituloSistema.Location = new System.Drawing.Point(18, 28);
            this.lblTituloSistema.Name = "lblTituloSistema";
            this.lblTituloSistema.Size = new System.Drawing.Size(458, 13);
            this.lblTituloSistema.TabIndex = 0;
            this.lblTituloSistema.Text = "Sistema de Gestión para Molino de Alimentos Balanceados (Modelo Make-to-Order)";
            // 
            // lblEstadoConexion
            // 
            this.lblEstadoConexion.AutoSize = true;
            this.lblEstadoConexion.Location = new System.Drawing.Point(18, 54);
            this.lblEstadoConexion.Name = "lblEstadoConexion";
            this.lblEstadoConexion.Size = new System.Drawing.Size(185, 13);
            this.lblEstadoConexion.TabIndex = 1;
            this.lblEstadoConexion.Text = "Estado: Verificando conexión a BD...";
            // 
            // btnProbarConexion
            // 
            this.btnProbarConexion.Location = new System.Drawing.Point(21, 83);
            this.btnProbarConexion.Name = "btnProbarConexion";
            this.btnProbarConexion.Size = new System.Drawing.Size(140, 26);
            this.btnProbarConexion.TabIndex = 2;
            this.btnProbarConexion.Text = "Probar Conexión";
            this.btnProbarConexion.UseVisualStyleBackColor = true;
            this.btnProbarConexion.Click += new System.EventHandler(this.btnProbarConexion_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(172, 83);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(110, 26);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // grpFase1
            // 
            this.grpFase1.Controls.Add(this.btnFase1OrdenCompra);
            this.grpFase1.Controls.Add(this.btnFase1NotaIngreso);
            this.grpFase1.Location = new System.Drawing.Point(20, 168);
            this.grpFase1.Name = "grpFase1";
            this.grpFase1.Size = new System.Drawing.Size(300, 306);
            this.grpFase1.TabIndex = 2;
            this.grpFase1.TabStop = false;
            this.grpFase1.Text = "Fase 1: Compras y Recepción";
            // 
            // btnFase1OrdenCompra
            // 
            this.btnFase1OrdenCompra.Location = new System.Drawing.Point(20, 30);
            this.btnFase1OrdenCompra.Name = "btnFase1OrdenCompra";
            this.btnFase1OrdenCompra.Size = new System.Drawing.Size(260, 34);
            this.btnFase1OrdenCompra.TabIndex = 0;
            this.btnFase1OrdenCompra.Text = "1. Compra de Materia Prima";
            this.btnFase1OrdenCompra.UseVisualStyleBackColor = true;
            this.btnFase1OrdenCompra.Click += new System.EventHandler(this.btnFase1OrdenCompra_Click);
            // 
            // btnFase1NotaIngreso
            // 
            this.btnFase1NotaIngreso.Location = new System.Drawing.Point(20, 74);
            this.btnFase1NotaIngreso.Name = "btnFase1NotaIngreso";
            this.btnFase1NotaIngreso.Size = new System.Drawing.Size(260, 34);
            this.btnFase1NotaIngreso.TabIndex = 1;
            this.btnFase1NotaIngreso.Text = "2. Recepción de Materia Prima";
            this.btnFase1NotaIngreso.UseVisualStyleBackColor = true;
            this.btnFase1NotaIngreso.Click += new System.EventHandler(this.btnFase1NotaIngreso_Click);
            // 
            // grpFase2
            // 
            this.grpFase2.Controls.Add(this.btnFase2PedidoVenta);
            this.grpFase2.Controls.Add(this.btnFase2OrdenFabricacion);
            this.grpFase2.Controls.Add(this.btnFase2SolicitudMP);
            this.grpFase2.Controls.Add(this.btnFase2SalidaAbastecimiento);
            this.grpFase2.Controls.Add(this.btnFase2LoteProducto);
            this.grpFase2.Controls.Add(this.btnFase2NotaTransferencia);
            this.grpFase2.Location = new System.Drawing.Point(340, 168);
            this.grpFase2.Name = "grpFase2";
            this.grpFase2.Size = new System.Drawing.Size(300, 306);
            this.grpFase2.TabIndex = 3;
            this.grpFase2.TabStop = false;
            this.grpFase2.Text = "Fase 2: Pedido y Producción";
            // 
            // btnFase2PedidoVenta
            // 
            this.btnFase2PedidoVenta.Location = new System.Drawing.Point(20, 30);
            this.btnFase2PedidoVenta.Name = "btnFase2PedidoVenta";
            this.btnFase2PedidoVenta.Size = new System.Drawing.Size(260, 34);
            this.btnFase2PedidoVenta.TabIndex = 0;
            this.btnFase2PedidoVenta.Text = "3. Atención de Pedido";
            this.btnFase2PedidoVenta.UseVisualStyleBackColor = true;
            this.btnFase2PedidoVenta.Click += new System.EventHandler(this.btnFase2PedidoVenta_Click);
            // 
            // btnFase2OrdenFabricacion
            // 
            this.btnFase2OrdenFabricacion.Location = new System.Drawing.Point(20, 74);
            this.btnFase2OrdenFabricacion.Name = "btnFase2OrdenFabricacion";
            this.btnFase2OrdenFabricacion.Size = new System.Drawing.Size(260, 34);
            this.btnFase2OrdenFabricacion.TabIndex = 1;
            this.btnFase2OrdenFabricacion.Text = "4. Solicitud de Fabricación";
            this.btnFase2OrdenFabricacion.UseVisualStyleBackColor = true;
            this.btnFase2OrdenFabricacion.Click += new System.EventHandler(this.btnFase2OrdenFabricacion_Click);
            // 
            // btnFase2SolicitudMP
            // 
            this.btnFase2SolicitudMP.Location = new System.Drawing.Point(20, 118);
            this.btnFase2SolicitudMP.Name = "btnFase2SolicitudMP";
            this.btnFase2SolicitudMP.Size = new System.Drawing.Size(260, 34);
            this.btnFase2SolicitudMP.TabIndex = 2;
            this.btnFase2SolicitudMP.Text = "5. Planificación de Molienda";
            this.btnFase2SolicitudMP.UseVisualStyleBackColor = true;
            this.btnFase2SolicitudMP.Click += new System.EventHandler(this.btnFase2SolicitudMP_Click);
            // 
            // btnFase2SalidaAbastecimiento
            // 
            this.btnFase2SalidaAbastecimiento.Location = new System.Drawing.Point(20, 162);
            this.btnFase2SalidaAbastecimiento.Name = "btnFase2SalidaAbastecimiento";
            this.btnFase2SalidaAbastecimiento.Size = new System.Drawing.Size(260, 34);
            this.btnFase2SalidaAbastecimiento.TabIndex = 3;
            this.btnFase2SalidaAbastecimiento.Text = "6. Abastecimiento de Materia Prima";
            this.btnFase2SalidaAbastecimiento.UseVisualStyleBackColor = true;
            this.btnFase2SalidaAbastecimiento.Click += new System.EventHandler(this.btnFase2SalidaAbastecimiento_Click);
            // 
            // btnFase2LoteProducto
            // 
            this.btnFase2LoteProducto.Location = new System.Drawing.Point(20, 206);
            this.btnFase2LoteProducto.Name = "btnFase2LoteProducto";
            this.btnFase2LoteProducto.Size = new System.Drawing.Size(260, 34);
            this.btnFase2LoteProducto.TabIndex = 4;
            this.btnFase2LoteProducto.Text = "7. Elaboración de Producto";
            this.btnFase2LoteProducto.UseVisualStyleBackColor = true;
            this.btnFase2LoteProducto.Click += new System.EventHandler(this.btnFase2LoteProducto_Click);
            // 
            // btnFase2NotaTransferencia
            // 
            this.btnFase2NotaTransferencia.Location = new System.Drawing.Point(20, 250);
            this.btnFase2NotaTransferencia.Name = "btnFase2NotaTransferencia";
            this.btnFase2NotaTransferencia.Size = new System.Drawing.Size(260, 34);
            this.btnFase2NotaTransferencia.TabIndex = 5;
            this.btnFase2NotaTransferencia.Text = "8. Transferencia de Producto";
            this.btnFase2NotaTransferencia.UseVisualStyleBackColor = true;
            this.btnFase2NotaTransferencia.Click += new System.EventHandler(this.btnFase2NotaTransferencia_Click);
            // 
            // grpFase3
            // 
            this.grpFase3.Controls.Add(this.btnFase3ConstanciaInternamiento);
            this.grpFase3.Controls.Add(this.btnFase3OrdenEnvio);
            this.grpFase3.Controls.Add(this.btnFase3GuiaRemision);
            this.grpFase3.Location = new System.Drawing.Point(660, 168);
            this.grpFase3.Name = "grpFase3";
            this.grpFase3.Size = new System.Drawing.Size(300, 306);
            this.grpFase3.TabIndex = 4;
            this.grpFase3.TabStop = false;
            this.grpFase3.Text = "Fase 3: Internamiento y Despacho";
            // 
            // btnFase3ConstanciaInternamiento
            // 
            this.btnFase3ConstanciaInternamiento.Location = new System.Drawing.Point(20, 30);
            this.btnFase3ConstanciaInternamiento.Name = "btnFase3ConstanciaInternamiento";
            this.btnFase3ConstanciaInternamiento.Size = new System.Drawing.Size(260, 34);
            this.btnFase3ConstanciaInternamiento.TabIndex = 0;
            this.btnFase3ConstanciaInternamiento.Text = "9. Internamiento de Producto";
            this.btnFase3ConstanciaInternamiento.UseVisualStyleBackColor = true;
            this.btnFase3ConstanciaInternamiento.Click += new System.EventHandler(this.btnFase3ConstanciaInternamiento_Click);
            // 
            // btnFase3OrdenEnvio
            // 
            this.btnFase3OrdenEnvio.Location = new System.Drawing.Point(20, 74);
            this.btnFase3OrdenEnvio.Name = "btnFase3OrdenEnvio";
            this.btnFase3OrdenEnvio.Size = new System.Drawing.Size(260, 34);
            this.btnFase3OrdenEnvio.TabIndex = 1;
            this.btnFase3OrdenEnvio.Text = "10. Programación de Envío";
            this.btnFase3OrdenEnvio.UseVisualStyleBackColor = true;
            this.btnFase3OrdenEnvio.Click += new System.EventHandler(this.btnFase3OrdenEnvio_Click);
            // 
            // btnFase3GuiaRemision
            // 
            this.btnFase3GuiaRemision.Location = new System.Drawing.Point(20, 118);
            this.btnFase3GuiaRemision.Name = "btnFase3GuiaRemision";
            this.btnFase3GuiaRemision.Size = new System.Drawing.Size(260, 34);
            this.btnFase3GuiaRemision.TabIndex = 2;
            this.btnFase3GuiaRemision.Text = "11. Despacho de Producto";
            this.btnFase3GuiaRemision.UseVisualStyleBackColor = true;
            this.btnFase3GuiaRemision.Click += new System.EventHandler(this.btnFase3GuiaRemision_Click);
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 496);
            this.Controls.Add(this.grpFase3);
            this.Controls.Add(this.grpFase2);
            this.Controls.Add(this.grpFase1);
            this.Controls.Add(this.grpEstadoSistema);
            this.Controls.Add(this.menuPrincipal);
            this.MainMenuStrip = this.menuPrincipal;
            this.Name = "FrmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión - Molino de Alimentos Balanceados";
            this.Load += new System.EventHandler(this.FrmMenuPrincipal_Load);
            this.menuPrincipal.ResumeLayout(false);
            this.menuPrincipal.PerformLayout();
            this.grpEstadoSistema.ResumeLayout(false);
            this.grpEstadoSistema.PerformLayout();
            this.grpFase1.ResumeLayout(false);
            this.grpFase2.ResumeLayout(false);
            this.grpFase3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem mnuAlmacen;
        private System.Windows.Forms.ToolStripMenuItem mnuAlmacenMantenedores;
        private System.Windows.Forms.ToolStripMenuItem mnuMantProveedor;
        private System.Windows.Forms.ToolStripMenuItem mnuMantFormaPago;
        private System.Windows.Forms.ToolStripMenuItem mnuMantMateriaPrima;
        private System.Windows.Forms.ToolStripMenuItem mnuMantSilo;
        private System.Windows.Forms.ToolStripMenuItem mnuMantUbicacionAlmacen;
        private System.Windows.Forms.ToolStripMenuItem mnuAlmacenOperaciones;
        private System.Windows.Forms.ToolStripMenuItem mnuOpOrdenCompra;
        private System.Windows.Forms.ToolStripMenuItem mnuOpNotaIngreso;
        private System.Windows.Forms.ToolStripMenuItem mnuOpSalidaAbastecimiento;
        private System.Windows.Forms.ToolStripMenuItem mnuOpConstanciaInternamiento;
        private System.Windows.Forms.ToolStripMenuItem mnuOpGuiaRemision;
        private System.Windows.Forms.ToolStripMenuItem mnuAlmacenConsultas;
        private System.Windows.Forms.ToolStripMenuItem mnuConsOrdenesCompra;
        private System.Windows.Forms.ToolStripMenuItem mnuConsExistenciasSilo;
        private System.Windows.Forms.ToolStripMenuItem mnuConsMovimientosAlmacen;
        private System.Windows.Forms.ToolStripMenuItem mnuVentas;
        private System.Windows.Forms.ToolStripMenuItem mnuVentasMantenedores;
        private System.Windows.Forms.ToolStripMenuItem mnuMantCliente;
        private System.Windows.Forms.ToolStripMenuItem mnuMantProductoBalanceado;
        private System.Windows.Forms.ToolStripMenuItem mnuMantTransportista;
        private System.Windows.Forms.ToolStripMenuItem mnuMantUnidadVehicular;
        private System.Windows.Forms.ToolStripMenuItem mnuVentasOperaciones;
        private System.Windows.Forms.ToolStripMenuItem mnuOpPedidoVenta;
        private System.Windows.Forms.ToolStripMenuItem mnuOpOrdenFabricacion;
        private System.Windows.Forms.ToolStripMenuItem mnuOpOrdenEnvio;
        private System.Windows.Forms.ToolStripMenuItem mnuVentasConsultas;
        private System.Windows.Forms.ToolStripMenuItem mnuConsPedidosVenta;
        private System.Windows.Forms.ToolStripMenuItem mnuConsConstanciasDisponibles;
        private System.Windows.Forms.ToolStripMenuItem mnuConsOrdenesEnvio;
        private System.Windows.Forms.ToolStripMenuItem mnuProduccion;
        private System.Windows.Forms.ToolStripMenuItem mnuProduccionMantenedores;
        private System.Windows.Forms.ToolStripMenuItem mnuMantFormulaNutricional;
        private System.Windows.Forms.ToolStripMenuItem mnuMantOperarioProduccion;
        private System.Windows.Forms.ToolStripMenuItem mnuProduccionOperaciones;
        private System.Windows.Forms.ToolStripMenuItem mnuOpSolicitudMateriaPrima;
        private System.Windows.Forms.ToolStripMenuItem mnuOpLoteProducto;
        private System.Windows.Forms.ToolStripMenuItem mnuOpNotaTransferencia;
        private System.Windows.Forms.ToolStripMenuItem mnuProduccionConsultas;
        private System.Windows.Forms.ToolStripMenuItem mnuConsOrdenesFabricacion;
        private System.Windows.Forms.ToolStripMenuItem mnuConsLotesProducto;
        private System.Windows.Forms.ToolStripMenuItem mnuConsNotasTransferencia;
        private System.Windows.Forms.GroupBox grpEstadoSistema;
        private System.Windows.Forms.Label lblTituloSistema;
        private System.Windows.Forms.Label lblEstadoConexion;
        private System.Windows.Forms.Button btnProbarConexion;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpFase1;
        private System.Windows.Forms.Button btnFase1OrdenCompra;
        private System.Windows.Forms.Button btnFase1NotaIngreso;
        private System.Windows.Forms.GroupBox grpFase2;
        private System.Windows.Forms.Button btnFase2PedidoVenta;
        private System.Windows.Forms.Button btnFase2OrdenFabricacion;
        private System.Windows.Forms.Button btnFase2SolicitudMP;
        private System.Windows.Forms.Button btnFase2SalidaAbastecimiento;
        private System.Windows.Forms.Button btnFase2LoteProducto;
        private System.Windows.Forms.Button btnFase2NotaTransferencia;
        private System.Windows.Forms.GroupBox grpFase3;
        private System.Windows.Forms.Button btnFase3ConstanciaInternamiento;
        private System.Windows.Forms.Button btnFase3OrdenEnvio;
        private System.Windows.Forms.Button btnFase3GuiaRemision;
    }
}
