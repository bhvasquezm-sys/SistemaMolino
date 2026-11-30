USE [BD_MolinoBalanceados]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenCompra_ListarStockBajo]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenCompra_ListarStockBajo]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenCompra_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenCompra_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenCompra_ListarDetalle]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenCompra_ListarDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenCompra_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenCompra_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenCompra_EnviarProveedor]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenCompra_EnviarProveedor]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenCompra_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenCompra_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaIngreso_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaIngreso_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaIngreso_ListarDetalle]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaIngreso_ListarDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaIngreso_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaIngreso_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaIngreso_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaIngreso_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SalidaAbastecimiento_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SalidaAbastecimiento_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SalidaAbastecimiento_ListarDetalle]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SalidaAbastecimiento_ListarDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SalidaAbastecimiento_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SalidaAbastecimiento_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SalidaAbastecimiento_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SalidaAbastecimiento_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ConstanciaInternamiento_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ConstanciaInternamiento_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ConstanciaInternamiento_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ConstanciaInternamiento_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ConstanciaInternamiento_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ConstanciaInternamiento_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_GuiaRemision_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_GuiaRemision_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_GuiaRemision_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_GuiaRemision_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_GuiaRemision_AutorizarSalida]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_GuiaRemision_AutorizarSalida]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_GuiaRemision_RegistrarCargoEntrega]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_GuiaRemision_RegistrarCargoEntrega]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_GuiaRemision_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_GuiaRemision_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_PedidoVenta_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_PedidoVenta_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_PedidoVenta_ListarDetalle]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_PedidoVenta_ListarDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_PedidoVenta_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_PedidoVenta_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_PedidoVenta_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_PedidoVenta_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenFabricacion_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenFabricacion_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenFabricacion_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenFabricacion_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenFabricacion_ConfirmarRecepcion]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenFabricacion_ConfirmarRecepcion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenFabricacion_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenFabricacion_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenEnvio_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenEnvio_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenEnvio_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenEnvio_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OrdenEnvio_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OrdenEnvio_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SolicitudMateriaPrima_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SolicitudMateriaPrima_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SolicitudMateriaPrima_ListarDetalle]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SolicitudMateriaPrima_ListarDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SolicitudMateriaPrima_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SolicitudMateriaPrima_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_SolicitudMateriaPrima_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_SolicitudMateriaPrima_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_LoteProducto_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_LoteProducto_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_LoteProducto_ListarConsumo]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_LoteProducto_ListarConsumo]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_LoteProducto_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_LoteProducto_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_LoteProducto_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_LoteProducto_Anular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaTransferencia_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaTransferencia_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaTransferencia_ListarDetalle]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaTransferencia_ListarDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaTransferencia_Registrar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaTransferencia_Registrar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaTransferencia_ValidarRecepcion]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaTransferencia_ValidarRecepcion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_NotaTransferencia_Anular]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_NotaTransferencia_Anular]
GO

CREATE PROCEDURE [dbo].[sp_OrdenCompra_ListarStockBajo]
AS
BEGIN
    SELECT
        IdMateriaPrima,
        Codigo,
        Nombre,
        UnidadMedida,
        StockMinimo,
        StockActual,
        (StockMinimo - StockActual) AS DeficitToneladas
    FROM dbo.MateriaPrima
    WHERE Estado = 1
      AND StockActual < StockMinimo
    ORDER BY (StockMinimo - StockActual) DESC, Nombre ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenCompra_Listar]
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
        oc.IdFormaPago,
        fp.Descripcion AS FormaPago,
        oc.ImporteTotal,
        oc.Observacion,
        oc.Estado
    FROM dbo.OrdenCompra oc
    INNER JOIN dbo.Proveedor p ON oc.IdProveedor = p.IdProveedor
    INNER JOIN dbo.FormaPago fp ON oc.IdFormaPago = fp.IdFormaPago
    ORDER BY oc.IdOrdenCompra DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenCompra_ListarDetalle]
    @IdOrdenCompra INT
AS
BEGIN
    SELECT
        d.IdDetalleOC,
        d.IdOrdenCompra,
        d.IdMateriaPrima,
        mp.Codigo AS CodigoMateriaPrima,
        mp.Nombre AS NombreMateriaPrima,
        mp.UnidadMedida,
        d.CantidadToneladas,
        d.CantidadRecibidaToneladas,
        (d.CantidadToneladas - d.CantidadRecibidaToneladas) AS SaldoPendienteToneladas,
        d.PrecioUnitario,
        d.Subtotal
    FROM dbo.DetalleOrdenCompra d
    INNER JOIN dbo.MateriaPrima mp ON d.IdMateriaPrima = mp.IdMateriaPrima
    WHERE d.IdOrdenCompra = @IdOrdenCompra
    ORDER BY d.IdDetalleOC ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenCompra_Registrar]
    @IdProveedor   INT,
    @IdFormaPago   INT,
    @Observacion   NVARCHAR(250) = NULL,
    @NumeroOrden   NVARCHAR(25)  = NULL,
    @Detalles      dbo.TipoDetalleOrdenCompra READONLY,
    @IdOrdenCompra INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.Proveedor WHERE IdProveedor = @IdProveedor AND Estado = 1)
            THROW 50101, N'El proveedor seleccionado no existe o se encuentra inhabilitado.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.FormaPago WHERE IdFormaPago = @IdFormaPago AND Estado = 1)
            THROW 50102, N'La forma de pago seleccionada no existe o se encuentra inhabilitada.', 1;

        IF NOT EXISTS (SELECT 1 FROM @Detalles)
            THROW 50103, N'La orden de compra debe contener al menos una materia prima en el detalle.', 1;

        IF EXISTS (SELECT IdMateriaPrima FROM @Detalles GROUP BY IdMateriaPrima HAVING COUNT(1) > 1)
            THROW 50104, N'No se permiten materias primas duplicadas en la misma orden de compra.', 1;

        IF EXISTS (SELECT 1 FROM @Detalles WHERE CantidadToneladas <= 0.00 OR PrecioUnitario <= 0.00)
            THROW 50105, N'Las cantidades en toneladas y precios unitarios deben ser mayores a cero.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN dbo.MateriaPrima mp ON d.IdMateriaPrima = mp.IdMateriaPrima AND mp.Estado = 1
            WHERE mp.IdMateriaPrima IS NULL
        )
            THROW 50106, N'Una o más materias primas del detalle no existen o están inhabilitadas.', 1;

        IF @NumeroOrden IS NULL OR LTRIM(RTRIM(@NumeroOrden)) = N''
            SET @NumeroOrden = N'OC-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_OrdenCompra AS NVARCHAR(20)), 6);

        DECLARE @ImporteTotal DECIMAL(12,2);
        SELECT @ImporteTotal = SUM(CAST(ROUND(CantidadToneladas * PrecioUnitario, 2) AS DECIMAL(12,2)))
        FROM @Detalles;

        INSERT INTO dbo.OrdenCompra (NumeroOrden, IdProveedor, IdFormaPago, FechaEmision, ImporteTotal, Observacion, Estado)
        VALUES (@NumeroOrden, @IdProveedor, @IdFormaPago, GETDATE(), @ImporteTotal, @Observacion, N'PENDIENTE');

        SET @IdOrdenCompra = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.DetalleOrdenCompra (IdOrdenCompra, IdMateriaPrima, CantidadToneladas, CantidadRecibidaToneladas, PrecioUnitario, Subtotal)
        SELECT
            @IdOrdenCompra,
            IdMateriaPrima,
            CantidadToneladas,
            0.00,
            PrecioUnitario,
            CAST(ROUND(CantidadToneladas * PrecioUnitario, 2) AS DECIMAL(12,2))
        FROM @Detalles;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenCompra_EnviarProveedor]
    @IdOrdenCompra INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.OrdenCompra WHERE IdOrdenCompra = @IdOrdenCompra)
            THROW 50107, N'La orden de compra especificada no existe.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.OrdenCompra WHERE IdOrdenCompra = @IdOrdenCompra AND Estado = N'PENDIENTE')
            THROW 50108, N'Solo se pueden marcar como ENVIADA las órdenes de compra en estado PENDIENTE.', 1;

        UPDATE dbo.OrdenCompra
        SET Estado     = N'ENVIADA',
            FechaEnvio = GETDATE()
        WHERE IdOrdenCompra = @IdOrdenCompra;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenCompra_Anular]
    @IdOrdenCompra INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.OrdenCompra WHERE IdOrdenCompra = @IdOrdenCompra)
            THROW 50109, N'La orden de compra especificada no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.OrdenCompra WHERE IdOrdenCompra = @IdOrdenCompra AND Estado = N'ANULADO')
            THROW 50110, N'La orden de compra ya se encuentra anulada.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.NotaIngreso
            WHERE IdOrdenCompra = @IdOrdenCompra
              AND Estado = N'CONFIRMADO'
        )
            THROW 50111, N'No se puede anular la orden de compra porque ya cuenta con notas de ingreso activas asociadas.', 1;

        UPDATE dbo.OrdenCompra
        SET Estado = N'ANULADO'
        WHERE IdOrdenCompra = @IdOrdenCompra;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_NotaIngreso_Listar]
AS
BEGIN
    SELECT
        ni.IdNotaIngreso,
        ni.NumeroNotaIngreso,
        ni.IdOrdenCompra,
        oc.NumeroOrden,
        p.RazonSocial AS RazonSocialProveedor,
        ni.GuiaProveedor,
        ni.PorcentajeHumedad,
        ni.FechaIngreso,
        ni.ObservacionRechazo,
        ni.Estado
    FROM dbo.NotaIngreso ni
    INNER JOIN dbo.OrdenCompra oc ON ni.IdOrdenCompra = oc.IdOrdenCompra
    INNER JOIN dbo.Proveedor p ON oc.IdProveedor = p.IdProveedor
    ORDER BY ni.IdNotaIngreso DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_NotaIngreso_ListarDetalle]
    @IdNotaIngreso INT
AS
BEGIN
    SELECT
        l.IdLoteMP,
        l.CodigoLoteMP,
        l.IdNotaIngreso,
        l.IdMateriaPrima,
        mp.Codigo AS CodigoMateriaPrima,
        mp.Nombre AS NombreMateriaPrima,
        l.IdSilo,
        s.Codigo AS CodigoSilo,
        s.Nombre AS NombreSilo,
        l.GuiaProveedor,
        l.PorcentajeHumedad,
        l.CantidadToneladas,
        l.SaldoDisponibleToneladas,
        l.FechaIngreso,
        l.Estado
    FROM dbo.LoteMateriaPrima l
    INNER JOIN dbo.MateriaPrima mp ON l.IdMateriaPrima = mp.IdMateriaPrima
    INNER JOIN dbo.Silo s ON l.IdSilo = s.IdSilo
    WHERE l.IdNotaIngreso = @IdNotaIngreso
    ORDER BY l.IdLoteMP ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_NotaIngreso_Registrar]
    @IdOrdenCompra      INT,
    @GuiaProveedor      NVARCHAR(40),
    @FechaIngreso       DATETIME      = NULL,
    @DiscrepanciaGuia   BIT           = 0,
    @ObservacionRechazo NVARCHAR(300) = NULL,
    @NumeroNotaIngreso  NVARCHAR(25)  = NULL,
    @Detalles           dbo.TipoDetalleNotaIngreso READONLY,
    @IdNotaIngreso      INT           = NULL OUTPUT,
    @EstadoRegistrado   NVARCHAR(30)  = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoOC NVARCHAR(30);
        SELECT @EstadoOC = Estado
        FROM dbo.OrdenCompra WITH (UPDLOCK, HOLDLOCK)
        WHERE IdOrdenCompra = @IdOrdenCompra;

        IF @EstadoOC IS NULL
            THROW 50112, N'La orden de compra indicada no existe.', 1;

        IF @EstadoOC IN (N'ANULADO', N'COMPLETADO')
            THROW 50113, N'La orden de compra no admite nuevos ingresos (se encuentra ANULADA o COMPLETADA).', 1;

        IF @GuiaProveedor IS NULL OR LTRIM(RTRIM(@GuiaProveedor)) = N''
            THROW 50114, N'Debe ingresar el número de guía de remisión del proveedor.', 1;

        IF NOT EXISTS (SELECT 1 FROM @Detalles)
            THROW 50115, N'Debe detallar al menos un cargamento de materia prima a inspeccionar.', 1;

        IF EXISTS (SELECT 1 FROM @Detalles WHERE CantidadToneladas <= 0.00 OR PorcentajeHumedad < 0.00 OR PorcentajeHumedad > 100.00)
            THROW 50116, N'Las toneladas deben ser mayores a cero y el porcentaje de humedad debe estar entre 0 % y 100 %.', 1;

        SET @FechaIngreso = ISNULL(@FechaIngreso, GETDATE());

        IF @NumeroNotaIngreso IS NULL OR LTRIM(RTRIM(@NumeroNotaIngreso)) = N''
            SET @NumeroNotaIngreso = N'NI-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_NotaIngreso AS NVARCHAR(20)), 6);

        DECLARE @MaxHumedad DECIMAL(5,2);
        SELECT @MaxHumedad = MAX(PorcentajeHumedad) FROM @Detalles;

        DECLARE @MotivoAuto NVARCHAR(300) = N'';

        IF @DiscrepanciaGuia = 1
            SET @MotivoAuto = N'Discrepancia física detectada entre la guía del proveedor y la orden de compra. ';

        IF EXISTS (
            SELECT 1
            FROM (
                SELECT IdMateriaPrima, SUM(CantidadToneladas) AS TotalGuia
                FROM @Detalles
                GROUP BY IdMateriaPrima
            ) g
            LEFT JOIN dbo.DetalleOrdenCompra doc
                ON doc.IdOrdenCompra = @IdOrdenCompra
               AND doc.IdMateriaPrima = g.IdMateriaPrima
            WHERE doc.IdDetalleOC IS NULL
               OR g.TotalGuia > (doc.CantidadToneladas - doc.CantidadRecibidaToneladas)
        )
            SET @MotivoAuto = @MotivoAuto + N'Los granos o volúmenes de la guía exceden o no coinciden con el saldo pendiente de la Orden de Compra. ';

        IF @MaxHumedad > 14.00
            SET @MotivoAuto = @MotivoAuto + N'Cargamento rechazado por exceso de humedad (' + CAST(@MaxHumedad AS NVARCHAR(10)) + N' % > 14.00 % máximo permitido). ';

        IF LEN(@MotivoAuto) > 0
        BEGIN
            DECLARE @ObservacionFinal NVARCHAR(300);
            SET @ObservacionFinal = LEFT(LTRIM(RTRIM(@MotivoAuto + ISNULL(@ObservacionRechazo, N''))), 300);

            INSERT INTO dbo.NotaIngreso (NumeroNotaIngreso, IdOrdenCompra, GuiaProveedor, PorcentajeHumedad, FechaIngreso, ObservacionRechazo, Estado)
            VALUES (@NumeroNotaIngreso, @IdOrdenCompra, LTRIM(RTRIM(@GuiaProveedor)), @MaxHumedad, @FechaIngreso, @ObservacionFinal, N'RECHAZADO');

            SET @IdNotaIngreso = CAST(SCOPE_IDENTITY() AS INT);
            SET @EstadoRegistrado = N'RECHAZADO';

            COMMIT TRAN;
            RETURN;
        END

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN dbo.Silo s WITH (UPDLOCK, HOLDLOCK)
                ON d.IdSilo = s.IdSilo AND s.Estado = 1 AND s.EstadoOperativo = N'OPERATIVO'
            WHERE s.IdSilo IS NULL
        )
            THROW 50117, N'Uno o más silos seleccionados no existen, están inhabilitados o no se encuentran en estado OPERATIVO.', 1;

        IF EXISTS (
            SELECT 1
            FROM (
                SELECT IdSilo, SUM(CantidadToneladas) AS ToneladasEntrantes
                FROM @Detalles
                GROUP BY IdSilo
            ) ing
            INNER JOIN dbo.Silo s ON ing.IdSilo = s.IdSilo
            WHERE (s.StockActualToneladas + ing.ToneladasEntrantes) > s.CapacidadToneladas
        )
            THROW 50118, N'El volumen a descargar supera la capacidad disponible del silo asignado.', 1;

        INSERT INTO dbo.NotaIngreso (NumeroNotaIngreso, IdOrdenCompra, GuiaProveedor, PorcentajeHumedad, FechaIngreso, ObservacionRechazo, Estado)
        VALUES (@NumeroNotaIngreso, @IdOrdenCompra, LTRIM(RTRIM(@GuiaProveedor)), @MaxHumedad, @FechaIngreso, NULL, N'CONFIRMADO');

        SET @IdNotaIngreso = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.LoteMateriaPrima (
            CodigoLoteMP,
            IdNotaIngreso,
            IdMateriaPrima,
            IdSilo,
            GuiaProveedor,
            PorcentajeHumedad,
            CantidadToneladas,
            SaldoDisponibleToneladas,
            FechaIngreso,
            Estado
        )
        SELECT
            N'LMP-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_LoteMateriaPrima AS NVARCHAR(20)), 6),
            @IdNotaIngreso,
            d.IdMateriaPrima,
            d.IdSilo,
            LTRIM(RTRIM(@GuiaProveedor)),
            d.PorcentajeHumedad,
            d.CantidadToneladas,
            d.CantidadToneladas,
            @FechaIngreso,
            N'ACTIVO'
        FROM @Detalles d;

        UPDATE mp
        SET mp.StockActual = mp.StockActual + ing.TotalToneladas
        FROM dbo.MateriaPrima mp
        INNER JOIN (
            SELECT IdMateriaPrima, SUM(CantidadToneladas) AS TotalToneladas
            FROM @Detalles
            GROUP BY IdMateriaPrima
        ) ing ON mp.IdMateriaPrima = ing.IdMateriaPrima;

        UPDATE s
        SET s.StockActualToneladas = s.StockActualToneladas + ing.TotalSilo
        FROM dbo.Silo s
        INNER JOIN (
            SELECT IdSilo, SUM(CantidadToneladas) AS TotalSilo
            FROM @Detalles
            GROUP BY IdSilo
        ) ing ON s.IdSilo = ing.IdSilo;

        UPDATE doc
        SET doc.CantidadRecibidaToneladas = doc.CantidadRecibidaToneladas + ing.TotalToneladas
        FROM dbo.DetalleOrdenCompra doc
        INNER JOIN (
            SELECT IdMateriaPrima, SUM(CantidadToneladas) AS TotalToneladas
            FROM @Detalles
            GROUP BY IdMateriaPrima
        ) ing ON doc.IdMateriaPrima = ing.IdMateriaPrima
        WHERE doc.IdOrdenCompra = @IdOrdenCompra;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.DetalleOrdenCompra
            WHERE IdOrdenCompra = @IdOrdenCompra
              AND CantidadRecibidaToneladas < CantidadToneladas
        )
            UPDATE dbo.OrdenCompra SET Estado = N'COMPLETADO' WHERE IdOrdenCompra = @IdOrdenCompra;
        ELSE
            UPDATE dbo.OrdenCompra SET Estado = N'ATENDIDA_PARCIAL' WHERE IdOrdenCompra = @IdOrdenCompra;

        SET @EstadoRegistrado = N'CONFIRMADO';

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_NotaIngreso_Anular]
    @IdNotaIngreso INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoActual  NVARCHAR(30);
        DECLARE @IdOrdenCompra INT;

        SELECT @EstadoActual = Estado, @IdOrdenCompra = IdOrdenCompra
        FROM dbo.NotaIngreso WITH (UPDLOCK, HOLDLOCK)
        WHERE IdNotaIngreso = @IdNotaIngreso;

        IF @EstadoActual IS NULL
            THROW 50119, N'La nota de ingreso especificada no existe.', 1;

        IF @EstadoActual = N'ANULADO'
            THROW 50120, N'La nota de ingreso ya se encuentra anulada.', 1;

        IF @EstadoActual = N'CONFIRMADO'
        BEGIN

            IF EXISTS (
                SELECT 1
                FROM dbo.LoteMateriaPrima
                WHERE IdNotaIngreso = @IdNotaIngreso
                  AND SaldoDisponibleToneladas < CantidadToneladas
            )
            OR EXISTS (
                SELECT 1
                FROM dbo.DetalleSalidaAbastecimiento dsa
                INNER JOIN dbo.LoteMateriaPrima lmp ON dsa.IdLoteMP = lmp.IdLoteMP
                INNER JOIN dbo.SalidaAbastecimiento sa ON dsa.IdSalida = sa.IdSalida
                WHERE lmp.IdNotaIngreso = @IdNotaIngreso
                  AND sa.Estado <> N'ANULADO'
            )
                THROW 50121, N'No se puede anular la nota de ingreso porque uno o más de sus lotes ya registran consumos en abastecimiento.', 1;

            UPDATE mp
            SET mp.StockActual = mp.StockActual - rev.TotalToneladas
            FROM dbo.MateriaPrima mp
            INNER JOIN (
                SELECT IdMateriaPrima, SUM(CantidadToneladas) AS TotalToneladas
                FROM dbo.LoteMateriaPrima
                WHERE IdNotaIngreso = @IdNotaIngreso AND Estado <> N'ANULADO'
                GROUP BY IdMateriaPrima
            ) rev ON mp.IdMateriaPrima = rev.IdMateriaPrima;

            UPDATE s
            SET s.StockActualToneladas = s.StockActualToneladas - rev.TotalSilo
            FROM dbo.Silo s
            INNER JOIN (
                SELECT IdSilo, SUM(CantidadToneladas) AS TotalSilo
                FROM dbo.LoteMateriaPrima
                WHERE IdNotaIngreso = @IdNotaIngreso AND Estado <> N'ANULADO'
                GROUP BY IdSilo
            ) rev ON s.IdSilo = rev.IdSilo;

            UPDATE doc
            SET doc.CantidadRecibidaToneladas = doc.CantidadRecibidaToneladas - rev.TotalToneladas
            FROM dbo.DetalleOrdenCompra doc
            INNER JOIN (
                SELECT IdMateriaPrima, SUM(CantidadToneladas) AS TotalToneladas
                FROM dbo.LoteMateriaPrima
                WHERE IdNotaIngreso = @IdNotaIngreso AND Estado <> N'ANULADO'
                GROUP BY IdMateriaPrima
            ) rev ON doc.IdMateriaPrima = rev.IdMateriaPrima
            WHERE doc.IdOrdenCompra = @IdOrdenCompra;

            UPDATE dbo.LoteMateriaPrima
            SET SaldoDisponibleToneladas = 0.00,
                Estado                   = N'ANULADO'
            WHERE IdNotaIngreso = @IdNotaIngreso;

            IF EXISTS (
                SELECT 1
                FROM dbo.DetalleOrdenCompra
                WHERE IdOrdenCompra = @IdOrdenCompra
                  AND CantidadRecibidaToneladas > 0.00
            )
                UPDATE dbo.OrdenCompra SET Estado = N'ATENDIDA_PARCIAL' WHERE IdOrdenCompra = @IdOrdenCompra;
            ELSE
                UPDATE dbo.OrdenCompra
                SET Estado = CASE WHEN FechaEnvio IS NOT NULL THEN N'ENVIADA' ELSE N'PENDIENTE' END
                WHERE IdOrdenCompra = @IdOrdenCompra AND Estado <> N'ANULADO';
        END

        UPDATE dbo.NotaIngreso
        SET Estado = N'ANULADO'
        WHERE IdNotaIngreso = @IdNotaIngreso;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_SalidaAbastecimiento_Listar]
AS
BEGIN
    SELECT
        sa.IdSalida,
        sa.NumeroSalida,
        sa.IdSolicitudMP,
        smp.NumeroSolicitud,
        ofab.NumeroOrdenFab,
        sa.FechaSalida,
        sa.TotalExtraidoToneladas,
        sa.ObservacionAlerta,
        sa.Estado
    FROM dbo.SalidaAbastecimiento sa
    INNER JOIN dbo.SolicitudMateriaPrima smp ON sa.IdSolicitudMP = smp.IdSolicitudMP
    INNER JOIN dbo.OrdenFabricacion ofab ON smp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
    ORDER BY sa.IdSalida DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_SalidaAbastecimiento_ListarDetalle]
    @IdSalida INT
AS
BEGIN
    SELECT
        dsa.IdDetalleSalida,
        dsa.IdSalida,
        dsa.IdLoteMP,
        lmp.CodigoLoteMP,
        lmp.FechaIngreso AS FechaIngresoLote,
        dsa.IdMateriaPrima,
        mp.Codigo AS CodigoMateriaPrima,
        mp.Nombre AS NombreMateriaPrima,
        dsa.IdSilo,
        s.Codigo AS CodigoSilo,
        s.Nombre AS NombreSilo,
        dsa.CantidadExtraidaToneladas
    FROM dbo.DetalleSalidaAbastecimiento dsa
    INNER JOIN dbo.LoteMateriaPrima lmp ON dsa.IdLoteMP = lmp.IdLoteMP
    INNER JOIN dbo.MateriaPrima mp ON dsa.IdMateriaPrima = mp.IdMateriaPrima
    INNER JOIN dbo.Silo s ON dsa.IdSilo = s.IdSilo
    WHERE dsa.IdSalida = @IdSalida
    ORDER BY lmp.FechaIngreso ASC, dsa.IdLoteMP ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_SalidaAbastecimiento_Registrar]
    @IdSolicitudMP    INT,
    @NumeroSalida     NVARCHAR(25) = NULL,
    @IdSalida         INT          = NULL OUTPUT,
    @EstadoRegistrado NVARCHAR(30) = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoSMP NVARCHAR(30);
        SELECT @EstadoSMP = Estado
        FROM dbo.SolicitudMateriaPrima WITH (UPDLOCK, HOLDLOCK)
        WHERE IdSolicitudMP = @IdSolicitudMP;

        IF @EstadoSMP IS NULL
            THROW 50122, N'La solicitud de materia prima indicada no existe.', 1;

        IF @EstadoSMP NOT IN (N'PENDIENTE', N'SIN_STOCK')
            THROW 50123, N'La solicitud de materia prima ya fue atendida o se encuentra anulada.', 1;

        IF @NumeroSalida IS NULL OR LTRIM(RTRIM(@NumeroSalida)) = N''
            SET @NumeroSalida = N'SA-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_SalidaAbastecimiento AS NVARCHAR(20)), 6);

        DECLARE @Faltantes NVARCHAR(500);

        SELECT @Faltantes = STRING_AGG(
            mp.Nombre + N' (Req: ' + CAST(req.CantidadRequeridaToneladas AS NVARCHAR(20))
            + N' t, Disp: ' + CAST(ISNULL(disp.TotalDisponible, 0.00) AS NVARCHAR(20)) + N' t)',
            N'; '
        )
        FROM dbo.DetalleSolicitudMateriaPrima req
        INNER JOIN dbo.MateriaPrima mp ON req.IdMateriaPrima = mp.IdMateriaPrima
        LEFT JOIN (
            SELECT l.IdMateriaPrima, SUM(l.SaldoDisponibleToneladas) AS TotalDisponible
            FROM dbo.LoteMateriaPrima l WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Silo s ON l.IdSilo = s.IdSilo
            WHERE l.Estado = N'ACTIVO'
              AND l.SaldoDisponibleToneladas > 0.00
              AND s.Estado = 1
              AND s.EstadoOperativo = N'OPERATIVO'
            GROUP BY l.IdMateriaPrima
        ) disp ON req.IdMateriaPrima = disp.IdMateriaPrima
        WHERE req.IdSolicitudMP = @IdSolicitudMP
          AND ISNULL(disp.TotalDisponible, 0.00) < req.CantidadRequeridaToneladas;

        IF @Faltantes IS NOT NULL
        BEGIN
            INSERT INTO dbo.SalidaAbastecimiento (NumeroSalida, IdSolicitudMP, FechaSalida, TotalExtraidoToneladas, ObservacionAlerta, Estado)
            VALUES (@NumeroSalida, @IdSolicitudMP, GETDATE(), 0.00, LEFT(N'Alerta de falta de stock: ' + @Faltantes, 500), N'ALERTA_FALTA_STOCK');

            SET @IdSalida = CAST(SCOPE_IDENTITY() AS INT);
            SET @EstadoRegistrado = N'ALERTA_FALTA_STOCK';

            UPDATE dbo.SolicitudMateriaPrima
            SET Estado = N'SIN_STOCK'
            WHERE IdSolicitudMP = @IdSolicitudMP;

            COMMIT TRAN;
            RETURN;
        END

        INSERT INTO dbo.SalidaAbastecimiento (NumeroSalida, IdSolicitudMP, FechaSalida, TotalExtraidoToneladas, ObservacionAlerta, Estado)
        VALUES (@NumeroSalida, @IdSolicitudMP, GETDATE(), 0.00, NULL, N'COMPLETADO');

        SET @IdSalida = CAST(SCOPE_IDENTITY() AS INT);

        ;WITH LotesOrdenadosFIFO AS (
            SELECT
                l.IdLoteMP,
                l.IdMateriaPrima,
                l.IdSilo,
                l.SaldoDisponibleToneladas,
                req.CantidadRequeridaToneladas,
                SUM(l.SaldoDisponibleToneladas) OVER (
                    PARTITION BY l.IdMateriaPrima
                    ORDER BY l.FechaIngreso ASC, l.IdLoteMP ASC
                    ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
                ) AS AcumuladoActual
            FROM dbo.LoteMateriaPrima l WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Silo s ON l.IdSilo = s.IdSilo
            INNER JOIN dbo.DetalleSolicitudMateriaPrima req
                ON l.IdMateriaPrima = req.IdMateriaPrima
               AND req.IdSolicitudMP = @IdSolicitudMP
            WHERE l.Estado = N'ACTIVO'
              AND l.SaldoDisponibleToneladas > 0.00
              AND s.Estado = 1
              AND s.EstadoOperativo = N'OPERATIVO'
        )
        INSERT INTO dbo.DetalleSalidaAbastecimiento (IdSalida, IdLoteMP, IdMateriaPrima, IdSilo, CantidadExtraidaToneladas)
        SELECT
            @IdSalida,
            IdLoteMP,
            IdMateriaPrima,
            IdSilo,
            CASE
                WHEN AcumuladoActual <= CantidadRequeridaToneladas
                    THEN SaldoDisponibleToneladas
                ELSE CantidadRequeridaToneladas - (AcumuladoActual - SaldoDisponibleToneladas)
            END AS CantidadExtraida
        FROM LotesOrdenadosFIFO
        WHERE (AcumuladoActual - SaldoDisponibleToneladas) < CantidadRequeridaToneladas;

        UPDATE sa
        SET sa.TotalExtraidoToneladas = (
            SELECT SUM(CantidadExtraidaToneladas)
            FROM dbo.DetalleSalidaAbastecimiento
            WHERE IdSalida = @IdSalida
        )
        FROM dbo.SalidaAbastecimiento sa
        WHERE sa.IdSalida = @IdSalida;

        UPDATE l
        SET l.SaldoDisponibleToneladas = l.SaldoDisponibleToneladas - dsa.CantidadExtraidaToneladas,
            l.Estado = CASE
                           WHEN (l.SaldoDisponibleToneladas - dsa.CantidadExtraidaToneladas) = 0.00 THEN N'AGOTADO'
                           ELSE N'ACTIVO'
                       END
        FROM dbo.LoteMateriaPrima l
        INNER JOIN dbo.DetalleSalidaAbastecimiento dsa ON l.IdLoteMP = dsa.IdLoteMP
        WHERE dsa.IdSalida = @IdSalida;

        UPDATE mp
        SET mp.StockActual = mp.StockActual - ext.TotalMP
        FROM dbo.MateriaPrima mp
        INNER JOIN (
            SELECT IdMateriaPrima, SUM(CantidadExtraidaToneladas) AS TotalMP
            FROM dbo.DetalleSalidaAbastecimiento
            WHERE IdSalida = @IdSalida
            GROUP BY IdMateriaPrima
        ) ext ON mp.IdMateriaPrima = ext.IdMateriaPrima;

        UPDATE s
        SET s.StockActualToneladas = s.StockActualToneladas - ext.TotalSilo
        FROM dbo.Silo s
        INNER JOIN (
            SELECT IdSilo, SUM(CantidadExtraidaToneladas) AS TotalSilo
            FROM dbo.DetalleSalidaAbastecimiento
            WHERE IdSalida = @IdSalida
            GROUP BY IdSilo
        ) ext ON s.IdSilo = ext.IdSilo;

        UPDATE dbo.SolicitudMateriaPrima
        SET Estado = N'ATENDIDA'
        WHERE IdSolicitudMP = @IdSolicitudMP;

        SET @EstadoRegistrado = N'COMPLETADO';

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_SalidaAbastecimiento_Anular]
    @IdSalida INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoSalida  NVARCHAR(30);
        DECLARE @IdSolicitudMP INT;

        SELECT @EstadoSalida = Estado, @IdSolicitudMP = IdSolicitudMP
        FROM dbo.SalidaAbastecimiento WITH (UPDLOCK, HOLDLOCK)
        WHERE IdSalida = @IdSalida;

        IF @EstadoSalida IS NULL
            THROW 50124, N'La salida de abastecimiento especificada no existe.', 1;

        IF @EstadoSalida = N'ANULADO'
            THROW 50125, N'La salida de abastecimiento ya se encuentra anulada.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.LoteProducto lp
            WHERE lp.IdSalida = @IdSalida
              AND lp.Estado <> N'ANULADO'
        )
        OR EXISTS (
            SELECT 1
            FROM dbo.ConsumoInsumoLote cil
            INNER JOIN dbo.DetalleSalidaAbastecimiento dsa ON cil.IdDetalleSalida = dsa.IdDetalleSalida
            INNER JOIN dbo.LoteProducto lp ON cil.IdLoteProducto = lp.IdLoteProducto
            WHERE dsa.IdSalida = @IdSalida
              AND lp.Estado <> N'ANULADO'
        )
            THROW 50126, N'No se puede anular la salida de abastecimiento porque ya se registró un Lote de Producto con dichos insumos.', 1;

        IF @EstadoSalida = N'COMPLETADO'
        BEGIN

            UPDATE l
            SET l.SaldoDisponibleToneladas = l.SaldoDisponibleToneladas + dsa.CantidadExtraidaToneladas,
                l.Estado                   = N'ACTIVO'
            FROM dbo.LoteMateriaPrima l
            INNER JOIN dbo.DetalleSalidaAbastecimiento dsa ON l.IdLoteMP = dsa.IdLoteMP
            WHERE dsa.IdSalida = @IdSalida;

            UPDATE mp
            SET mp.StockActual = mp.StockActual + dev.TotalMP
            FROM dbo.MateriaPrima mp
            INNER JOIN (
                SELECT IdMateriaPrima, SUM(CantidadExtraidaToneladas) AS TotalMP
                FROM dbo.DetalleSalidaAbastecimiento
                WHERE IdSalida = @IdSalida
                GROUP BY IdMateriaPrima
            ) dev ON mp.IdMateriaPrima = dev.IdMateriaPrima;

            UPDATE s
            SET s.StockActualToneladas = s.StockActualToneladas + dev.TotalSilo
            FROM dbo.Silo s
            INNER JOIN (
                SELECT IdSilo, SUM(CantidadExtraidaToneladas) AS TotalSilo
                FROM dbo.DetalleSalidaAbastecimiento
                WHERE IdSalida = @IdSalida
                GROUP BY IdSilo
            ) dev ON s.IdSilo = dev.IdSilo;
        END

        UPDATE dbo.SalidaAbastecimiento
        SET Estado = N'ANULADO'
        WHERE IdSalida = @IdSalida;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.SalidaAbastecimiento
            WHERE IdSolicitudMP = @IdSolicitudMP
              AND Estado IN (N'COMPLETADO', N'ALERTA_FALTA_STOCK')
        )
        BEGIN
            UPDATE dbo.SolicitudMateriaPrima
            SET Estado = N'PENDIENTE'
            WHERE IdSolicitudMP = @IdSolicitudMP
              AND Estado <> N'ANULADO';
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_ConstanciaInternamiento_Listar]
AS
BEGIN
    SELECT
        ci.IdConstancia,
        ci.NumeroConstancia,
        ci.IdNotaTransferencia,
        nt.NumeroNota,
        ci.IdUbicacion,
        ua.Codigo AS CodigoUbicacion,
        ua.Zona,
        ua.Pasillo,
        ci.CantidadSacos,
        ci.FechaInternamiento,
        ci.Observacion,
        ci.Estado
    FROM dbo.ConstanciaInternamiento ci
    INNER JOIN dbo.NotaTransferencia nt ON ci.IdNotaTransferencia = nt.IdNotaTransferencia
    INNER JOIN dbo.UbicacionAlmacen ua ON ci.IdUbicacion = ua.IdUbicacion
    ORDER BY ci.IdConstancia DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_ConstanciaInternamiento_Registrar]
    @IdNotaTransferencia INT,
    @IdUbicacion         INT,
    @CantidadSacos       INT,
    @Observacion         NVARCHAR(250) = NULL,
    @NumeroConstancia    NVARCHAR(25)  = NULL,
    @IdConstancia        INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoNT          NVARCHAR(30);
        DECLARE @EstadoRecepcionNT NVARCHAR(30);
        DECLARE @SacosNT           INT;

        SELECT
            @EstadoNT          = Estado,
            @EstadoRecepcionNT = EstadoRecepcionAlmacen,
            @SacosNT           = CantidadTotalSacos
        FROM dbo.NotaTransferencia WITH (UPDLOCK, HOLDLOCK)
        WHERE IdNotaTransferencia = @IdNotaTransferencia;

        IF @EstadoNT IS NULL
            THROW 50127, N'La nota de transferencia interna indicada no existe.', 1;

        IF @EstadoNT = N'ANULADO'
            THROW 50128, N'No se puede internar una nota de transferencia anulada.', 1;

        IF @EstadoRecepcionNT <> N'CONFORME' OR @EstadoNT <> N'CONFIRMADO'
            THROW 50129, N'La nota de transferencia debe contar previamente con conformidad de recepción de Almacén (CONFORME).', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.ConstanciaInternamiento
            WHERE IdNotaTransferencia = @IdNotaTransferencia
              AND Estado <> N'ANULADO'
        )
            THROW 50130, N'La nota de transferencia ya cuenta con una constancia de internamiento activa.', 1;

        IF @CantidadSacos <> @SacosNT
            THROW 50131, N'La cantidad de sacos a internar no coincide exactamente con la cantidad total de la nota de transferencia.', 1;

        DECLARE @CapacidadSacos INT;
        DECLARE @SacosOcupados  INT;
        DECLARE @UbicacionAct   BIT;

        SELECT
            @CapacidadSacos = CapacidadSacos,
            @SacosOcupados  = SacosOcupados,
            @UbicacionAct   = Estado
        FROM dbo.UbicacionAlmacen WITH (UPDLOCK, HOLDLOCK)
        WHERE IdUbicacion = @IdUbicacion;

        IF @UbicacionAct IS NULL OR @UbicacionAct = 0
            THROW 50132, N'La ubicación de almacén seleccionada no existe o se encuentra inhabilitada.', 1;

        IF (@SacosOcupados + @CantidadSacos) > @CapacidadSacos
            THROW 50133, N'La ubicación de almacén no tiene capacidad suficiente en sacos para alojar el lote.', 1;

        IF @NumeroConstancia IS NULL OR LTRIM(RTRIM(@NumeroConstancia)) = N''
            SET @NumeroConstancia = N'CI-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_ConstanciaInterna AS NVARCHAR(20)), 6);

        INSERT INTO dbo.ConstanciaInternamiento (NumeroConstancia, IdNotaTransferencia, IdUbicacion, CantidadSacos, FechaInternamiento, Observacion, Estado)
        VALUES (@NumeroConstancia, @IdNotaTransferencia, @IdUbicacion, @CantidadSacos, GETDATE(), @Observacion, N'CONFIRMADO');

        SET @IdConstancia = CAST(SCOPE_IDENTITY() AS INT);

        UPDATE dbo.UbicacionAlmacen
        SET SacosOcupados = SacosOcupados + @CantidadSacos
        WHERE IdUbicacion = @IdUbicacion;

        UPDATE pb
        SET pb.StockSacos = pb.StockSacos + ing.SacosPorProducto
        FROM dbo.ProductoBalanceado pb
        INNER JOIN (
            SELECT lp.IdProducto, SUM(dnt.CantidadSacos) AS SacosPorProducto
            FROM dbo.DetalleNotaTransferencia dnt
            INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
            WHERE dnt.IdNotaTransferencia = @IdNotaTransferencia
            GROUP BY lp.IdProducto
        ) ing ON pb.IdProducto = ing.IdProducto;

        UPDATE dbo.NotaTransferencia
        SET Estado = N'INTERNADO'
        WHERE IdNotaTransferencia = @IdNotaTransferencia;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_ConstanciaInternamiento_Anular]
    @IdConstancia INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoCI            NVARCHAR(30);
        DECLARE @IdNotaTransferencia INT;
        DECLARE @IdUbicacion         INT;
        DECLARE @CantidadSacos       INT;

        SELECT
            @EstadoCI            = Estado,
            @IdNotaTransferencia = IdNotaTransferencia,
            @IdUbicacion         = IdUbicacion,
            @CantidadSacos       = CantidadSacos
        FROM dbo.ConstanciaInternamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE IdConstancia = @IdConstancia;

        IF @EstadoCI IS NULL
            THROW 50134, N'La constancia de internamiento especificada no existe.', 1;

        IF @EstadoCI = N'ANULADO'
            THROW 50135, N'La constancia de internamiento ya se encuentra anulada.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.OrdenEnvio
            WHERE IdConstancia = @IdConstancia
              AND Estado NOT IN (N'ANULADO', N'POSTERGADO')
        )
        OR @EstadoCI IN (N'COMPROMETIDO', N'COMPLETADO')
            THROW 50136, N'No se puede anular la constancia de internamiento porque ya está comprometida en una Orden de Envío activa.', 1;

        UPDATE dbo.UbicacionAlmacen
        SET SacosOcupados = SacosOcupados - @CantidadSacos
        WHERE IdUbicacion = @IdUbicacion;

        UPDATE pb
        SET pb.StockSacos = pb.StockSacos - rev.SacosPorProducto
        FROM dbo.ProductoBalanceado pb
        INNER JOIN (
            SELECT lp.IdProducto, SUM(dnt.CantidadSacos) AS SacosPorProducto
            FROM dbo.DetalleNotaTransferencia dnt
            INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
            WHERE dnt.IdNotaTransferencia = @IdNotaTransferencia
            GROUP BY lp.IdProducto
        ) rev ON pb.IdProducto = rev.IdProducto;

        UPDATE dbo.NotaTransferencia
        SET Estado = N'CONFIRMADO'
        WHERE IdNotaTransferencia = @IdNotaTransferencia;

        UPDATE dbo.ConstanciaInternamiento
        SET Estado = N'ANULADO'
        WHERE IdConstancia = @IdConstancia;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_GuiaRemision_Listar]
AS
BEGIN
    SELECT
        gr.IdGuiaRemision,
        gr.NumeroGuia,
        gr.IdOrdenEnvio,
        oe.NumeroOrdenEnvio,
        pv.NumeroPedido,
        c.RazonSocial AS RazonSocialCliente,
        t.RazonSocial AS RazonSocialTransportista,
        uv.Placa,
        gr.PuntoPartida,
        gr.PuntoLlegada,
        gr.CantidadSacosGuia,
        gr.CantidadFisicaValidada,
        gr.SalidaAutorizada,
        gr.FechaEmision,
        gr.FechaAutorizacionSalida,
        gr.CodigoCargoEntrega,
        gr.FechaCierreDespacho,
        gr.Estado
    FROM dbo.GuiaRemision gr
    INNER JOIN dbo.OrdenEnvio oe ON gr.IdOrdenEnvio = oe.IdOrdenEnvio
    INNER JOIN dbo.PedidoVenta pv ON oe.IdPedidoVenta = pv.IdPedidoVenta
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    LEFT JOIN dbo.Transportista t ON oe.IdTransportista = t.IdTransportista
    LEFT JOIN dbo.UnidadVehicular uv ON oe.IdUnidadVehicular = uv.IdUnidadVehicular
    ORDER BY gr.IdGuiaRemision DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_GuiaRemision_Registrar]
    @IdOrdenEnvio   INT,
    @PuntoPartida   NVARCHAR(200) = NULL,
    @PuntoLlegada   NVARCHAR(200) = NULL,
    @NumeroGuia     NVARCHAR(25)  = NULL,
    @IdGuiaRemision INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoOE      NVARCHAR(30);
        DECLARE @IdConstancia  INT;
        DECLARE @IdPedidoVenta INT;

        SELECT
            @EstadoOE      = Estado,
            @IdConstancia  = IdConstancia,
            @IdPedidoVenta = IdPedidoVenta
        FROM dbo.OrdenEnvio WITH (UPDLOCK, HOLDLOCK)
        WHERE IdOrdenEnvio = @IdOrdenEnvio;

        IF @EstadoOE IS NULL
            THROW 50137, N'La orden de envío indicada no existe.', 1;

        IF @EstadoOE <> N'CONFIRMADO'
            THROW 50138, N'Solo se puede emitir Guía de Remisión a partir de una Orden de Envío autorizada en estado CONFIRMADO.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.GuiaRemision
            WHERE IdOrdenEnvio = @IdOrdenEnvio
              AND Estado <> N'ANULADO'
        )
            THROW 50139, N'La orden de envío ya cuenta con una Guía de Remisión activa.', 1;

        DECLARE @SacosGuia INT;
        SELECT @SacosGuia = CantidadSacos
        FROM dbo.ConstanciaInternamiento
        WHERE IdConstancia = @IdConstancia;

        IF @PuntoLlegada IS NULL OR LTRIM(RTRIM(@PuntoLlegada)) = N''
        BEGIN
            SELECT @PuntoLlegada = c.DireccionEntrega
            FROM dbo.PedidoVenta pv
            INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
            WHERE pv.IdPedidoVenta = @IdPedidoVenta;
        END

        IF @PuntoPartida IS NULL OR LTRIM(RTRIM(@PuntoPartida)) = N''
            SET @PuntoPartida = N'Planta Industrial Molino Balanceados - Zona Industrial Norte';

        IF @NumeroGuia IS NULL OR LTRIM(RTRIM(@NumeroGuia)) = N''
            SET @NumeroGuia = N'GR-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_GuiaRemision AS NVARCHAR(20)), 6);

        INSERT INTO dbo.GuiaRemision (
            NumeroGuia,
            IdOrdenEnvio,
            PuntoPartida,
            PuntoLlegada,
            CantidadSacosGuia,
            CantidadFisicaValidada,
            SalidaAutorizada,
            FechaEmision,
            Estado
        )
        VALUES (
            @NumeroGuia,
            @IdOrdenEnvio,
            LTRIM(RTRIM(@PuntoPartida)),
            LTRIM(RTRIM(@PuntoLlegada)),
            @SacosGuia,
            0,
            0,
            GETDATE(),
            N'PENDIENTE'
        );

        SET @IdGuiaRemision = CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_GuiaRemision_AutorizarSalida]
    @IdGuiaRemision         INT,
    @CantidadFisicaValidada INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoGR          NVARCHAR(30);
        DECLARE @SalidaAutorizada  BIT;
        DECLARE @CantidadSacosGuia INT;
        DECLARE @IdOrdenEnvio      INT;

        SELECT
            @EstadoGR          = Estado,
            @SalidaAutorizada  = SalidaAutorizada,
            @CantidadSacosGuia = CantidadSacosGuia,
            @IdOrdenEnvio      = IdOrdenEnvio
        FROM dbo.GuiaRemision WITH (UPDLOCK, HOLDLOCK)
        WHERE IdGuiaRemision = @IdGuiaRemision;

        IF @EstadoGR IS NULL
            THROW 50140, N'La guía de remisión especificada no existe.', 1;

        IF @EstadoGR = N'ANULADO'
            THROW 50141, N'No se puede autorizar la salida de una guía de remisión anulada.', 1;

        IF @SalidaAutorizada = 1
            THROW 50142, N'La salida de esta guía de remisión ya fue autorizada previamente.', 1;

        IF @CantidadFisicaValidada <> @CantidadSacosGuia
            THROW 50143, N'Validación de carga fallida: la cantidad física cargada en la unidad no coincide exactamente con los sacos consignados en la Guía de Remisión.', 1;

        DECLARE @IdConstancia        INT;
        DECLARE @IdNotaTransferencia INT;
        DECLARE @IdUbicacion         INT;

        SELECT @IdConstancia = IdConstancia
        FROM dbo.OrdenEnvio
        WHERE IdOrdenEnvio = @IdOrdenEnvio;

        SELECT
            @IdNotaTransferencia = IdNotaTransferencia,
            @IdUbicacion         = IdUbicacion
        FROM dbo.ConstanciaInternamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE IdConstancia = @IdConstancia;

        IF EXISTS (
            SELECT 1
            FROM (
                SELECT lp.IdProducto, SUM(dnt.CantidadSacos) AS SacosDespacho
                FROM dbo.DetalleNotaTransferencia dnt
                INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
                WHERE dnt.IdNotaTransferencia = @IdNotaTransferencia
                GROUP BY lp.IdProducto
            ) req
            INNER JOIN dbo.ProductoBalanceado pb WITH (UPDLOCK, HOLDLOCK) ON req.IdProducto = pb.IdProducto
            WHERE pb.StockSacos < req.SacosDespacho
        )
            THROW 50144, N'Stock insuficiente de producto terminado para autorizar la salida.', 1;

        UPDATE pb
        SET pb.StockSacos = pb.StockSacos - desp.SacosDespacho
        FROM dbo.ProductoBalanceado pb
        INNER JOIN (
            SELECT lp.IdProducto, SUM(dnt.CantidadSacos) AS SacosDespacho
            FROM dbo.DetalleNotaTransferencia dnt
            INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
            WHERE dnt.IdNotaTransferencia = @IdNotaTransferencia
            GROUP BY lp.IdProducto
        ) desp ON pb.IdProducto = desp.IdProducto;

        UPDATE dbo.UbicacionAlmacen
        SET SacosOcupados = SacosOcupados - @CantidadSacosGuia
        WHERE IdUbicacion = @IdUbicacion;

        UPDATE dbo.GuiaRemision
        SET CantidadFisicaValidada  = @CantidadFisicaValidada,
            SalidaAutorizada        = 1,
            FechaAutorizacionSalida = GETDATE(),
            Estado                  = N'CONFIRMADO'
        WHERE IdGuiaRemision = @IdGuiaRemision;

        UPDATE dbo.ConstanciaInternamiento
        SET Estado = N'COMPLETADO'
        WHERE IdConstancia = @IdConstancia;

        UPDATE dbo.OrdenEnvio
        SET Estado = N'EN_RUTA'
        WHERE IdOrdenEnvio = @IdOrdenEnvio;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_GuiaRemision_RegistrarCargoEntrega]
    @IdGuiaRemision     INT,
    @CodigoCargoEntrega NVARCHAR(50)
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @SalidaAutorizada BIT;
        DECLARE @EstadoGR         NVARCHAR(30);
        DECLARE @IdOrdenEnvio     INT;

        SELECT
            @SalidaAutorizada = SalidaAutorizada,
            @EstadoGR         = Estado,
            @IdOrdenEnvio     = IdOrdenEnvio
        FROM dbo.GuiaRemision WITH (UPDLOCK, HOLDLOCK)
        WHERE IdGuiaRemision = @IdGuiaRemision;

        IF @EstadoGR IS NULL
            THROW 50145, N'La guía de remisión especificada no existe.', 1;

        IF @SalidaAutorizada = 0 OR @EstadoGR <> N'CONFIRMADO'
            THROW 50146, N'Solo se puede archivar el cargo de entrega de una guía con salida vehicular previamente autorizada.', 1;

        IF @CodigoCargoEntrega IS NULL OR LTRIM(RTRIM(@CodigoCargoEntrega)) = N''
            THROW 50147, N'Debe ingresar el código del cargo de entrega firmado por el transportista.', 1;

        UPDATE dbo.GuiaRemision
        SET CodigoCargoEntrega  = LTRIM(RTRIM(@CodigoCargoEntrega)),
            FechaCierreDespacho = GETDATE(),
            Estado              = N'COMPLETADO'
        WHERE IdGuiaRemision = @IdGuiaRemision;

        UPDATE dbo.OrdenEnvio
        SET Estado = N'COMPLETADO'
        WHERE IdOrdenEnvio = @IdOrdenEnvio;

        UPDATE pv
        SET pv.Estado = N'COMPLETADO'
        FROM dbo.PedidoVenta pv
        INNER JOIN dbo.OrdenEnvio oe ON pv.IdPedidoVenta = oe.IdPedidoVenta
        WHERE oe.IdOrdenEnvio = @IdOrdenEnvio;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_GuiaRemision_Anular]
    @IdGuiaRemision INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @SalidaAutorizada BIT;
        DECLARE @EstadoGR         NVARCHAR(30);

        SELECT
            @SalidaAutorizada = SalidaAutorizada,
            @EstadoGR         = Estado
        FROM dbo.GuiaRemision WITH (UPDLOCK, HOLDLOCK)
        WHERE IdGuiaRemision = @IdGuiaRemision;

        IF @EstadoGR IS NULL
            THROW 50148, N'La guía de remisión especificada no existe.', 1;

        IF @EstadoGR = N'ANULADO'
            THROW 50149, N'La guía de remisión ya se encuentra anulada.', 1;

        IF @SalidaAutorizada = 1
            THROW 50150, N'No se puede anular la guía de remisión porque la salida de la unidad vehicular ya fue autorizada.', 1;

        UPDATE dbo.GuiaRemision
        SET Estado = N'ANULADO'
        WHERE IdGuiaRemision = @IdGuiaRemision;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_PedidoVenta_Listar]
AS
BEGIN
    SELECT
        pv.IdPedidoVenta,
        pv.NumeroPedido,
        pv.IdCliente,
        c.NumeroDocumento AS DocumentoCliente,
        c.RazonSocial AS RazonSocialCliente,
        pv.FechaPedido,
        pv.FechaLimiteEntrega,
        pv.CantidadTotalSacos,
        pv.VolumenTotalToneladas,
        pv.ImporteTotal,
        pv.MotivoRechazo,
        pv.Estado
    FROM dbo.PedidoVenta pv
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    ORDER BY pv.IdPedidoVenta DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_PedidoVenta_ListarDetalle]
    @IdPedidoVenta INT
AS
BEGIN
    SELECT
        d.IdDetallePV,
        d.IdPedidoVenta,
        d.IdProducto,
        pb.Codigo AS CodigoProducto,
        pb.Nombre AS NombreProducto,
        pb.EtapaNutricional,
        d.CantidadSacos,
        d.PesoSacoKg,
        d.CantidadToneladas,
        d.PrecioPorTonelada,
        d.Subtotal
    FROM dbo.DetallePedidoVenta d
    INNER JOIN dbo.ProductoBalanceado pb ON d.IdProducto = pb.IdProducto
    WHERE d.IdPedidoVenta = @IdPedidoVenta
    ORDER BY d.IdDetallePV ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_PedidoVenta_Registrar]
    @IdCliente          INT,
    @FechaLimiteEntrega DATETIME,
    @PlazoViable        BIT           = 1,
    @MotivoRechazo      NVARCHAR(300) = NULL,
    @NumeroPedido       NVARCHAR(25)  = NULL,
    @Detalles           dbo.TipoDetallePedidoVenta READONLY,
    @IdPedidoVenta      INT           = NULL OUTPUT,
    @EstadoRegistrado   NVARCHAR(30)  = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE IdCliente = @IdCliente AND Estado = 1)
            THROW 50151, N'El cliente seleccionado no existe o se encuentra inhabilitado.', 1;

        IF @FechaLimiteEntrega IS NULL
            THROW 50152, N'Debe especificar la fecha límite de entrega requerida por el cliente.', 1;

        IF NOT EXISTS (SELECT 1 FROM @Detalles)
            THROW 50153, N'El pedido de venta debe incluir al menos un producto balanceado.', 1;

        IF EXISTS (SELECT IdProducto FROM @Detalles GROUP BY IdProducto HAVING COUNT(1) > 1)
            THROW 50154, N'No se permiten productos duplicados en el mismo pedido de venta.', 1;

        IF EXISTS (SELECT 1 FROM @Detalles WHERE CantidadSacos <= 0)
            THROW 50155, N'La cantidad de sacos por producto debe ser mayor a cero.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN dbo.ProductoBalanceado pb ON d.IdProducto = pb.IdProducto AND pb.Estado = 1
            WHERE pb.IdProducto IS NULL
        )
            THROW 50156, N'Uno o más productos balanceados no existen o están inhabilitados.', 1;

        IF @NumeroPedido IS NULL OR LTRIM(RTRIM(@NumeroPedido)) = N''
            SET @NumeroPedido = N'PV-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_PedidoVenta AS NVARCHAR(20)), 6);

        DECLARE @CantidadTotalSacos    INT;
        DECLARE @VolumenTotalToneladas DECIMAL(12,2);
        DECLARE @ImporteTotal          DECIMAL(12,2);

        SELECT
            @CantidadTotalSacos    = SUM(d.CantidadSacos),
            @VolumenTotalToneladas = SUM(CAST(ROUND((d.CantidadSacos * pb.PesoSacoKg) / 1000.00, 2) AS DECIMAL(12,2))),
            @ImporteTotal          = SUM(CAST(ROUND(ROUND((d.CantidadSacos * pb.PesoSacoKg) / 1000.00, 2) * pb.PrecioPorTonelada, 2) AS DECIMAL(12,2)))
        FROM @Detalles d
        INNER JOIN dbo.ProductoBalanceado pb ON d.IdProducto = pb.IdProducto;

        DECLARE @MotivoCalculado NVARCHAR(300) = N'';

        IF @VolumenTotalToneladas < 1.00
            SET @MotivoCalculado = N'Volumen insuficiente (' + CAST(@VolumenTotalToneladas AS NVARCHAR(20)) + N' t < 1.00 tonelada mínima requerida). ';

        IF @PlazoViable = 0 OR CAST(@FechaLimiteEntrega AS DATE) < CAST(GETDATE() AS DATE)
            SET @MotivoCalculado = @MotivoCalculado + N'Plazo de entrega inviable frente a la programación operativa de planta. ';

        IF LEN(@MotivoCalculado) > 0
        BEGIN
            SET @EstadoRegistrado = N'RECHAZADO';
            SET @MotivoCalculado = LEFT(LTRIM(RTRIM(@MotivoCalculado + ISNULL(@MotivoRechazo, N''))), 300);
        END
        ELSE
        BEGIN
            SET @EstadoRegistrado = N'CONFIRMADO';
            SET @MotivoCalculado = NULL;
        END

        INSERT INTO dbo.PedidoVenta (
            NumeroPedido,
            IdCliente,
            FechaPedido,
            FechaLimiteEntrega,
            CantidadTotalSacos,
            VolumenTotalToneladas,
            ImporteTotal,
            MotivoRechazo,
            Estado
        )
        VALUES (
            @NumeroPedido,
            @IdCliente,
            GETDATE(),
            @FechaLimiteEntrega,
            @CantidadTotalSacos,
            @VolumenTotalToneladas,
            @ImporteTotal,
            @MotivoCalculado,
            @EstadoRegistrado
        );

        SET @IdPedidoVenta = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.DetallePedidoVenta (
            IdPedidoVenta,
            IdProducto,
            CantidadSacos,
            PesoSacoKg,
            CantidadToneladas,
            PrecioPorTonelada,
            Subtotal
        )
        SELECT
            @IdPedidoVenta,
            d.IdProducto,
            d.CantidadSacos,
            pb.PesoSacoKg,
            CAST(ROUND((d.CantidadSacos * pb.PesoSacoKg) / 1000.00, 2) AS DECIMAL(12,2)),
            pb.PrecioPorTonelada,
            CAST(ROUND(ROUND((d.CantidadSacos * pb.PesoSacoKg) / 1000.00, 2) * pb.PrecioPorTonelada, 2) AS DECIMAL(12,2))
        FROM @Detalles d
        INNER JOIN dbo.ProductoBalanceado pb ON d.IdProducto = pb.IdProducto;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_PedidoVenta_Anular]
    @IdPedidoVenta INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoPV NVARCHAR(30);
        SELECT @EstadoPV = Estado
        FROM dbo.PedidoVenta WITH (UPDLOCK, HOLDLOCK)
        WHERE IdPedidoVenta = @IdPedidoVenta;

        IF @EstadoPV IS NULL
            THROW 50157, N'El pedido de venta especificado no existe.', 1;

        IF @EstadoPV = N'ANULADO'
            THROW 50158, N'El pedido de venta ya se encuentra anulado.', 1;

        IF @EstadoPV = N'COMPLETADO'
            THROW 50159, N'No se puede anular un pedido de venta cuyo despacho ya fue completado.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.OrdenFabricacion
            WHERE IdPedidoVenta = @IdPedidoVenta
              AND Estado NOT IN (N'PENDIENTE', N'ANULADO')
        )
            THROW 50160, N'No se puede anular el pedido de venta porque ya cuenta con una Orden de Fabricación confirmada por Producción.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.OrdenEnvio
            WHERE IdPedidoVenta = @IdPedidoVenta
              AND Estado IN (N'CONFIRMADO', N'EN_RUTA', N'COMPLETADO')
        )
            THROW 50160, N'No se puede anular el pedido de venta porque ya cuenta con una Orden de Envío activa.', 1;

        UPDATE dbo.OrdenFabricacion
        SET Estado = N'ANULADO'
        WHERE IdPedidoVenta = @IdPedidoVenta
          AND Estado = N'PENDIENTE';

        UPDATE dbo.OrdenEnvio
        SET Estado = N'ANULADO'
        WHERE IdPedidoVenta = @IdPedidoVenta
          AND Estado = N'POSTERGADO';

        UPDATE dbo.PedidoVenta
        SET Estado = N'ANULADO'
        WHERE IdPedidoVenta = @IdPedidoVenta;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenFabricacion_Listar]
AS
BEGIN
    SELECT
        ofab.IdOrdenFabricacion,
        ofab.NumeroOrdenFab,
        ofab.IdPedidoVenta,
        pv.NumeroPedido,
        c.RazonSocial AS RazonSocialCliente,
        (
            SELECT STRING_AGG(pb.Nombre + N' (' + CAST(dpv.CantidadSacos AS NVARCHAR(10)) + N' sacos)', N', ')
            FROM dbo.DetallePedidoVenta dpv
            INNER JOIN dbo.ProductoBalanceado pb ON dpv.IdProducto = pb.IdProducto
            WHERE dpv.IdPedidoVenta = pv.IdPedidoVenta
        ) AS Productos,
        ofab.FechaEmision,
        ofab.FechaLimiteEntrega,
        ofab.VolumenRequeridoToneladas,
        ofab.CantidadTotalSacos,
        ofab.FechaConfirmacionProduccion,
        ofab.Observacion,
        ofab.Estado
    FROM dbo.OrdenFabricacion ofab
    INNER JOIN dbo.PedidoVenta pv ON ofab.IdPedidoVenta = pv.IdPedidoVenta
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    ORDER BY ofab.IdOrdenFabricacion DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenFabricacion_Registrar]
    @IdPedidoVenta      INT,
    @Observacion        NVARCHAR(250) = NULL,
    @NumeroOrdenFab     NVARCHAR(25)  = NULL,
    @IdOrdenFabricacion INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoPV           NVARCHAR(30);
        DECLARE @FechaLimiteEntrega DATETIME;
        DECLARE @VolumenTotal       DECIMAL(12,2);
        DECLARE @CantidadSacos      INT;

        SELECT
            @EstadoPV           = Estado,
            @FechaLimiteEntrega = FechaLimiteEntrega,
            @VolumenTotal       = VolumenTotalToneladas,
            @CantidadSacos      = CantidadTotalSacos
        FROM dbo.PedidoVenta WITH (UPDLOCK, HOLDLOCK)
        WHERE IdPedidoVenta = @IdPedidoVenta;

        IF @EstadoPV IS NULL
            THROW 50161, N'El pedido de venta indicado no existe.', 1;

        IF @EstadoPV <> N'CONFIRMADO'
            THROW 50162, N'Solo se puede generar una Orden de Fabricación a partir de un Pedido de Venta autorizado (CONFIRMADO).', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.OrdenFabricacion
            WHERE IdPedidoVenta = @IdPedidoVenta
              AND Estado <> N'ANULADO'
        )
            THROW 50163, N'El pedido de venta ya cuenta con una Orden de Fabricación activa asociada (relación 1:1).', 1;

        IF @NumeroOrdenFab IS NULL OR LTRIM(RTRIM(@NumeroOrdenFab)) = N''
            SET @NumeroOrdenFab = N'OF-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_OrdenFabricacion AS NVARCHAR(20)), 6);

        INSERT INTO dbo.OrdenFabricacion (
            NumeroOrdenFab,
            IdPedidoVenta,
            FechaEmision,
            FechaLimiteEntrega,
            VolumenRequeridoToneladas,
            CantidadTotalSacos,
            FechaConfirmacionProduccion,
            Observacion,
            Estado
        )
        VALUES (
            @NumeroOrdenFab,
            @IdPedidoVenta,
            GETDATE(),
            @FechaLimiteEntrega,
            @VolumenTotal,
            @CantidadSacos,
            NULL,
            @Observacion,
            N'PENDIENTE'
        );

        SET @IdOrdenFabricacion = CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenFabricacion_ConfirmarRecepcion]
    @IdOrdenFabricacion INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoOF NVARCHAR(30);
        SELECT @EstadoOF = Estado
        FROM dbo.OrdenFabricacion WITH (UPDLOCK, HOLDLOCK)
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion;

        IF @EstadoOF IS NULL
            THROW 50164, N'La orden de fabricación especificada no existe.', 1;

        IF @EstadoOF <> N'PENDIENTE'
            THROW 50165, N'Solo se puede confirmar la recepción de órdenes de fabricación en estado PENDIENTE.', 1;

        UPDATE dbo.OrdenFabricacion
        SET Estado                      = N'CONFIRMADO',
            FechaConfirmacionProduccion = GETDATE()
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenFabricacion_Anular]
    @IdOrdenFabricacion INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoOF NVARCHAR(30);
        SELECT @EstadoOF = Estado
        FROM dbo.OrdenFabricacion WITH (UPDLOCK, HOLDLOCK)
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion;

        IF @EstadoOF IS NULL
            THROW 50166, N'La orden de fabricación especificada no existe.', 1;

        IF @EstadoOF = N'ANULADO'
            THROW 50167, N'La orden de fabricación ya se encuentra anulada.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.SolicitudMateriaPrima
            WHERE IdOrdenFabricacion = @IdOrdenFabricacion
              AND Estado <> N'ANULADO'
        )
            THROW 50168, N'No se puede anular la orden de fabricación porque Producción ya emitió una Solicitud de Materia Prima activa.', 1;

        UPDATE dbo.OrdenFabricacion
        SET Estado = N'ANULADO'
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenEnvio_Listar]
AS
BEGIN
    SELECT
        oe.IdOrdenEnvio,
        oe.NumeroOrdenEnvio,
        oe.IdPedidoVenta,
        pv.NumeroPedido,
        c.RazonSocial AS RazonSocialCliente,
        oe.IdConstancia,
        ci.NumeroConstancia,
        ci.CantidadSacos,
        oe.IdTransportista,
        t.RazonSocial AS RazonSocialTransportista,
        oe.IdUnidadVehicular,
        uv.Placa,
        oe.TarifaFlete,
        oe.FechaProgramacion,
        oe.MotivoPostergacion,
        oe.Estado
    FROM dbo.OrdenEnvio oe
    INNER JOIN dbo.PedidoVenta pv ON oe.IdPedidoVenta = pv.IdPedidoVenta
    INNER JOIN dbo.Cliente c ON pv.IdCliente = c.IdCliente
    LEFT JOIN dbo.ConstanciaInternamiento ci ON oe.IdConstancia = ci.IdConstancia
    LEFT JOIN dbo.Transportista t ON oe.IdTransportista = t.IdTransportista
    LEFT JOIN dbo.UnidadVehicular uv ON oe.IdUnidadVehicular = uv.IdUnidadVehicular
    ORDER BY oe.IdOrdenEnvio DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenEnvio_Registrar]
    @IdPedidoVenta      INT,
    @IdConstancia       INT           = NULL,
    @IdTransportista    INT           = NULL,
    @IdUnidadVehicular  INT           = NULL,
    @TarifaFlete        DECIMAL(12,2) = 0.00,
    @MotivoPostergacion NVARCHAR(300) = NULL,
    @NumeroOrdenEnvio   NVARCHAR(25)  = NULL,
    @IdOrdenEnvio       INT           = NULL OUTPUT,
    @EstadoRegistrado   NVARCHAR(30)  = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoPV     NVARCHAR(30);
        DECLARE @SacosPedido  INT;
        DECLARE @VolumenPedido DECIMAL(12,2);

        SELECT
            @EstadoPV      = Estado,
            @SacosPedido   = CantidadTotalSacos,
            @VolumenPedido = VolumenTotalToneladas
        FROM dbo.PedidoVenta WITH (UPDLOCK, HOLDLOCK)
        WHERE IdPedidoVenta = @IdPedidoVenta;

        IF @EstadoPV IS NULL
            THROW 50169, N'El pedido de venta indicado no existe.', 1;

        IF @EstadoPV <> N'CONFIRMADO'
            THROW 50170, N'El pedido de venta no está en estado CONFIRMADO disponible para programación de envío.', 1;

        IF @NumeroOrdenEnvio IS NULL OR LTRIM(RTRIM(@NumeroOrdenEnvio)) = N''
            SET @NumeroOrdenEnvio = N'OE-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_OrdenEnvio AS NVARCHAR(20)), 6);

        IF @IdConstancia IS NULL
        BEGIN
            SELECT TOP (1) @IdConstancia = ci.IdConstancia
            FROM dbo.ConstanciaInternamiento ci WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.NotaTransferencia nt ON ci.IdNotaTransferencia = nt.IdNotaTransferencia
            WHERE ci.Estado = N'CONFIRMADO'
              AND EXISTS (
                  SELECT 1
                  FROM dbo.DetalleNotaTransferencia dnt
                  INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
                  INNER JOIN dbo.OrdenFabricacion ofab ON lp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
                  WHERE dnt.IdNotaTransferencia = nt.IdNotaTransferencia
                    AND ofab.IdPedidoVenta = @IdPedidoVenta
              )
            ORDER BY ci.IdConstancia DESC;
        END

        DECLARE @ConstanciaValida BIT = 0;
        DECLARE @SacosConstancia  INT = 0;
        DECLARE @EstadoCI         NVARCHAR(30);

        IF @IdConstancia IS NOT NULL
        BEGIN
            SELECT
                @EstadoCI        = ci.Estado,
                @SacosConstancia = ci.CantidadSacos
            FROM dbo.ConstanciaInternamiento ci WITH (UPDLOCK, HOLDLOCK)
            WHERE ci.IdConstancia = @IdConstancia
              AND EXISTS (
                  SELECT 1
                  FROM dbo.DetalleNotaTransferencia dnt
                  INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
                  INNER JOIN dbo.OrdenFabricacion ofab ON lp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
                  WHERE dnt.IdNotaTransferencia = ci.IdNotaTransferencia
                    AND ofab.IdPedidoVenta = @IdPedidoVenta
              );

            IF @EstadoCI = N'CONFIRMADO' AND @SacosConstancia >= @SacosPedido
                SET @ConstanciaValida = 1;
        END

        IF @ConstanciaValida = 0
        BEGIN
            DECLARE @MotivoPostFinal NVARCHAR(300);
            SET @MotivoPostFinal = ISNULL(
                NULLIF(LTRIM(RTRIM(@MotivoPostergacion)), N''),
                N'Programación postergada: no existe Constancia de Internamiento activa con el lote completo en almacén.'
            );

            INSERT INTO dbo.OrdenEnvio (
                NumeroOrdenEnvio,
                IdPedidoVenta,
                IdConstancia,
                IdTransportista,
                IdUnidadVehicular,
                TarifaFlete,
                FechaProgramacion,
                MotivoPostergacion,
                Estado
            )
            VALUES (
                @NumeroOrdenEnvio,
                @IdPedidoVenta,
                NULL,
                @IdTransportista,
                @IdUnidadVehicular,
                ISNULL(@TarifaFlete, 0.00),
                GETDATE(),
                @MotivoPostFinal,
                N'POSTERGADO'
            );

            SET @IdOrdenEnvio = CAST(SCOPE_IDENTITY() AS INT);
            SET @EstadoRegistrado = N'POSTERGADO';

            COMMIT TRAN;
            RETURN;
        END

        IF @IdTransportista IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Transportista WHERE IdTransportista = @IdTransportista AND Estado = 1)
            THROW 50171, N'Debe asignar un transportista activo a la orden de envío.', 1;

        DECLARE @CapacidadUnidad DECIMAL(12,2);
        SELECT @CapacidadUnidad = CapacidadToneladas
        FROM dbo.UnidadVehicular
        WHERE IdUnidadVehicular = @IdUnidadVehicular
          AND IdTransportista = @IdTransportista
          AND Estado = 1;

        IF @CapacidadUnidad IS NULL
            THROW 50172, N'La unidad vehicular no existe, está inhabilitada o no pertenece al transportista seleccionado.', 1;

        IF @CapacidadUnidad < @VolumenPedido
            THROW 50173, N'La capacidad en toneladas de la unidad vehicular es insuficiente para el volumen total del pedido.', 1;

        IF @TarifaFlete IS NULL OR @TarifaFlete <= 0.00
            THROW 50174, N'La tarifa de flete aprobada debe ser mayor a cero.', 1;

        INSERT INTO dbo.OrdenEnvio (
            NumeroOrdenEnvio,
            IdPedidoVenta,
            IdConstancia,
            IdTransportista,
            IdUnidadVehicular,
            TarifaFlete,
            FechaProgramacion,
            MotivoPostergacion,
            Estado
        )
        VALUES (
            @NumeroOrdenEnvio,
            @IdPedidoVenta,
            @IdConstancia,
            @IdTransportista,
            @IdUnidadVehicular,
            @TarifaFlete,
            GETDATE(),
            NULL,
            N'CONFIRMADO'
        );

        SET @IdOrdenEnvio = CAST(SCOPE_IDENTITY() AS INT);
        SET @EstadoRegistrado = N'CONFIRMADO';

        UPDATE dbo.ConstanciaInternamiento
        SET Estado = N'COMPROMETIDO'
        WHERE IdConstancia = @IdConstancia;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OrdenEnvio_Anular]
    @IdOrdenEnvio INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoOE     NVARCHAR(30);
        DECLARE @IdConstancia INT;

        SELECT
            @EstadoOE     = Estado,
            @IdConstancia = IdConstancia
        FROM dbo.OrdenEnvio WITH (UPDLOCK, HOLDLOCK)
        WHERE IdOrdenEnvio = @IdOrdenEnvio;

        IF @EstadoOE IS NULL
            THROW 50175, N'La orden de envío especificada no existe.', 1;

        IF @EstadoOE = N'ANULADO'
            THROW 50176, N'La orden de envío ya se encuentra anulada.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.GuiaRemision
            WHERE IdOrdenEnvio = @IdOrdenEnvio
              AND Estado <> N'ANULADO'
        )
            THROW 50177, N'No se puede anular la orden de envío porque Almacén ya emitió la Guía de Remisión correspondiente.', 1;

        IF @EstadoOE = N'CONFIRMADO' AND @IdConstancia IS NOT NULL
        BEGIN
            UPDATE dbo.ConstanciaInternamiento
            SET Estado = N'CONFIRMADO'
            WHERE IdConstancia = @IdConstancia;
        END

        UPDATE dbo.OrdenEnvio
        SET Estado = N'ANULADO'
        WHERE IdOrdenEnvio = @IdOrdenEnvio;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_SolicitudMateriaPrima_Listar]
AS
BEGIN
    SELECT
        smp.IdSolicitudMP,
        smp.NumeroSolicitud,
        smp.IdOrdenFabricacion,
        ofab.NumeroOrdenFab,
        smp.IdFormula,
        fn.Codigo AS CodigoFormula,
        fn.Nombre AS NombreFormula,
        pb.Nombre AS NombreProducto,
        smp.EsComplementaria,
        smp.VolumenObjetivoToneladas,
        smp.FechaSolicitud,
        smp.Observacion,
        smp.Estado
    FROM dbo.SolicitudMateriaPrima smp
    INNER JOIN dbo.OrdenFabricacion ofab ON smp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
    INNER JOIN dbo.FormulaNutricional fn ON smp.IdFormula = fn.IdFormula
    INNER JOIN dbo.ProductoBalanceado pb ON fn.IdProducto = pb.IdProducto
    ORDER BY smp.IdSolicitudMP DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_SolicitudMateriaPrima_ListarDetalle]
    @IdSolicitudMP INT
AS
BEGIN
    SELECT
        d.IdDetalleSMP,
        d.IdSolicitudMP,
        d.IdMateriaPrima,
        mp.Codigo AS CodigoMateriaPrima,
        mp.Nombre AS NombreMateriaPrima,
        mp.UnidadMedida,
        d.PorcentajeFormula,
        d.CantidadRequeridaToneladas
    FROM dbo.DetalleSolicitudMateriaPrima d
    INNER JOIN dbo.MateriaPrima mp ON d.IdMateriaPrima = mp.IdMateriaPrima
    WHERE d.IdSolicitudMP = @IdSolicitudMP
    ORDER BY d.PorcentajeFormula DESC, d.IdDetalleSMP ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_SolicitudMateriaPrima_Registrar]
    @IdOrdenFabricacion      INT,
    @IdFormula               INT           = NULL,
    @EsComplementaria        BIT           = 0,
    @Observacion             NVARCHAR(250) = NULL,
    @NumeroSolicitud         NVARCHAR(25)  = NULL,
    @DetallesComplementarios dbo.TipoDetalleSolicitudMP READONLY,
    @IdSolicitudMP           INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoOF        NVARCHAR(30);
        DECLARE @FechaConfirmOF  DATETIME;
        DECLARE @IdPedidoVenta   INT;

        SELECT
            @EstadoOF       = Estado,
            @FechaConfirmOF = FechaConfirmacionProduccion,
            @IdPedidoVenta  = IdPedidoVenta
        FROM dbo.OrdenFabricacion WITH (UPDLOCK, HOLDLOCK)
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion;

        IF @EstadoOF IS NULL
            THROW 50178, N'La orden de fabricación indicada no existe.', 1;

        IF @EstadoOF NOT IN (N'CONFIRMADO', N'EN_PROCESO') OR @FechaConfirmOF IS NULL
            THROW 50179, N'La Orden de Fabricación debe contar con recepción confirmada por Producción antes de solicitar materia prima.', 1;

        IF @IdFormula IS NULL
        BEGIN
            DECLARE @CantidadProductosPedido INT;
            SELECT @CantidadProductosPedido = COUNT(1)
            FROM dbo.DetallePedidoVenta
            WHERE IdPedidoVenta = @IdPedidoVenta;

            IF @CantidadProductosPedido > 1
                THROW 50180, N'El pedido contiene múltiples productos; especifique el @IdFormula correspondiente al producto a dosificar.', 1;

            SELECT @IdFormula = fn.IdFormula
            FROM dbo.DetallePedidoVenta dpv
            INNER JOIN dbo.FormulaNutricional fn ON dpv.IdProducto = fn.IdProducto AND fn.Estado = 1
            WHERE dpv.IdPedidoVenta = @IdPedidoVenta;

            IF @IdFormula IS NULL
                THROW 50181, N'El producto balanceado de la orden no cuenta con una fórmula nutricional activa vigente.', 1;
        END

        DECLARE @IdProductoFormula INT;
        SELECT @IdProductoFormula = IdProducto
        FROM dbo.FormulaNutricional
        WHERE IdFormula = @IdFormula AND Estado = 1;

        IF @IdProductoFormula IS NULL
            THROW 50182, N'La fórmula nutricional seleccionada no existe o se encuentra inhabilitada.', 1;

        DECLARE @VolumenProducto DECIMAL(12,2);
        SELECT @VolumenProducto = CantidadToneladas
        FROM dbo.DetallePedidoVenta
        WHERE IdPedidoVenta = @IdPedidoVenta
          AND IdProducto = @IdProductoFormula;

        IF @VolumenProducto IS NULL
            THROW 50183, N'La fórmula nutricional seleccionada no corresponde a ningún producto del Pedido de Venta vinculado.', 1;

        IF @NumeroSolicitud IS NULL OR LTRIM(RTRIM(@NumeroSolicitud)) = N''
            SET @NumeroSolicitud = N'SMP-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_SolicitudMP AS NVARCHAR(20)), 6);

        IF @EsComplementaria = 0
        BEGIN
            IF EXISTS (
                SELECT 1
                FROM dbo.SolicitudMateriaPrima
                WHERE IdOrdenFabricacion = @IdOrdenFabricacion
                  AND IdFormula = @IdFormula
                  AND EsComplementaria = 0
                  AND Estado <> N'ANULADO'
            )
                THROW 50184, N'Ya existe una solicitud inicial activa de materia prima para esta orden y fórmula. Use @EsComplementaria = 1 si requiere faltantes.', 1;

            DECLARE @Dosificacion TABLE (
                IdMateriaPrima             INT PRIMARY KEY,
                PorcentajeFormula          DECIMAL(5,2) NOT NULL,
                CantidadRequeridaToneladas DECIMAL(12,2) NOT NULL
            );

            INSERT INTO @Dosificacion (IdMateriaPrima, PorcentajeFormula, CantidadRequeridaToneladas)
            SELECT
                fd.IdMateriaPrima,
                fd.Porcentaje,
                CAST(ROUND((@VolumenProducto * fd.Porcentaje) / 100.00, 2) AS DECIMAL(12,2))
            FROM dbo.FormulaDetalle fd
            WHERE fd.IdFormula = @IdFormula
              AND fd.Estado = 1;

            DECLARE @DiferenciaRedondeo DECIMAL(12,2);
            SELECT @DiferenciaRedondeo = @VolumenProducto - SUM(CantidadRequeridaToneladas)
            FROM @Dosificacion;

            IF @DiferenciaRedondeo <> 0.00
            BEGIN
                DECLARE @IdMPMayor INT;
                SELECT TOP (1) @IdMPMayor = IdMateriaPrima
                FROM @Dosificacion
                ORDER BY PorcentajeFormula DESC, IdMateriaPrima ASC;

                UPDATE @Dosificacion
                SET CantidadRequeridaToneladas = CantidadRequeridaToneladas + @DiferenciaRedondeo
                WHERE IdMateriaPrima = @IdMPMayor;
            END

            INSERT INTO dbo.SolicitudMateriaPrima (
                NumeroSolicitud,
                IdOrdenFabricacion,
                IdFormula,
                EsComplementaria,
                VolumenObjetivoToneladas,
                FechaSolicitud,
                Observacion,
                Estado
            )
            VALUES (
                @NumeroSolicitud,
                @IdOrdenFabricacion,
                @IdFormula,
                0,
                @VolumenProducto,
                GETDATE(),
                @Observacion,
                N'PENDIENTE'
            );

            SET @IdSolicitudMP = CAST(SCOPE_IDENTITY() AS INT);

            INSERT INTO dbo.DetalleSolicitudMateriaPrima (IdSolicitudMP, IdMateriaPrima, PorcentajeFormula, CantidadRequeridaToneladas)
            SELECT @IdSolicitudMP, IdMateriaPrima, PorcentajeFormula, CantidadRequeridaToneladas
            FROM @Dosificacion;
        END
        ELSE
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM @DetallesComplementarios)
                THROW 50185, N'Para una solicitud complementaria debe especificar las materias primas y cantidades faltantes.', 1;

            IF EXISTS (
                SELECT 1
                FROM @DetallesComplementarios dc
                LEFT JOIN dbo.FormulaDetalle fd
                    ON fd.IdFormula = @IdFormula AND fd.IdMateriaPrima = dc.IdMateriaPrima AND fd.Estado = 1
                WHERE fd.IdFormulaDetalle IS NULL OR dc.CantidadRequeridaToneladas <= 0.00
            )
                THROW 50186, N'Los insumos complementarios deben pertenecer a la fórmula vigente y tener cantidad mayor a cero.', 1;

            DECLARE @VolumenComplementario DECIMAL(12,2);
            SELECT @VolumenComplementario = SUM(CantidadRequeridaToneladas) FROM @DetallesComplementarios;

            INSERT INTO dbo.SolicitudMateriaPrima (
                NumeroSolicitud,
                IdOrdenFabricacion,
                IdFormula,
                EsComplementaria,
                VolumenObjetivoToneladas,
                FechaSolicitud,
                Observacion,
                Estado
            )
            VALUES (
                @NumeroSolicitud,
                @IdOrdenFabricacion,
                @IdFormula,
                1,
                @VolumenComplementario,
                GETDATE(),
                ISNULL(@Observacion, N'Solicitud complementaria por faltante de insumos en planta'),
                N'PENDIENTE'
            );

            SET @IdSolicitudMP = CAST(SCOPE_IDENTITY() AS INT);

            INSERT INTO dbo.DetalleSolicitudMateriaPrima (IdSolicitudMP, IdMateriaPrima, PorcentajeFormula, CantidadRequeridaToneladas)
            SELECT
                @IdSolicitudMP,
                dc.IdMateriaPrima,
                fd.Porcentaje,
                dc.CantidadRequeridaToneladas
            FROM @DetallesComplementarios dc
            INNER JOIN dbo.FormulaDetalle fd
                ON fd.IdFormula = @IdFormula AND fd.IdMateriaPrima = dc.IdMateriaPrima AND fd.Estado = 1;
        END

        IF @EstadoOF = N'CONFIRMADO'
        BEGIN
            UPDATE dbo.OrdenFabricacion
            SET Estado = N'EN_PROCESO'
            WHERE IdOrdenFabricacion = @IdOrdenFabricacion;
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_SolicitudMateriaPrima_Anular]
    @IdSolicitudMP INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoSMP          NVARCHAR(30);
        DECLARE @IdOrdenFabricacion INT;

        SELECT
            @EstadoSMP          = Estado,
            @IdOrdenFabricacion = IdOrdenFabricacion
        FROM dbo.SolicitudMateriaPrima WITH (UPDLOCK, HOLDLOCK)
        WHERE IdSolicitudMP = @IdSolicitudMP;

        IF @EstadoSMP IS NULL
            THROW 50187, N'La solicitud de materia prima especificada no existe.', 1;

        IF @EstadoSMP = N'ANULADO'
            THROW 50188, N'La solicitud de materia prima ya se encuentra anulada.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.SalidaAbastecimiento
            WHERE IdSolicitudMP = @IdSolicitudMP
              AND Estado = N'COMPLETADO'
        )
            THROW 50189, N'No se puede anular la solicitud porque Almacén ya ejecutó la Salida de Abastecimiento de insumos.', 1;

        UPDATE dbo.SalidaAbastecimiento
        SET Estado = N'ANULADO'
        WHERE IdSolicitudMP = @IdSolicitudMP
          AND Estado = N'ALERTA_FALTA_STOCK';

        UPDATE dbo.SolicitudMateriaPrima
        SET Estado = N'ANULADO'
        WHERE IdSolicitudMP = @IdSolicitudMP;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.SolicitudMateriaPrima
            WHERE IdOrdenFabricacion = @IdOrdenFabricacion
              AND Estado <> N'ANULADO'
        )
        AND NOT EXISTS (
            SELECT 1
            FROM dbo.LoteProducto
            WHERE IdOrdenFabricacion = @IdOrdenFabricacion
              AND Estado <> N'ANULADO'
        )
        BEGIN
            UPDATE dbo.OrdenFabricacion
            SET Estado = N'CONFIRMADO'
            WHERE IdOrdenFabricacion = @IdOrdenFabricacion
              AND Estado = N'EN_PROCESO';
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_LoteProducto_Listar]
AS
BEGIN
    SELECT
        lp.IdLoteProducto,
        lp.CodigoLote,
        lp.IdOrdenFabricacion,
        ofab.NumeroOrdenFab,
        lp.IdSalida,
        sa.NumeroSalida,
        lp.IdProducto,
        pb.Codigo AS CodigoProducto,
        pb.Nombre AS NombreProducto,
        lp.IdOperario,
        (op.Nombres + N' ' + op.Apellidos) AS OperarioResponsable,
        lp.InsumosCompletos,
        lp.TemperaturaPeletizado,
        lp.CantidadSacos,
        lp.PesoTotalToneladas,
        lp.FechaElaboracion,
        lp.Estado
    FROM dbo.LoteProducto lp
    INNER JOIN dbo.OrdenFabricacion ofab ON lp.IdOrdenFabricacion = ofab.IdOrdenFabricacion
    INNER JOIN dbo.SalidaAbastecimiento sa ON lp.IdSalida = sa.IdSalida
    INNER JOIN dbo.ProductoBalanceado pb ON lp.IdProducto = pb.IdProducto
    INNER JOIN dbo.OperarioProduccion op ON lp.IdOperario = op.IdOperario
    ORDER BY lp.IdLoteProducto DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_LoteProducto_ListarConsumo]
    @IdLoteProducto INT
AS
BEGIN
    SELECT
        cil.IdConsumoLote,
        cil.IdLoteProducto,
        cil.IdDetalleSalida,
        cil.IdLoteMP,
        lmp.CodigoLoteMP,
        lmp.GuiaProveedor,
        lmp.FechaIngreso AS FechaIngresoGrano,
        cil.IdMateriaPrima,
        mp.Nombre AS NombreMateriaPrima,
        cil.CantidadConsumidaToneladas
    FROM dbo.ConsumoInsumoLote cil
    INNER JOIN dbo.LoteMateriaPrima lmp ON cil.IdLoteMP = lmp.IdLoteMP
    INNER JOIN dbo.MateriaPrima mp ON cil.IdMateriaPrima = mp.IdMateriaPrima
    WHERE cil.IdLoteProducto = @IdLoteProducto
    ORDER BY cil.IdConsumoLote ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_LoteProducto_Registrar]
    @IdOrdenFabricacion    INT,
    @IdSalida              INT,
    @IdOperario            INT,
    @InsumosCompletos      BIT,
    @TemperaturaPeletizado DECIMAL(5,2),
    @CantidadSacos         INT,
    @CodigoLote            NVARCHAR(30) = NULL,
    @IdLoteProducto        INT          = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF @InsumosCompletos IS NULL OR @InsumosCompletos = 0
            THROW 50190, N'Cierre de lote bloqueado: los insumos recibidos en planta están incompletos (InsumosCompletos = 0). Registre una Solicitud de Materia Prima complementaria (EsComplementaria = 1).', 1;

        IF @TemperaturaPeletizado IS NULL OR @TemperaturaPeletizado < 80.00 OR @TemperaturaPeletizado > 85.00
            THROW 50191, N'Control térmico rechazado: la temperatura de peletizado debe encontrarse estrictamente entre 80.00 °C y 85.00 °C para habilitar el ensacado.', 1;

        IF @CantidadSacos IS NULL OR @CantidadSacos <= 0
            THROW 50192, N'La cantidad de sacos elaborados debe ser mayor a cero.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.OperarioProduccion WHERE IdOperario = @IdOperario AND Estado = 1)
            THROW 50193, N'El operario de producción seleccionado no existe o está inhabilitado.', 1;

        DECLARE @EstadoOF      NVARCHAR(30);
        DECLARE @IdPedidoVenta INT;
        DECLARE @SacosOrden    INT;

        SELECT
            @EstadoOF      = Estado,
            @IdPedidoVenta = IdPedidoVenta,
            @SacosOrden    = CantidadTotalSacos
        FROM dbo.OrdenFabricacion WITH (UPDLOCK, HOLDLOCK)
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion;

        IF @EstadoOF IS NULL OR @EstadoOF NOT IN (N'CONFIRMADO', N'EN_PROCESO')
            THROW 50194, N'La orden de fabricación no existe o no se encuentra habilitada para producción.', 1;

        DECLARE @IdProductoLote INT;
        DECLARE @IdFormulaLote  INT;

        SELECT
            @IdProductoLote = fn.IdProducto,
            @IdFormulaLote  = fn.IdFormula
        FROM dbo.SalidaAbastecimiento sa
        INNER JOIN dbo.SolicitudMateriaPrima smp ON sa.IdSolicitudMP = smp.IdSolicitudMP
        INNER JOIN dbo.FormulaNutricional fn ON smp.IdFormula = fn.IdFormula
        WHERE sa.IdSalida = @IdSalida
          AND sa.Estado = N'COMPLETADO'
          AND smp.IdOrdenFabricacion = @IdOrdenFabricacion;

        IF @IdProductoLote IS NULL
            THROW 50195, N'La Salida de Abastecimiento indicada no existe, no está COMPLETADA o no corresponde a la Orden de Fabricación.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.LoteProducto
            WHERE IdSalida = @IdSalida
              AND Estado <> N'ANULADO'
        )
            THROW 50196, N'La Salida de Abastecimiento indicada ya fue consumida en otro Lote de Producto activo.', 1;

        DECLARE @ToneladasRequeridas     DECIMAL(12,2);
        DECLARE @SacosRequeridosProducto INT;

        SELECT
            @ToneladasRequeridas     = CantidadToneladas,
            @SacosRequeridosProducto = CantidadSacos
        FROM dbo.DetallePedidoVenta
        WHERE IdPedidoVenta = @IdPedidoVenta
          AND IdProducto = @IdProductoLote;

        IF @SacosRequeridosProducto IS NULL OR @CantidadSacos <> @SacosRequeridosProducto
            THROW 50192, N'La cantidad de sacos elaborados debe coincidir exactamente con los sacos requeridos del producto en la orden.', 1;

        DECLARE @ToneladasAbastecidas DECIMAL(12,2);
        SELECT @ToneladasAbastecidas = ISNULL(SUM(dsa.CantidadExtraidaToneladas), 0.00)
        FROM dbo.DetalleSalidaAbastecimiento dsa
        INNER JOIN dbo.SalidaAbastecimiento sa ON dsa.IdSalida = sa.IdSalida
        INNER JOIN dbo.SolicitudMateriaPrima smp ON sa.IdSolicitudMP = smp.IdSolicitudMP
        WHERE smp.IdOrdenFabricacion = @IdOrdenFabricacion
          AND smp.IdFormula = @IdFormulaLote
          AND sa.Estado = N'COMPLETADO'
          AND NOT EXISTS (
              SELECT 1
              FROM dbo.ConsumoInsumoLote cil
              INNER JOIN dbo.LoteProducto lp ON cil.IdLoteProducto = lp.IdLoteProducto
              WHERE cil.IdDetalleSalida = dsa.IdDetalleSalida
                AND lp.Estado <> N'ANULADO'
          );

        IF @ToneladasAbastecidas < @ToneladasRequeridas
            THROW 50197, N'Los insumos abastecidos disponibles no cubren el 100 % de la fórmula requerida. Emita y atienda una Solicitud de Materia Prima complementaria.', 1;

        DECLARE @PesoSacoKg         INT;
        DECLARE @PesoTotalToneladas DECIMAL(12,2);

        SELECT @PesoSacoKg = PesoSacoKg
        FROM dbo.ProductoBalanceado
        WHERE IdProducto = @IdProductoLote;

        SET @PesoTotalToneladas = CAST(ROUND((@CantidadSacos * @PesoSacoKg) / 1000.00, 2) AS DECIMAL(12,2));

        IF @CodigoLote IS NULL OR LTRIM(RTRIM(@CodigoLote)) = N''
            SET @CodigoLote = N'LP-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_LoteProducto AS NVARCHAR(20)), 6);

        IF EXISTS (SELECT 1 FROM dbo.LoteProducto WHERE CodigoLote = @CodigoLote)
            THROW 50198, N'El código de lote ingresado ya se encuentra registrado.', 1;

        INSERT INTO dbo.LoteProducto (
            CodigoLote,
            IdOrdenFabricacion,
            IdSalida,
            IdProducto,
            IdOperario,
            InsumosCompletos,
            TemperaturaPeletizado,
            CantidadSacos,
            PesoTotalToneladas,
            FechaElaboracion,
            Estado
        )
        VALUES (
            UPPER(LTRIM(RTRIM(@CodigoLote))),
            @IdOrdenFabricacion,
            @IdSalida,
            @IdProductoLote,
            @IdOperario,
            1,
            @TemperaturaPeletizado,
            @CantidadSacos,
            @PesoTotalToneladas,
            GETDATE(),
            N'COMPLETADO'
        );

        SET @IdLoteProducto = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.ConsumoInsumoLote (
            IdLoteProducto,
            IdDetalleSalida,
            IdLoteMP,
            IdMateriaPrima,
            CantidadConsumidaToneladas
        )
        SELECT
            @IdLoteProducto,
            dsa.IdDetalleSalida,
            dsa.IdLoteMP,
            dsa.IdMateriaPrima,
            dsa.CantidadExtraidaToneladas
        FROM dbo.DetalleSalidaAbastecimiento dsa
        INNER JOIN dbo.SalidaAbastecimiento sa ON dsa.IdSalida = sa.IdSalida
        INNER JOIN dbo.SolicitudMateriaPrima smp ON sa.IdSolicitudMP = smp.IdSolicitudMP
        WHERE smp.IdOrdenFabricacion = @IdOrdenFabricacion
          AND smp.IdFormula = @IdFormulaLote
          AND sa.Estado = N'COMPLETADO'
          AND NOT EXISTS (
              SELECT 1
              FROM dbo.ConsumoInsumoLote cil
              INNER JOIN dbo.LoteProducto lp ON cil.IdLoteProducto = lp.IdLoteProducto
              WHERE cil.IdDetalleSalida = dsa.IdDetalleSalida
                AND lp.Estado <> N'ANULADO'
                AND lp.IdLoteProducto <> @IdLoteProducto
          );

        DECLARE @TotalSacosElaborados INT;
        SELECT @TotalSacosElaborados = ISNULL(SUM(CantidadSacos), 0)
        FROM dbo.LoteProducto
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion
          AND Estado = N'COMPLETADO';

        IF @TotalSacosElaborados >= @SacosOrden
        BEGIN
            UPDATE dbo.OrdenFabricacion
            SET Estado = N'COMPLETADO'
            WHERE IdOrdenFabricacion = @IdOrdenFabricacion;
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_LoteProducto_Anular]
    @IdLoteProducto INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoLP           NVARCHAR(30);
        DECLARE @IdOrdenFabricacion INT;

        SELECT
            @EstadoLP           = Estado,
            @IdOrdenFabricacion = IdOrdenFabricacion
        FROM dbo.LoteProducto WITH (UPDLOCK, HOLDLOCK)
        WHERE IdLoteProducto = @IdLoteProducto;

        IF @EstadoLP IS NULL
            THROW 50199, N'El lote de producto especificado no existe.', 1;

        IF @EstadoLP = N'ANULADO'
            THROW 50200, N'El lote de producto ya se encuentra anulado.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.DetalleNotaTransferencia dnt
            INNER JOIN dbo.NotaTransferencia nt ON dnt.IdNotaTransferencia = nt.IdNotaTransferencia
            WHERE dnt.IdLoteProducto = @IdLoteProducto
              AND nt.Estado <> N'ANULADO'
        )
            THROW 50201, N'No se puede anular el lote de producto porque ya fue incluido en una Nota de Transferencia activa.', 1;

        UPDATE dbo.LoteProducto
        SET Estado = N'ANULADO'
        WHERE IdLoteProducto = @IdLoteProducto;

        UPDATE dbo.OrdenFabricacion
        SET Estado = N'EN_PROCESO'
        WHERE IdOrdenFabricacion = @IdOrdenFabricacion
          AND Estado = N'COMPLETADO';

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_NotaTransferencia_Listar]
AS
BEGIN
    SELECT
        nt.IdNotaTransferencia,
        nt.NumeroNota,
        nt.FechaEmision,
        nt.CantidadTotalSacos,
        nt.EstadoRecepcionAlmacen,
        nt.ObservacionAlmacen,
        nt.FechaRecepcionAlmacen,
        nt.Estado
    FROM dbo.NotaTransferencia nt
    ORDER BY nt.IdNotaTransferencia DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_NotaTransferencia_ListarDetalle]
    @IdNotaTransferencia INT
AS
BEGIN
    SELECT
        dnt.IdDetalleNT,
        dnt.IdNotaTransferencia,
        dnt.IdLoteProducto,
        lp.CodigoLote,
        pb.Codigo AS CodigoProducto,
        pb.Nombre AS NombreProducto,
        dnt.CantidadSacos,
        lp.PesoTotalToneladas,
        lp.TemperaturaPeletizado
    FROM dbo.DetalleNotaTransferencia dnt
    INNER JOIN dbo.LoteProducto lp ON dnt.IdLoteProducto = lp.IdLoteProducto
    INNER JOIN dbo.ProductoBalanceado pb ON lp.IdProducto = pb.IdProducto
    WHERE dnt.IdNotaTransferencia = @IdNotaTransferencia
    ORDER BY dnt.IdDetalleNT ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_NotaTransferencia_Registrar]
    @NumeroNota          NVARCHAR(25) = NULL,
    @Detalles            dbo.TipoDetalleNotaTransferencia READONLY,
    @IdNotaTransferencia INT          = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM @Detalles)
            THROW 50202, N'La nota de transferencia debe agrupar al menos un Lote de Producto terminado.', 1;

        IF EXISTS (SELECT IdLoteProducto FROM @Detalles GROUP BY IdLoteProducto HAVING COUNT(1) > 1)
            THROW 50203, N'No se permiten lotes de producto duplicados en la misma nota de transferencia.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN dbo.LoteProducto lp WITH (UPDLOCK, HOLDLOCK)
                ON d.IdLoteProducto = lp.IdLoteProducto AND lp.Estado = N'COMPLETADO'
            WHERE lp.IdLoteProducto IS NULL
               OR d.CantidadSacos <> lp.CantidadSacos
        )
            THROW 50204, N'Uno o más lotes no existen, están anulados o la cantidad de sacos no coincide con el lote elaborado.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            INNER JOIN dbo.DetalleNotaTransferencia dnt ON d.IdLoteProducto = dnt.IdLoteProducto
            INNER JOIN dbo.NotaTransferencia nt ON dnt.IdNotaTransferencia = nt.IdNotaTransferencia
            WHERE nt.Estado <> N'ANULADO'
        )
            THROW 50205, N'Uno o más lotes seleccionados ya se encuentran registrados en otra Nota de Transferencia activa.', 1;

        IF (
            SELECT COUNT(DISTINCT lp.IdOrdenFabricacion)
            FROM @Detalles d
            INNER JOIN dbo.LoteProducto lp ON d.IdLoteProducto = lp.IdLoteProducto
        ) > 1
            THROW 50206, N'Los lotes agrupados en una Nota de Transferencia deben pertenecer a la misma Orden de Fabricación.', 1;

        DECLARE @IdOrdenFabNT   INT;
        DECLARE @SacosOrdenFab  INT;

        SELECT TOP (1)
            @IdOrdenFabNT  = ofab.IdOrdenFabricacion,
            @SacosOrdenFab = ofab.CantidadTotalSacos
        FROM @Detalles d
        INNER JOIN dbo.LoteProducto lp ON d.IdLoteProducto = lp.IdLoteProducto
        INNER JOIN dbo.OrdenFabricacion ofab ON lp.IdOrdenFabricacion = ofab.IdOrdenFabricacion;

        IF @NumeroNota IS NULL OR LTRIM(RTRIM(@NumeroNota)) = N''
            SET @NumeroNota = N'NT-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_NotaTransferencia AS NVARCHAR(20)), 6);

        DECLARE @CantidadTotalSacos INT;
        SELECT @CantidadTotalSacos = SUM(CantidadSacos) FROM @Detalles;

        IF @SacosOrdenFab IS NOT NULL AND @CantidadTotalSacos <> @SacosOrdenFab
            THROW 50206, N'La Nota de Transferencia debe agrupar la totalidad de sacos requeridos por la Orden de Fabricación para habilitar su posterior internamiento y envío.', 1;

        INSERT INTO dbo.NotaTransferencia (
            NumeroNota,
            FechaEmision,
            CantidadTotalSacos,
            EstadoRecepcionAlmacen,
            ObservacionAlmacen,
            FechaRecepcionAlmacen,
            Estado
        )
        VALUES (
            @NumeroNota,
            GETDATE(),
            @CantidadTotalSacos,
            N'PENDIENTE',
            NULL,
            NULL,
            N'PENDIENTE'
        );

        SET @IdNotaTransferencia = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.DetalleNotaTransferencia (IdNotaTransferencia, IdLoteProducto, CantidadSacos)
        SELECT @IdNotaTransferencia, IdLoteProducto, CantidadSacos
        FROM @Detalles;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_NotaTransferencia_ValidarRecepcion]
    @IdNotaTransferencia INT,
    @Conforme            BIT,
    @ObservacionAlmacen  NVARCHAR(300) = NULL
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoNT NVARCHAR(30);
        SELECT @EstadoNT = Estado
        FROM dbo.NotaTransferencia WITH (UPDLOCK, HOLDLOCK)
        WHERE IdNotaTransferencia = @IdNotaTransferencia;

        IF @EstadoNT IS NULL
            THROW 50207, N'La nota de transferencia especificada no existe.', 1;

        IF @EstadoNT IN (N'ANULADO', N'INTERNADO')
            THROW 50208, N'No se puede modificar la validación de recepción de una nota anulada o ya internada.', 1;

        IF @Conforme = 0 AND (@ObservacionAlmacen IS NULL OR LTRIM(RTRIM(@ObservacionAlmacen)) = N'')
            THROW 50209, N'Al registrar disconformidad en recepción debe consignar obligatoriamente la observación de Almacén.', 1;

        IF @Conforme = 1
        BEGIN
            UPDATE dbo.NotaTransferencia
            SET EstadoRecepcionAlmacen = N'CONFORME',
                ObservacionAlmacen     = @ObservacionAlmacen,
                FechaRecepcionAlmacen  = GETDATE(),
                Estado                 = N'CONFIRMADO'
            WHERE IdNotaTransferencia = @IdNotaTransferencia;
        END
        ELSE
        BEGIN
            UPDATE dbo.NotaTransferencia
            SET EstadoRecepcionAlmacen = N'DISCONFORME',
                ObservacionAlmacen     = LTRIM(RTRIM(@ObservacionAlmacen)),
                FechaRecepcionAlmacen  = GETDATE(),
                Estado                 = N'OBSERVADO'
            WHERE IdNotaTransferencia = @IdNotaTransferencia;
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_NotaTransferencia_Anular]
    @IdNotaTransferencia INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @EstadoNT NVARCHAR(30);
        SELECT @EstadoNT = Estado
        FROM dbo.NotaTransferencia WITH (UPDLOCK, HOLDLOCK)
        WHERE IdNotaTransferencia = @IdNotaTransferencia;

        IF @EstadoNT IS NULL
            THROW 50210, N'La nota de transferencia especificada no existe.', 1;

        IF @EstadoNT = N'ANULADO'
            THROW 50211, N'La nota de transferencia ya se encuentra anulada.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.ConstanciaInternamiento
            WHERE IdNotaTransferencia = @IdNotaTransferencia
              AND Estado <> N'ANULADO'
        )
            THROW 50212, N'No se puede anular la nota de transferencia porque Almacén ya emitió su Constancia de Internamiento.', 1;

        UPDATE dbo.NotaTransferencia
        SET Estado = N'ANULADO'
        WHERE IdNotaTransferencia = @IdNotaTransferencia;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO
