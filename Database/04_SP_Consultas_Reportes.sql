USE [BD_MolinoBalanceados]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_OrdenesCompra]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_OrdenesCompra]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_ExistenciasSilo]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_ExistenciasSilo]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_MovimientosAlmacen]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_MovimientosAlmacen]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_PedidosVenta]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_PedidosVenta]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_ConstanciasDisponibles]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_ConstanciasDisponibles]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_OrdenesEnvio]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_OrdenesEnvio]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_OrdenesFabricacion]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_OrdenesFabricacion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_LotesProducto]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_LotesProducto]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Consulta_NotasTransferencia]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Consulta_NotasTransferencia]
GO

CREATE PROCEDURE [dbo].[sp_Consulta_OrdenesCompra]
    @FechaInicio DATETIME     = NULL,
    @FechaFin    DATETIME     = NULL,
    @IdProveedor INT          = NULL,
    @Estado      NVARCHAR(30) = NULL
AS
BEGIN
    SELECT
        oc.IdOrdenCompra,
        oc.NumeroOrden,
        oc.FechaEmision,
        oc.FechaEnvio,
        oc.IdProveedor,
        p.Ruc AS RucProveedor,
        p.RazonSocial AS RazonSocialProveedor,
        fp.Descripcion AS FormaPago,
        ISNULL(res.TotalToneladasSolicitadas, 0.00) AS TotalToneladasSolicitadas,
        ISNULL(res.TotalToneladasRecibidas, 0.00) AS TotalToneladasRecibidas,
        oc.ImporteTotal,
        oc.Estado,
        oc.Observacion
    FROM dbo.OrdenCompra oc
    INNER JOIN dbo.Proveedor p ON oc.IdProveedor = p.IdProveedor
    INNER JOIN dbo.FormaPago fp ON oc.IdFormaPago = fp.IdFormaPago
    LEFT JOIN (
        SELECT
            IdOrdenCompra,
            SUM(CantidadToneladas) AS TotalToneladasSolicitadas,
            SUM(CantidadRecibidaToneladas) AS TotalToneladasRecibidas
        FROM dbo.DetalleOrdenCompra
        GROUP BY IdOrdenCompra
    ) res ON oc.IdOrdenCompra = res.IdOrdenCompra
    WHERE (@FechaInicio IS NULL OR oc.FechaEmision >= CAST(@FechaInicio AS DATE))
      AND (@FechaFin IS NULL OR oc.FechaEmision < DATEADD(DAY, 1, CAST(@FechaFin AS DATE)))
      AND (@IdProveedor IS NULL OR @IdProveedor = 0 OR oc.IdProveedor = @IdProveedor)
      AND (@Estado IS NULL OR LTRIM(RTRIM(@Estado)) = N'' OR oc.Estado = @Estado)
    ORDER BY oc.FechaEmision DESC, oc.IdOrdenCompra DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_ExistenciasSilo]
    @IdMateriaPrima INT = NULL,
    @IdSilo         INT = NULL
AS
BEGIN
    SELECT
        lmp.IdLoteMP,
        lmp.CodigoLoteMP,
        lmp.FechaIngreso,
        DATEDIFF(DAY, lmp.FechaIngreso, GETDATE()) AS DiasAntiguedad,
        lmp.IdSilo,
        s.Codigo AS CodigoSilo,
        s.Nombre AS NombreSilo,
        s.EstadoOperativo,
        s.CapacidadToneladas AS CapacidadSiloToneladas,
        s.StockActualToneladas AS StockTotalSiloToneladas,
        lmp.IdMateriaPrima,
        mp.Codigo AS CodigoMateriaPrima,
        mp.Nombre AS NombreMateriaPrima,
        lmp.PorcentajeHumedad,
        lmp.CantidadToneladas AS CantidadInicialToneladas,
        lmp.SaldoDisponibleToneladas,
        ni.NumeroNotaIngreso,
        lmp.GuiaProveedor,
        lmp.Estado
    FROM dbo.LoteMateriaPrima lmp
    INNER JOIN dbo.Silo s ON lmp.IdSilo = s.IdSilo
    INNER JOIN dbo.MateriaPrima mp ON lmp.IdMateriaPrima = mp.IdMateriaPrima
    INNER JOIN dbo.NotaIngreso ni ON lmp.IdNotaIngreso = ni.IdNotaIngreso
    WHERE lmp.Estado = N'ACTIVO'
      AND lmp.SaldoDisponibleToneladas > 0.00
      AND (@IdMateriaPrima IS NULL OR @IdMateriaPrima = 0 OR lmp.IdMateriaPrima = @IdMateriaPrima)
      AND (@IdSilo IS NULL OR @IdSilo = 0 OR lmp.IdSilo = @IdSilo)
    ORDER BY lmp.FechaIngreso ASC, lmp.IdLoteMP ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_MovimientosAlmacen]
    @FechaInicio    DATETIME     = NULL,
    @FechaFin       DATETIME     = NULL,
    @TipoMovimiento NVARCHAR(30) = NULL
AS
BEGIN
    ;WITH MovimientosUnificados AS (

        SELECT
            N'INGRESO' AS TipoMovimiento,
            ni.NumeroNotaIngreso AS NumeroDocumento,
            ni.FechaIngreso AS FechaMovimiento,
            mp.Nombre + N' (Lote ' + lmp.CodigoLoteMP + N')' AS DescripcionItem,
            s.Codigo + N' - ' + s.Nombre AS UbicacionOrigenDestino,
            lmp.CantidadToneladas AS Cantidad,
            N'TONELADAS' AS Unidad,
            oc.NumeroOrden + N' / Guía ' + ni.GuiaProveedor AS DocumentoReferencia,
            ni.Estado
        FROM dbo.NotaIngreso ni
        INNER JOIN dbo.LoteMateriaPrima lmp ON ni.IdNotaIngreso = lmp.IdNotaIngreso
        INNER JOIN dbo.MateriaPrima mp ON lmp.IdMateriaPrima = mp.IdMateriaPrima
        INNER JOIN dbo.Silo s ON lmp.IdSilo = s.IdSilo
        INNER JOIN dbo.OrdenCompra oc ON ni.IdOrdenCompra = oc.IdOrdenCompra
        WHERE ni.Estado = N'CONFIRMADO'

        UNION ALL

        SELECT
            N'ABASTECIMIENTO' AS TipoMovimiento,
            sa.NumeroSalida AS NumeroDocumento,
            sa.FechaSalida AS FechaMovimiento,
            mp.Nombre + N' (Lote ' + lmp.CodigoLoteMP + N')' AS DescripcionItem,
            s.Codigo + N' -> Planta Molienda' AS UbicacionOrigenDestino,
            dsa.CantidadExtraidaToneladas AS Cantidad,
            N'TONELADAS' AS Unidad,
            smp.NumeroSolicitud + N' / ' + ofab.NumeroOrdenFab AS DocumentoReferencia,
            sa.Estado
        FROM dbo.SalidaAbastecimiento sa
        INNER JOIN dbo.DetalleSalidaAbastecimiento dsa ON sa.IdSalida = dsa.IdSalida
        INNER JOIN dbo.LoteMateriaPrima lmp ON dsa.IdLoteMP = lmp.IdLoteMP
        INNER JOIN dbo.MateriaPrima mp ON dsa.IdMateriaPrima = mp.IdMateriaPrima
        INNER JOIN dbo.Silo s ON dsa.IdSilo = s.IdSilo
        INNER JOIN dbo.SolicitudMateriaPrima smp ON sa.IdSolicitudMP = smp.IdSolicitudMP
        INNER JOIN dbo.OrdenFabricacion ofab ON smp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
        WHERE sa.Estado = N'COMPLETADO'

        UNION ALL

        SELECT
            N'INTERNAMIENTO' AS TipoMovimiento,
            ci.NumeroConstancia AS NumeroDocumento,
            ci.FechaInternamiento AS FechaMovimiento,
            ISNULL((
                SELECT STRING_AGG(pb.Nombre + N' [' + lp.CodigoLote + N']', N', ')
                FROM dbo.DetalleNotaTransferencia dnt
                INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
                INNER JOIN dbo.ProductoBalanceado pb ON lp.IdProducto = pb.IdProducto
                WHERE dnt.IdNotaTransferencia = ci.IdNotaTransferencia
            ), N'Producto Terminado') AS DescripcionItem,
            ua.Codigo + N' (' + ua.Zona + N' - ' + ua.Pasillo + N')' AS UbicacionOrigenDestino,
            CAST(ci.CantidadSacos AS DECIMAL(12,2)) AS Cantidad,
            N'SACOS' AS Unidad,
            nt.NumeroNota AS DocumentoReferencia,
            ci.Estado
        FROM dbo.ConstanciaInternamiento ci
        INNER JOIN dbo.NotaTransferencia nt ON ci.IdNotaTransferencia = nt.IdNotaTransferencia
        INNER JOIN dbo.UbicacionAlmacen ua ON ci.IdUbicacion = ua.IdUbicacion
        WHERE ci.Estado <> N'ANULADO'

        UNION ALL

        SELECT
            N'DESPACHO' AS TipoMovimiento,
            gr.NumeroGuia AS NumeroDocumento,
            ISNULL(gr.FechaAutorizacionSalida, gr.FechaEmision) AS FechaMovimiento,
            c.RazonSocial AS DescripcionItem,
            gr.PuntoLlegada + N' (Placa ' + ISNULL(uv.Placa, N'-') + N')' AS UbicacionOrigenDestino,
            CAST(gr.CantidadFisicaValidada AS DECIMAL(12,2)) AS Cantidad,
            N'SACOS' AS Unidad,
            oe.NumeroOrdenEnvio + ISNULL(N' / Cargo ' + gr.CodigoCargoEntrega, N'') AS DocumentoReferencia,
            gr.Estado
        FROM dbo.GuiaRemision gr
        INNER JOIN dbo.OrdenEnvio oe ON gr.IdOrdenEnvio = oe.IdOrdenEnvio
        INNER JOIN dbo.PedidoVenta pv ON oe.IdPedidoVenta = pv.IdPedidoVenta
        INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
        LEFT JOIN dbo.UnidadVehicular uv ON oe.IdUnidadVehicular = uv.IdUnidadVehicular
        WHERE gr.SalidaAutorizada = 1
          AND gr.Estado <> N'ANULADO'
    )
    SELECT
        TipoMovimiento,
        NumeroDocumento,
        FechaMovimiento,
        DescripcionItem,
        UbicacionOrigenDestino,
        Cantidad,
        Unidad,
        DocumentoReferencia,
        Estado
    FROM MovimientosUnificados
    WHERE (@FechaInicio IS NULL OR FechaMovimiento >= CAST(@FechaInicio AS DATE))
      AND (@FechaFin IS NULL OR FechaMovimiento < DATEADD(DAY, 1, CAST(@FechaFin AS DATE)))
      AND (@TipoMovimiento IS NULL OR LTRIM(RTRIM(@TipoMovimiento)) = N'' OR TipoMovimiento = UPPER(LTRIM(RTRIM(@TipoMovimiento))))
    ORDER BY FechaMovimiento DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_PedidosVenta]
    @FechaInicio DATETIME     = NULL,
    @FechaFin    DATETIME     = NULL,
    @IdCliente   INT          = NULL,
    @Estado      NVARCHAR(30) = NULL
AS
BEGIN
    SELECT
        pv.IdPedidoVenta,
        pv.NumeroPedido,
        pv.FechaPedido,
        pv.FechaLimiteEntrega,
        pv.IdCliente,
        c.NumeroDocumento AS DocumentoCliente,
        c.RazonSocial AS RazonSocialCliente,
        (
            SELECT STRING_AGG(pb.Nombre + N' (' + CAST(dpv.CantidadSacos AS NVARCHAR(10)) + N' sacos)', N', ')
            FROM dbo.DetallePedidoVenta dpv
            INNER JOIN dbo.ProductoBalanceado pb ON dpv.IdProducto = pb.IdProducto
            WHERE dpv.IdPedidoVenta = pv.IdPedidoVenta
        ) AS DetalleProductos,
        pv.CantidadTotalSacos,
        pv.VolumenTotalToneladas,
        pv.ImporteTotal,
        pv.Estado,
        pv.MotivoRechazo,
        ofab.IdOrdenFabricacion,
        ofab.NumeroOrdenFab,
        ofab.Estado AS EstadoOrdenFabricacion
    FROM dbo.PedidoVenta pv
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    LEFT JOIN dbo.OrdenFabricacion ofab
        ON pv.IdPedidoVenta = ofab.IdPedidoVenta
       AND ofab.Estado <> N'ANULADO'
    WHERE (@FechaInicio IS NULL OR pv.FechaPedido >= CAST(@FechaInicio AS DATE))
      AND (@FechaFin IS NULL OR pv.FechaPedido < DATEADD(DAY, 1, CAST(@FechaFin AS DATE)))
      AND (@IdCliente IS NULL OR @IdCliente = 0 OR pv.IdCliente = @IdCliente)
      AND (@Estado IS NULL OR LTRIM(RTRIM(@Estado)) = N'' OR pv.Estado = @Estado)
    ORDER BY pv.FechaPedido DESC, pv.IdPedidoVenta DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_ConstanciasDisponibles]
    @IdCliente INT = NULL
AS
BEGIN
    ;WITH VinculoConstanciaPedido AS (
        SELECT DISTINCT
            dnt.IdNotaTransferencia,
            ofab.IdPedidoVenta
        FROM dbo.DetalleNotaTransferencia dnt
        INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
        INNER JOIN dbo.OrdenFabricacion ofab ON lp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
    )
    SELECT
        ci.IdConstancia,
        ci.NumeroConstancia,
        ci.FechaInternamiento,
        pv.IdPedidoVenta,
        pv.NumeroPedido,
        pv.FechaLimiteEntrega,
        c.IdCliente,
        c.RazonSocial AS RazonSocialCliente,
        c.DireccionEntrega,
        (
            SELECT STRING_AGG(pb.Nombre + N' [' + lp.CodigoLote + N']', N', ')
            FROM dbo.DetalleNotaTransferencia dnt
            INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
            INNER JOIN dbo.ProductoBalanceado pb ON lp.IdProducto = pb.IdProducto
            WHERE dnt.IdNotaTransferencia = ci.IdNotaTransferencia
        ) AS ProductosInternados,
        ci.CantidadSacos,
        pv.CantidadTotalSacos AS SacosRequeridosPedido,
        pv.VolumenTotalToneladas,
        CAST(CASE WHEN ci.CantidadSacos >= pv.CantidadTotalSacos THEN 1 ELSE 0 END AS BIT) AS LoteCompletoParaEnvio,
        ua.Codigo AS CodigoUbicacion,
        ua.Zona,
        ua.Pasillo,
        nt.NumeroNota AS NumeroNotaTransferencia
    FROM dbo.ConstanciaInternamiento ci
    INNER JOIN dbo.NotaTransferencia nt ON ci.IdNotaTransferencia = nt.IdNotaTransferencia
    INNER JOIN dbo.UbicacionAlmacen ua ON ci.IdUbicacion = ua.IdUbicacion
    INNER JOIN VinculoConstanciaPedido vcp ON ci.IdNotaTransferencia = vcp.IdNotaTransferencia
    INNER JOIN dbo.PedidoVenta pv ON vcp.IdPedidoVenta = pv.IdPedidoVenta
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    WHERE ci.Estado = N'CONFIRMADO'
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.OrdenEnvio oe
          WHERE oe.IdConstancia = ci.IdConstancia
            AND oe.Estado NOT IN (N'ANULADO', N'POSTERGADO')
      )
      AND (@IdCliente IS NULL OR @IdCliente = 0 OR c.IdCliente = @IdCliente)
    ORDER BY pv.FechaLimiteEntrega ASC, ci.IdConstancia ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_OrdenesEnvio]
    @FechaInicio     DATETIME = NULL,
    @FechaFin        DATETIME = NULL,
    @IdCliente       INT      = NULL,
    @IdTransportista INT      = NULL
AS
BEGIN
    SELECT
        oe.IdOrdenEnvio,
        oe.NumeroOrdenEnvio,
        oe.FechaProgramacion,
        oe.IdPedidoVenta,
        pv.NumeroPedido,
        c.IdCliente,
        c.RazonSocial AS RazonSocialCliente,
        oe.IdConstancia,
        ci.NumeroConstancia,
        ci.CantidadSacos,
        oe.IdTransportista,
        t.RazonSocial AS RazonSocialTransportista,
        uv.Placa AS PlacaVehiculo,
        oe.TarifaFlete,
        oe.Estado AS EstadoOrdenEnvio,
        oe.MotivoPostergacion,
        gr.NumeroGuia AS NumeroGuiaRemision,
        ISNULL(gr.Estado, N'SIN GUÍA') AS EstadoDespacho,
        gr.SalidaAutorizada,
        gr.CodigoCargoEntrega
    FROM dbo.OrdenEnvio oe
    INNER JOIN dbo.PedidoVenta pv ON oe.IdPedidoVenta = pv.IdPedidoVenta
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    LEFT JOIN dbo.ConstanciaInternamiento ci ON oe.IdConstancia = ci.IdConstancia
    LEFT JOIN dbo.Transportista t ON oe.IdTransportista = t.IdTransportista
    LEFT JOIN dbo.UnidadVehicular uv ON oe.IdUnidadVehicular = uv.IdUnidadVehicular
    LEFT JOIN dbo.GuiaRemision gr
        ON oe.IdOrdenEnvio = gr.IdOrdenEnvio
       AND gr.Estado <> N'ANULADO'
    WHERE (@FechaInicio IS NULL OR oe.FechaProgramacion >= CAST(@FechaInicio AS DATE))
      AND (@FechaFin IS NULL OR oe.FechaProgramacion < DATEADD(DAY, 1, CAST(@FechaFin AS DATE)))
      AND (@IdCliente IS NULL OR @IdCliente = 0 OR c.IdCliente = @IdCliente)
      AND (@IdTransportista IS NULL OR @IdTransportista = 0 OR oe.IdTransportista = @IdTransportista)
    ORDER BY oe.FechaProgramacion DESC, oe.IdOrdenEnvio DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_OrdenesFabricacion]
    @FechaLimiteHasta DATETIME     = NULL,
    @Estado           NVARCHAR(30) = NULL
AS
BEGIN
    SELECT
        ofab.IdOrdenFabricacion,
        ofab.NumeroOrdenFab,
        ofab.FechaEmision,
        ofab.FechaConfirmacionProduccion,
        ofab.FechaLimiteEntrega,
        ofab.IdPedidoVenta,
        pv.NumeroPedido,
        c.RazonSocial AS RazonSocialCliente,
        (
            SELECT STRING_AGG(pb.Nombre + N' (' + CAST(dpv.CantidadToneladas AS NVARCHAR(20)) + N' t)', N', ')
            FROM dbo.DetallePedidoVenta dpv
            INNER JOIN dbo.ProductoBalanceado pb ON dpv.IdProducto = pb.IdProducto
            WHERE dpv.IdPedidoVenta = pv.IdPedidoVenta
        ) AS ProductosRequeridos,
        ofab.CantidadTotalSacos,
        ofab.VolumenRequeridoToneladas,
        ofab.Estado,
        ofab.Observacion
    FROM dbo.OrdenFabricacion ofab
    INNER JOIN dbo.PedidoVenta pv ON ofab.IdPedidoVenta = pv.IdPedidoVenta
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    WHERE (@FechaLimiteHasta IS NULL OR ofab.FechaLimiteEntrega < DATEADD(DAY, 1, CAST(@FechaLimiteHasta AS DATE)))
      AND (@Estado IS NULL OR LTRIM(RTRIM(@Estado)) = N'' OR ofab.Estado = @Estado)
    ORDER BY ofab.FechaLimiteEntrega ASC, ofab.IdOrdenFabricacion DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_LotesProducto]
    @FechaInicio DATETIME = NULL,
    @FechaFin    DATETIME = NULL,
    @IdProducto  INT      = NULL
AS
BEGIN
    SELECT
        lp.IdLoteProducto,
        lp.CodigoLote,
        lp.FechaElaboracion,
        lp.IdProducto,
        pb.Codigo AS CodigoProducto,
        pb.Nombre AS NombreProducto,
        pb.EtapaNutricional,
        ofab.NumeroOrdenFab,
        pv.NumeroPedido,
        (op.Nombres + N' ' + op.Apellidos) AS OperarioResponsable,
        lp.InsumosCompletos,
        lp.TemperaturaPeletizado,
        lp.CantidadSacos,
        lp.PesoTotalToneladas,
        (
            SELECT STRING_AGG(
                mp.Nombre + N' [Lote ' + lmp.CodigoLoteMP + N': ' + CAST(cil.CantidadConsumidaToneladas AS NVARCHAR(20)) + N' t]',
                N' | '
            )
            FROM dbo.ConsumoInsumoLote cil
            INNER JOIN dbo.LoteMateriaPrima lmp ON cil.IdLoteMP = lmp.IdLoteMP
            INNER JOIN dbo.MateriaPrima mp ON cil.IdMateriaPrima = mp.IdMateriaPrima
            WHERE cil.IdLoteProducto = lp.IdLoteProducto
        ) AS TrazabilidadLotesInsumos,
        lp.Estado
    FROM dbo.LoteProducto lp
    INNER JOIN dbo.ProductoBalanceado pb ON lp.IdProducto = pb.IdProducto
    INNER JOIN dbo.OrdenFabricacion ofab ON lp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
    INNER JOIN dbo.PedidoVenta pv ON ofab.IdPedidoVenta = pv.IdPedidoVenta
    INNER JOIN dbo.OperarioProduccion op ON lp.IdOperario = op.IdOperario
    WHERE (@FechaInicio IS NULL OR lp.FechaElaboracion >= CAST(@FechaInicio AS DATE))
      AND (@FechaFin IS NULL OR lp.FechaElaboracion < DATEADD(DAY, 1, CAST(@FechaFin AS DATE)))
      AND (@IdProducto IS NULL OR @IdProducto = 0 OR lp.IdProducto = @IdProducto)
    ORDER BY lp.FechaElaboracion DESC, lp.IdLoteProducto DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Consulta_NotasTransferencia]
    @FechaInicio     DATETIME     = NULL,
    @FechaFin        DATETIME     = NULL,
    @EstadoRecepcion NVARCHAR(30) = NULL
AS
BEGIN
    SELECT
        nt.IdNotaTransferencia,
        nt.NumeroNota,
        nt.FechaEmision,
        (
            SELECT STRING_AGG(lp.CodigoLote + N' (' + pb.Nombre + N': ' + CAST(dnt.CantidadSacos AS NVARCHAR(10)) + N' sacos)', N', ')
            FROM dbo.DetalleNotaTransferencia dnt
            INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
            INNER JOIN dbo.ProductoBalanceado pb ON lp.IdProducto = pb.IdProducto
            WHERE dnt.IdNotaTransferencia = nt.IdNotaTransferencia
        ) AS LotesIncluidos,
        nt.CantidadTotalSacos,
        nt.EstadoRecepcionAlmacen,
        nt.ObservacionAlmacen,
        nt.FechaRecepcionAlmacen,
        nt.Estado,
        ci.NumeroConstancia AS NumeroConstanciaInternamiento
    FROM dbo.NotaTransferencia nt
    LEFT JOIN dbo.ConstanciaInternamiento ci
        ON nt.IdNotaTransferencia = ci.IdNotaTransferencia
       AND ci.Estado <> N'ANULADO'
    WHERE (@FechaInicio IS NULL OR nt.FechaEmision >= CAST(@FechaInicio AS DATE))
      AND (@FechaFin IS NULL OR nt.FechaEmision < DATEADD(DAY, 1, CAST(@FechaFin AS DATE)))
      AND (@EstadoRecepcion IS NULL OR LTRIM(RTRIM(@EstadoRecepcion)) = N'' OR nt.EstadoRecepcionAlmacen = @EstadoRecepcion)
    ORDER BY nt.FechaEmision DESC, nt.IdNotaTransferencia DESC;
END
GO
