USE [BD_MolinoBalanceados]
GO

IF EXISTS (SELECT 1 FROM dbo.Proveedor)
BEGIN

    RETURN;
END
GO

BEGIN TRY

    DECLARE @IdProv1 INT, @IdProv2 INT, @IdProv3 INT;
    EXEC dbo.sp_Proveedor_Insertar
        @Ruc = N'20131548791',
        @RazonSocial = N'Agroindustrias Granos del Norte S.A.C.',
        @Direccion = N'Panamericana Norte Km 562, Parque Industrial, Trujillo',
        @Telefono = N'044-284510',
        @Correo = N'ventas@granosdelnorte.com.pe',
        @IdProveedor = @IdProv1 OUTPUT;

    EXEC dbo.sp_Proveedor_Insertar
        @Ruc = N'20458796325',
        @RazonSocial = N'Importadora Oleaginosa Pacífico S.A.',
        @Direccion = N'Av. Argentina 3420, Zona Industrial, Callao',
        @Telefono = N'01-4528930',
        @Correo = N'comercial@oleaginosapacifico.pe',
        @IdProveedor = @IdProv2 OUTPUT;

    EXEC dbo.sp_Proveedor_Insertar
        @Ruc = N'20569874123',
        @RazonSocial = N'NutriAditivos Pecuarios Andinos S.A.C.',
        @Direccion = N'Av. Nicolás Ayllón 1980, Ate, Lima',
        @Telefono = N'01-3267415',
        @Correo = N'pedidos@nutriaditivos.com.pe',
        @IdProveedor = @IdProv3 OUTPUT;

    DECLARE @IdFPContado INT, @IdFPCred15 INT, @IdFPCred30 INT;
    EXEC dbo.sp_FormaPago_Insertar @Codigo = N'FP-CONT', @Descripcion = N'Contado Contra Entrega',     @DiasCredito = 0,  @IdFormaPago = @IdFPContado OUTPUT;
    EXEC dbo.sp_FormaPago_Insertar @Codigo = N'FP-CR15', @Descripcion = N'Crédito Comercial 15 Días',  @DiasCredito = 15, @IdFormaPago = @IdFPCred15 OUTPUT;
    EXEC dbo.sp_FormaPago_Insertar @Codigo = N'FP-CR30', @Descripcion = N'Crédito Corporativo 30 Días', @DiasCredito = 30, @IdFormaPago = @IdFPCred30 OUTPUT;

    DECLARE @IdMPMaiz INT, @IdMPSoya INT, @IdMPSorgo INT, @IdMPCalcio INT, @IdMPPremezcla INT;
    EXEC dbo.sp_MateriaPrima_Insertar @Codigo = N'MP-MAIZ', @Nombre = N'Maíz amarillo',        @UnidadMedida = N'TONELADA', @StockMinimo = 40.00, @IdMateriaPrima = @IdMPMaiz OUTPUT;
    EXEC dbo.sp_MateriaPrima_Insertar @Codigo = N'MP-SOYA', @Nombre = N'Torta de soya',        @UnidadMedida = N'TONELADA', @StockMinimo = 25.00, @IdMateriaPrima = @IdMPSoya OUTPUT;
    EXEC dbo.sp_MateriaPrima_Insertar @Codigo = N'MP-SORG', @Nombre = N'Sorgo',                @UnidadMedida = N'TONELADA', @StockMinimo = 20.00, @IdMateriaPrima = @IdMPSorgo OUTPUT;
    EXEC dbo.sp_MateriaPrima_Insertar @Codigo = N'MP-CALC', @Nombre = N'Carbonato de calcio',  @UnidadMedida = N'TONELADA', @StockMinimo = 5.00,  @IdMateriaPrima = @IdMPCalcio OUTPUT;
    EXEC dbo.sp_MateriaPrima_Insertar @Codigo = N'MP-PREM', @Nombre = N'Premezcla vitamínica', @UnidadMedida = N'TONELADA', @StockMinimo = 3.00,  @IdMateriaPrima = @IdMPPremezcla OUTPUT;

    DECLARE @IdSilo1 INT, @IdSilo2 INT, @IdSilo3 INT, @IdSilo4 INT;
    EXEC dbo.sp_Silo_Insertar @Codigo = N'SIL-01', @Nombre = N'Silo Acopio 01 - Maíz Amarillo',          @CapacidadToneladas = 150.00, @EstadoOperativo = N'OPERATIVO', @IdSilo = @IdSilo1 OUTPUT;
    EXEC dbo.sp_Silo_Insertar @Codigo = N'SIL-02', @Nombre = N'Silo Acopio 02 - Torta de Soya',          @CapacidadToneladas = 100.00, @EstadoOperativo = N'OPERATIVO', @IdSilo = @IdSilo2 OUTPUT;
    EXEC dbo.sp_Silo_Insertar @Codigo = N'SIL-03', @Nombre = N'Silo Acopio 03 - Sorgo',                  @CapacidadToneladas = 80.00,  @EstadoOperativo = N'OPERATIVO', @IdSilo = @IdSilo3 OUTPUT;
    EXEC dbo.sp_Silo_Insertar @Codigo = N'SIL-04', @Nombre = N'Silo Dosificador 04 - Calcio y Aditivos', @CapacidadToneladas = 40.00,  @EstadoOperativo = N'OPERATIVO', @IdSilo = @IdSilo4 OUTPUT;

    DECLARE @IdUbi1 INT, @IdUbi2 INT, @IdUbi3 INT, @IdUbi4 INT;
    EXEC dbo.sp_UbicacionAlmacen_Insertar @Codigo = N'UBI-A01', @Zona = N'ZONA A - AVICOLA INICIO',      @Pasillo = N'PASILLO 01', @CapacidadSacos = 1000, @IdUbicacion = @IdUbi1 OUTPUT;
    EXEC dbo.sp_UbicacionAlmacen_Insertar @Codigo = N'UBI-A02', @Zona = N'ZONA A - AVICOLA CRECIMIENTO', @Pasillo = N'PASILLO 02', @CapacidadSacos = 1000, @IdUbicacion = @IdUbi2 OUTPUT;
    EXEC dbo.sp_UbicacionAlmacen_Insertar @Codigo = N'UBI-B01', @Zona = N'ZONA B - AVICOLA ENGORDE',     @Pasillo = N'PASILLO 01', @CapacidadSacos = 1500, @IdUbicacion = @IdUbi3 OUTPUT;
    EXEC dbo.sp_UbicacionAlmacen_Insertar @Codigo = N'UBI-C01', @Zona = N'ZONA C - DESPACHO RAPIDO',     @Pasillo = N'PASILLO 01', @CapacidadSacos = 800,  @IdUbicacion = @IdUbi4 OUTPUT;

    DECLARE @IdCli1 INT, @IdCli2 INT, @IdCli3 INT;
    EXEC dbo.sp_Cliente_Insertar
        @TipoDocumento = N'RUC', @NumeroDocumento = N'20514789632',
        @RazonSocial = N'Granja Avícola Santa Rosa S.A.C.',
        @DireccionEntrega = N'Fundo Santa Rosa Lote 14, Valle Virú, La Libertad',
        @Telefono = N'948125630', @Correo = N'logistica@avicolasantarosa.pe',
        @IdCliente = @IdCli1 OUTPUT;

    EXEC dbo.sp_Cliente_Insertar
        @TipoDocumento = N'RUC', @NumeroDocumento = N'20589632147',
        @RazonSocial = N'Agropecuaria Valle Chicama E.I.R.L.',
        @DireccionEntrega = N'Carretera Paiján Km 8.5, Ascope, La Libertad',
        @Telefono = N'949874120', @Correo = N'compras@vallechicama.com.pe',
        @IdCliente = @IdCli2 OUTPUT;

    EXEC dbo.sp_Cliente_Insertar
        @TipoDocumento = N'RUC', @NumeroDocumento = N'20604578129',
        @RazonSocial = N'Corporación Pecuaria del Norte S.A.',
        @DireccionEntrega = N'Sector Pampa La Victoria Parcela 22, Lambayeque',
        @Telefono = N'974563210', @Correo = N'abastecimiento@pecuarianorte.pe',
        @IdCliente = @IdCli3 OUTPUT;

    DECLARE @IdProdInicio INT, @IdProdCrecimiento INT, @IdProdEngorde INT;
    EXEC dbo.sp_ProductoBalanceado_Insertar @Codigo = N'PB-INI-50', @Nombre = N'Alimento Balanceado Avícola Inicio',      @EtapaNutricional = N'INICIO',      @PesoSacoKg = 50, @PrecioPorTonelada = 1850.00, @IdProducto = @IdProdInicio OUTPUT;
    EXEC dbo.sp_ProductoBalanceado_Insertar @Codigo = N'PB-CRE-50', @Nombre = N'Alimento Balanceado Avícola Crecimiento', @EtapaNutricional = N'CRECIMIENTO', @PesoSacoKg = 50, @PrecioPorTonelada = 1720.00, @IdProducto = @IdProdCrecimiento OUTPUT;
    EXEC dbo.sp_ProductoBalanceado_Insertar @Codigo = N'PB-ENG-50', @Nombre = N'Alimento Balanceado Avícola Engorde',     @EtapaNutricional = N'ENGORDE',     @PesoSacoKg = 50, @PrecioPorTonelada = 1640.00, @IdProducto = @IdProdEngorde OUTPUT;

    DECLARE @IdFormInicio INT, @IdFormCrecimiento INT, @IdFormEngorde INT;
    DECLARE @DetFormInicio      dbo.TipoFormulaDetalle;
    DECLARE @DetFormCrecimiento dbo.TipoFormulaDetalle;
    DECLARE @DetFormEngorde     dbo.TipoFormulaDetalle;

    INSERT INTO @DetFormInicio (IdMateriaPrima, Porcentaje) VALUES
        (@IdMPMaiz,      52.00),
        (@IdMPSoya,      33.00),
        (@IdMPSorgo,     10.00),
        (@IdMPCalcio,     3.00),
        (@IdMPPremezcla,  2.00);

    EXEC dbo.sp_FormulaNutricional_Insertar
        @Codigo = N'FOR-INI-01',
        @Nombre = N'Fórmula Avícola Inicio Alta Proteína V1',
        @IdProducto = @IdProdInicio,
        @Observacion = N'Dosificación para etapa inicial de 1 a 21 días',
        @Detalles = @DetFormInicio,
        @IdFormula = @IdFormInicio OUTPUT;

    INSERT INTO @DetFormCrecimiento (IdMateriaPrima, Porcentaje) VALUES
        (@IdMPMaiz,      58.00),
        (@IdMPSoya,      26.00),
        (@IdMPSorgo,     11.00),
        (@IdMPCalcio,     3.00),
        (@IdMPPremezcla,  2.00);

    EXEC dbo.sp_FormulaNutricional_Insertar
        @Codigo = N'FOR-CRE-01',
        @Nombre = N'Fórmula Avícola Crecimiento Estándar V1',
        @IdProducto = @IdProdCrecimiento,
        @Observacion = N'Dosificación para desarrollo de 22 a 35 días',
        @Detalles = @DetFormCrecimiento,
        @IdFormula = @IdFormCrecimiento OUTPUT;

    INSERT INTO @DetFormEngorde (IdMateriaPrima, Porcentaje) VALUES
        (@IdMPMaiz,      62.00),
        (@IdMPSoya,      20.00),
        (@IdMPSorgo,     13.00),
        (@IdMPCalcio,     3.50),
        (@IdMPPremezcla,  1.50);

    EXEC dbo.sp_FormulaNutricional_Insertar
        @Codigo = N'FOR-ENG-01',
        @Nombre = N'Fórmula Avícola Engorde Energética V1',
        @IdProducto = @IdProdEngorde,
        @Observacion = N'Dosificación final de engorde de 36 a 45 días',
        @Detalles = @DetFormEngorde,
        @IdFormula = @IdFormEngorde OUTPUT;

    DECLARE @IdTransp1 INT, @IdTransp2 INT;
    EXEC dbo.sp_Transportista_Insertar
        @Ruc = N'20481122339',
        @RazonSocial = N'Transportes de Carga Rápida Norte S.A.C.',
        @LicenciaConducir = N'Q45871236',
        @Telefono = N'944512369',
        @IdTransportista = @IdTransp1 OUTPUT;

    EXEC dbo.sp_Transportista_Insertar
        @Ruc = N'20534455661',
        @RazonSocial = N'Logística Terrestre Andina E.I.R.L.',
        @LicenciaConducir = N'M71258963',
        @Telefono = N'956841230',
        @IdTransportista = @IdTransp2 OUTPUT;

    DECLARE @IdUnidad1 INT, @IdUnidad2 INT;
    EXEC dbo.sp_UnidadVehicular_Insertar
        @IdTransportista = @IdTransp1,
        @Placa = N'T4K-891',
        @Marca = N'Scania R450',
        @CapacidadToneladas = 30.00,
        @IdUnidadVehicular = @IdUnidad1 OUTPUT;

    EXEC dbo.sp_UnidadVehicular_Insertar
        @IdTransportista = @IdTransp2,
        @Placa = N'M2P-945',
        @Marca = N'Volvo FH460',
        @CapacidadToneladas = 20.00,
        @IdUnidadVehicular = @IdUnidad2 OUTPUT;

    DECLARE @IdOp1 INT, @IdOp2 INT, @IdOp3 INT;
    EXEC dbo.sp_OperarioProduccion_Insertar @Dni = N'45871236', @Nombres = N'Juan Carlos',  @Apellidos = N'Quispe Rojas',    @TurnoHabitual = N'MAÑANA', @Telefono = N'961245780', @IdOperario = @IdOp1 OUTPUT;
    EXEC dbo.sp_OperarioProduccion_Insertar @Dni = N'71258963', @Nombres = N'Luis Alberto', @Apellidos = N'Mendoza Paredes', @TurnoHabitual = N'TARDE',  @Telefono = N'962358941', @IdOperario = @IdOp2 OUTPUT;
    EXEC dbo.sp_OperarioProduccion_Insertar @Dni = N'48963214', @Nombres = N'Pedro Miguel', @Apellidos = N'Salazar Huamán',  @TurnoHabitual = N'NOCHE',  @Telefono = N'963471258', @IdOperario = @IdOp3 OUTPUT;

    DECLARE @IdOC1 INT, @IdNI1 INT, @EstNI1 NVARCHAR(30);
    DECLARE @DetOC1 dbo.TipoDetalleOrdenCompra;
    INSERT INTO @DetOC1 (IdMateriaPrima, CantidadToneladas, PrecioUnitario) VALUES
        (@IdMPMaiz,  30.00, 1120.00),
        (@IdMPSoya,  18.00, 1980.00),
        (@IdMPSorgo,  8.00, 1040.00);

    EXEC dbo.sp_OrdenCompra_Registrar
        @IdProveedor = @IdProv1,
        @IdFormaPago = @IdFPCred15,
        @Observacion = N'Abastecimiento inicial de granos - campaña anterior',
        @Detalles = @DetOC1,
        @IdOrdenCompra = @IdOC1 OUTPUT;

    EXEC dbo.sp_OrdenCompra_EnviarProveedor @IdOrdenCompra = @IdOC1;

    DECLARE @DetNI1 dbo.TipoDetalleNotaIngreso;
    INSERT INTO @DetNI1 (IdMateriaPrima, IdSilo, CantidadToneladas, PorcentajeHumedad) VALUES
        (@IdMPMaiz,  @IdSilo1, 30.00, 11.80),
        (@IdMPSoya,  @IdSilo2, 18.00, 11.20),
        (@IdMPSorgo, @IdSilo3,  8.00, 12.10);

    EXEC dbo.sp_NotaIngreso_Registrar
        @IdOrdenCompra = @IdOC1,
        @GuiaProveedor = N'001-004512',
        @FechaIngreso  = '2026-11-02T08:30:00',
        @Detalles      = @DetNI1,
        @IdNotaIngreso = @IdNI1 OUTPUT,
        @EstadoRegistrado = @EstNI1 OUTPUT;

    DECLARE @IdOC2 INT, @IdNI2A INT, @IdNI2B INT, @EstNI2 NVARCHAR(30);
    DECLARE @DetOC2 dbo.TipoDetalleOrdenCompra;
    INSERT INTO @DetOC2 (IdMateriaPrima, CantidadToneladas, PrecioUnitario) VALUES
        (@IdMPCalcio,    10.00,  480.00),
        (@IdMPPremezcla,  6.00, 6200.00);

    EXEC dbo.sp_OrdenCompra_Registrar
        @IdProveedor = @IdProv3,
        @IdFormaPago = @IdFPCred30,
        @Observacion = N'Compra programada de calcio y premezcla vitamínica en dos entregas',
        @Detalles = @DetOC2,
        @IdOrdenCompra = @IdOC2 OUTPUT;

    EXEC dbo.sp_OrdenCompra_EnviarProveedor @IdOrdenCompra = @IdOC2;

    DECLARE @DetNI2A dbo.TipoDetalleNotaIngreso;
    INSERT INTO @DetNI2A (IdMateriaPrima, IdSilo, CantidadToneladas, PorcentajeHumedad) VALUES
        (@IdMPCalcio,    @IdSilo4, 6.00, 2.50),
        (@IdMPPremezcla, @IdSilo4, 3.50, 3.00);

    EXEC dbo.sp_NotaIngreso_Registrar
        @IdOrdenCompra = @IdOC2,
        @GuiaProveedor = N'002-001890',
        @FechaIngreso  = '2026-11-07T09:15:00',
        @Detalles      = @DetNI2A,
        @IdNotaIngreso = @IdNI2A OUTPUT,
        @EstadoRegistrado = @EstNI2 OUTPUT;

    DECLARE @DetNI2B dbo.TipoDetalleNotaIngreso;
    INSERT INTO @DetNI2B (IdMateriaPrima, IdSilo, CantidadToneladas, PorcentajeHumedad) VALUES
        (@IdMPCalcio,    @IdSilo4, 4.00, 2.40),
        (@IdMPPremezcla, @IdSilo4, 2.50, 2.90);

    EXEC dbo.sp_NotaIngreso_Registrar
        @IdOrdenCompra = @IdOC2,
        @GuiaProveedor = N'002-002104',
        @FechaIngreso  = '2026-11-24T10:40:00',
        @Detalles      = @DetNI2B,
        @IdNotaIngreso = @IdNI2B OUTPUT,
        @EstadoRegistrado = @EstNI2 OUTPUT;

    DECLARE @IdOC3 INT, @IdNIRechazada INT, @IdNIReciente INT, @EstNI3 NVARCHAR(30);
    DECLARE @DetOC3 dbo.TipoDetalleOrdenCompra;
    INSERT INTO @DetOC3 (IdMateriaPrima, CantidadToneladas, PrecioUnitario) VALUES
        (@IdMPMaiz,  35.00, 1140.00),
        (@IdMPSoya,  20.00, 2010.00),
        (@IdMPSorgo,  9.00, 1060.00);

    EXEC dbo.sp_OrdenCompra_Registrar
        @IdProveedor = @IdProv2,
        @IdFormaPago = @IdFPContado,
        @Observacion = N'Reposición reciente de granos principales',
        @Detalles = @DetOC3,
        @IdOrdenCompra = @IdOC3 OUTPUT;

    EXEC dbo.sp_OrdenCompra_EnviarProveedor @IdOrdenCompra = @IdOC3;

    DECLARE @DetNIHumeda dbo.TipoDetalleNotaIngreso;
    INSERT INTO @DetNIHumeda (IdMateriaPrima, IdSilo, CantidadToneladas, PorcentajeHumedad) VALUES
        (@IdMPMaiz, @IdSilo1, 20.00, 15.60);

    EXEC dbo.sp_NotaIngreso_Registrar
        @IdOrdenCompra      = @IdOC3,
        @GuiaProveedor      = N'004-008811',
        @FechaIngreso       = '2026-11-21T15:20:00',
        @ObservacionRechazo = N'Camión devuelto en balanza por grano húmedo.',
        @Detalles           = @DetNIHumeda,
        @IdNotaIngreso      = @IdNIRechazada OUTPUT,
        @EstadoRegistrado   = @EstNI3 OUTPUT;

    DECLARE @DetNIReciente dbo.TipoDetalleNotaIngreso;
    INSERT INTO @DetNIReciente (IdMateriaPrima, IdSilo, CantidadToneladas, PorcentajeHumedad) VALUES
        (@IdMPMaiz,  @IdSilo1, 35.00, 12.40),
        (@IdMPSoya,  @IdSilo2, 20.00, 11.60),
        (@IdMPSorgo, @IdSilo3,  9.00, 12.30);

    EXEC dbo.sp_NotaIngreso_Registrar
        @IdOrdenCompra    = @IdOC3,
        @GuiaProveedor    = N'004-008845',
        @FechaIngreso     = '2026-11-23T11:00:00',
        @Detalles         = @DetNIReciente,
        @IdNotaIngreso    = @IdNIReciente OUTPUT,
        @EstadoRegistrado = @EstNI3 OUTPUT;

    DECLARE @IdPV1 INT, @EstPV1 NVARCHAR(30), @IdOF1 INT, @IdSMP1 INT, @IdSal1 INT, @EstSal1 NVARCHAR(30);
    DECLARE @IdLP1 INT, @IdNT1 INT, @IdCI1 INT, @IdOE1 INT, @EstOE1 NVARCHAR(30), @IdGR1 INT;
    DECLARE @FechaLim1 DATETIME = DATEADD(DAY, 5, GETDATE());
    DECLARE @DetPV1 dbo.TipoDetallePedidoVenta;

    INSERT INTO @DetPV1 (IdProducto, CantidadSacos) VALUES (@IdProdInicio, 80);

    EXEC dbo.sp_PedidoVenta_Registrar
        @IdCliente          = @IdCli1,
        @FechaLimiteEntrega = @FechaLim1,
        @Detalles           = @DetPV1,
        @IdPedidoVenta      = @IdPV1 OUTPUT,
        @EstadoRegistrado   = @EstPV1 OUTPUT;

    EXEC dbo.sp_OrdenFabricacion_Registrar
        @IdPedidoVenta      = @IdPV1,
        @Observacion        = N'Prioridad comercial Granja Santa Rosa',
        @IdOrdenFabricacion = @IdOF1 OUTPUT;

    EXEC dbo.sp_OrdenFabricacion_ConfirmarRecepcion @IdOrdenFabricacion = @IdOF1;

    EXEC dbo.sp_SolicitudMateriaPrima_Registrar
        @IdOrdenFabricacion = @IdOF1,
        @Observacion        = N'Dosificación automática según fórmula vigente Inicio',
        @IdSolicitudMP      = @IdSMP1 OUTPUT;

    EXEC dbo.sp_SalidaAbastecimiento_Registrar
        @IdSolicitudMP    = @IdSMP1,
        @IdSalida         = @IdSal1 OUTPUT,
        @EstadoRegistrado = @EstSal1 OUTPUT;

    EXEC dbo.sp_LoteProducto_Registrar
        @IdOrdenFabricacion    = @IdOF1,
        @IdSalida              = @IdSal1,
        @IdOperario            = @IdOp1,
        @InsumosCompletos      = 1,
        @TemperaturaPeletizado = 82.50,
        @CantidadSacos         = 80,
        @IdLoteProducto        = @IdLP1 OUTPUT;

    DECLARE @DetNT1 dbo.TipoDetalleNotaTransferencia;
    INSERT INTO @DetNT1 (IdLoteProducto, CantidadSacos) VALUES (@IdLP1, 80);

    EXEC dbo.sp_NotaTransferencia_Registrar
        @Detalles            = @DetNT1,
        @IdNotaTransferencia = @IdNT1 OUTPUT;

    EXEC dbo.sp_NotaTransferencia_ValidarRecepcion
        @IdNotaTransferencia = @IdNT1,
        @Conforme            = 1,
        @ObservacionAlmacen  = N'Conteo de 80 sacos y sellado verificados sin observaciones.';

    EXEC dbo.sp_ConstanciaInternamiento_Registrar
        @IdNotaTransferencia = @IdNT1,
        @IdUbicacion         = @IdUbi1,
        @CantidadSacos       = 80,
        @Observacion         = N'Lote ubicado en Zona A Pasillo 01',
        @IdConstancia        = @IdCI1 OUTPUT;

    EXEC dbo.sp_OrdenEnvio_Registrar
        @IdPedidoVenta     = @IdPV1,
        @IdConstancia      = @IdCI1,
        @IdTransportista   = @IdTransp1,
        @IdUnidadVehicular = @IdUnidad1,
        @TarifaFlete       = 420.00,
        @IdOrdenEnvio      = @IdOE1 OUTPUT,
        @EstadoRegistrado  = @EstOE1 OUTPUT;

    EXEC dbo.sp_GuiaRemision_Registrar
        @IdOrdenEnvio   = @IdOE1,
        @IdGuiaRemision = @IdGR1 OUTPUT;

    EXEC dbo.sp_GuiaRemision_AutorizarSalida
        @IdGuiaRemision         = @IdGR1,
        @CantidadFisicaValidada = 80;

    EXEC dbo.sp_GuiaRemision_RegistrarCargoEntrega
        @IdGuiaRemision     = @IdGR1,
        @CodigoCargoEntrega = N'CARGO-2026-0001';

    DECLARE @IdPV2 INT, @EstPV2 NVARCHAR(30), @IdOF2 INT, @IdSMP2 INT, @IdSal2 INT, @EstSal2 NVARCHAR(30);
    DECLARE @IdLP2 INT, @IdNT2 INT, @IdCI2 INT;
    DECLARE @FechaLim2 DATETIME = DATEADD(DAY, 7, GETDATE());
    DECLARE @DetPV2 dbo.TipoDetallePedidoVenta;

    INSERT INTO @DetPV2 (IdProducto, CantidadSacos) VALUES (@IdProdCrecimiento, 100);

    EXEC dbo.sp_PedidoVenta_Registrar
        @IdCliente          = @IdCli2,
        @FechaLimiteEntrega = @FechaLim2,
        @Detalles           = @DetPV2,
        @IdPedidoVenta      = @IdPV2 OUTPUT,
        @EstadoRegistrado   = @EstPV2 OUTPUT;

    EXEC dbo.sp_OrdenFabricacion_Registrar
        @IdPedidoVenta      = @IdPV2,
        @Observacion        = N'Lote de Crecimiento para Agropecuaria Valle Chicama',
        @IdOrdenFabricacion = @IdOF2 OUTPUT;

    EXEC dbo.sp_OrdenFabricacion_ConfirmarRecepcion @IdOrdenFabricacion = @IdOF2;

    EXEC dbo.sp_SolicitudMateriaPrima_Registrar
        @IdOrdenFabricacion = @IdOF2,
        @IdSolicitudMP      = @IdSMP2 OUTPUT;

    EXEC dbo.sp_SalidaAbastecimiento_Registrar
        @IdSolicitudMP    = @IdSMP2,
        @IdSalida         = @IdSal2 OUTPUT,
        @EstadoRegistrado = @EstSal2 OUTPUT;

    EXEC dbo.sp_LoteProducto_Registrar
        @IdOrdenFabricacion    = @IdOF2,
        @IdSalida              = @IdSal2,
        @IdOperario            = @IdOp2,
        @InsumosCompletos      = 1,
        @TemperaturaPeletizado = 83.40,
        @CantidadSacos         = 100,
        @IdLoteProducto        = @IdLP2 OUTPUT;

    DECLARE @DetNT2 dbo.TipoDetalleNotaTransferencia;
    INSERT INTO @DetNT2 (IdLoteProducto, CantidadSacos) VALUES (@IdLP2, 100);

    EXEC dbo.sp_NotaTransferencia_Registrar
        @Detalles            = @DetNT2,
        @IdNotaTransferencia = @IdNT2 OUTPUT;

    EXEC dbo.sp_NotaTransferencia_ValidarRecepcion
        @IdNotaTransferencia = @IdNT2,
        @Conforme            = 1,
        @ObservacionAlmacen  = N'100 sacos de 50 kg recepcionados conformes.';

    EXEC dbo.sp_ConstanciaInternamiento_Registrar
        @IdNotaTransferencia = @IdNT2,
        @IdUbicacion         = @IdUbi2,
        @CantidadSacos       = 100,
        @Observacion         = N'Disponible para programación de Orden de Envío',
        @IdConstancia        = @IdCI2 OUTPUT;

    DECLARE @IdPV3 INT, @EstPV3 NVARCHAR(30), @IdOF3 INT, @IdOEPostergado INT, @EstOE3 NVARCHAR(30);
    DECLARE @FechaLim3 DATETIME = DATEADD(DAY, 10, GETDATE());
    DECLARE @DetPV3 dbo.TipoDetallePedidoVenta;

    INSERT INTO @DetPV3 (IdProducto, CantidadSacos) VALUES (@IdProdEngorde, 120);

    EXEC dbo.sp_PedidoVenta_Registrar
        @IdCliente          = @IdCli3,
        @FechaLimiteEntrega = @FechaLim3,
        @Detalles           = @DetPV3,
        @IdPedidoVenta      = @IdPV3 OUTPUT,
        @EstadoRegistrado   = @EstPV3 OUTPUT;

    EXEC dbo.sp_OrdenFabricacion_Registrar
        @IdPedidoVenta      = @IdPV3,
        @Observacion        = N'En bandeja de Producción listo para dosificar',
        @IdOrdenFabricacion = @IdOF3 OUTPUT;

    EXEC dbo.sp_OrdenFabricacion_ConfirmarRecepcion @IdOrdenFabricacion = @IdOF3;

    EXEC dbo.sp_OrdenEnvio_Registrar
        @IdPedidoVenta      = @IdPV3,
        @MotivoPostergacion = N'El lote de Engorde aún se encuentra en etapa de molienda en planta.',
        @IdOrdenEnvio       = @IdOEPostergado OUTPUT,
        @EstadoRegistrado   = @EstOE3 OUTPUT;

    DECLARE @IdPVRechazado INT, @EstPV4 NVARCHAR(30);
    DECLARE @FechaLim4 DATETIME = DATEADD(DAY, 4, GETDATE());
    DECLARE @DetPV4 dbo.TipoDetallePedidoVenta;

    INSERT INTO @DetPV4 (IdProducto, CantidadSacos) VALUES (@IdProdInicio, 10);

    EXEC dbo.sp_PedidoVenta_Registrar
        @IdCliente          = @IdCli1,
        @FechaLimiteEntrega = @FechaLim4,
        @Detalles           = @DetPV4,
        @IdPedidoVenta      = @IdPVRechazado OUTPUT,
        @EstadoRegistrado   = @EstPV4 OUTPUT;

END TRY
BEGIN CATCH

    THROW;
END CATCH
GO
