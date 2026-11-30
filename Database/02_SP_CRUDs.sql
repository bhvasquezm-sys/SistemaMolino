USE [BD_MolinoBalanceados]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Proveedor_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Proveedor_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Proveedor_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Proveedor_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Proveedor_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Proveedor_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Proveedor_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Proveedor_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Proveedor_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Proveedor_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormaPago_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormaPago_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormaPago_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormaPago_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormaPago_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormaPago_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormaPago_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormaPago_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormaPago_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormaPago_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_MateriaPrima_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_MateriaPrima_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_MateriaPrima_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_MateriaPrima_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_MateriaPrima_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_MateriaPrima_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_MateriaPrima_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_MateriaPrima_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_MateriaPrima_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_MateriaPrima_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Silo_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Silo_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Silo_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Silo_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Silo_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Silo_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Silo_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Silo_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Silo_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Silo_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UbicacionAlmacen_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UbicacionAlmacen_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UbicacionAlmacen_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UbicacionAlmacen_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UbicacionAlmacen_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UbicacionAlmacen_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UbicacionAlmacen_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UbicacionAlmacen_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UbicacionAlmacen_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UbicacionAlmacen_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Cliente_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Cliente_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Cliente_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Cliente_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Cliente_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Cliente_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Cliente_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Cliente_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Cliente_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Cliente_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ProductoBalanceado_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ProductoBalanceado_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ProductoBalanceado_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ProductoBalanceado_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ProductoBalanceado_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ProductoBalanceado_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ProductoBalanceado_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ProductoBalanceado_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_ProductoBalanceado_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_ProductoBalanceado_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Transportista_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Transportista_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Transportista_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Transportista_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Transportista_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Transportista_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Transportista_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Transportista_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_Transportista_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_Transportista_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UnidadVehicular_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UnidadVehicular_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UnidadVehicular_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UnidadVehicular_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UnidadVehicular_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UnidadVehicular_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UnidadVehicular_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UnidadVehicular_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_UnidadVehicular_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_UnidadVehicular_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormulaNutricional_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormulaNutricional_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormulaNutricional_ListarDetalle]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormulaNutricional_ListarDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormulaNutricional_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormulaNutricional_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormulaNutricional_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormulaNutricional_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormulaNutricional_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormulaNutricional_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_FormulaNutricional_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_FormulaNutricional_Inhabilitar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OperarioProduccion_Listar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OperarioProduccion_Listar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OperarioProduccion_Buscar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OperarioProduccion_Buscar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OperarioProduccion_Insertar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OperarioProduccion_Insertar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OperarioProduccion_Actualizar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OperarioProduccion_Actualizar]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[sp_OperarioProduccion_Inhabilitar]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[sp_OperarioProduccion_Inhabilitar]
GO

CREATE PROCEDURE [dbo].[sp_Proveedor_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdProveedor,
        Ruc,
        RazonSocial,
        Direccion,
        Telefono,
        Correo,
        FechaRegistro,
        Estado
    FROM dbo.Proveedor
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY IdProveedor DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Proveedor_Buscar]
    @Texto            NVARCHAR(150) = NULL,
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdProveedor,
        Ruc,
        RazonSocial,
        Direccion,
        Telefono,
        Correo,
        FechaRegistro,
        Estado
    FROM dbo.Proveedor
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Ruc LIKE N'%' + @Texto + N'%'
          OR RazonSocial LIKE N'%' + @Texto + N'%'
          OR Direccion LIKE N'%' + @Texto + N'%'
      )
    ORDER BY IdProveedor DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Proveedor_Insertar]
    @Ruc         NVARCHAR(11),
    @RazonSocial NVARCHAR(150),
    @Direccion   NVARCHAR(200),
    @Telefono    NVARCHAR(20)  = NULL,
    @Correo      NVARCHAR(100) = NULL,
    @IdProveedor INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.Proveedor WHERE Ruc = @Ruc)
            THROW 50001, N'Ya existe un proveedor registrado con el mismo RUC.', 1;

        INSERT INTO dbo.Proveedor (Ruc, RazonSocial, Direccion, Telefono, Correo, Estado)
        VALUES (LTRIM(RTRIM(@Ruc)), LTRIM(RTRIM(@RazonSocial)), LTRIM(RTRIM(@Direccion)), @Telefono, @Correo, 1);

        SET @IdProveedor = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Proveedor_Actualizar]
    @IdProveedor INT,
    @Ruc         NVARCHAR(11),
    @RazonSocial NVARCHAR(150),
    @Direccion   NVARCHAR(200),
    @Telefono    NVARCHAR(20)  = NULL,
    @Correo      NVARCHAR(100) = NULL,
    @Estado      BIT           = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Proveedor WHERE IdProveedor = @IdProveedor)
            THROW 50002, N'El proveedor especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Proveedor WHERE Ruc = @Ruc AND IdProveedor <> @IdProveedor)
            THROW 50003, N'El RUC ingresado ya pertenece a otro proveedor.', 1;

        UPDATE dbo.Proveedor
        SET Ruc         = LTRIM(RTRIM(@Ruc)),
            RazonSocial = LTRIM(RTRIM(@RazonSocial)),
            Direccion   = LTRIM(RTRIM(@Direccion)),
            Telefono    = @Telefono,
            Correo      = @Correo,
            Estado      = @Estado
        WHERE IdProveedor = @IdProveedor;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Proveedor_Inhabilitar]
    @IdProveedor INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Proveedor WHERE IdProveedor = @IdProveedor)
            THROW 50004, N'El proveedor especificado no existe.', 1;

        UPDATE dbo.Proveedor
        SET Estado = 0
        WHERE IdProveedor = @IdProveedor;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_FormaPago_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdFormaPago,
        Codigo,
        Descripcion,
        DiasCredito,
        FechaRegistro,
        Estado
    FROM dbo.FormaPago
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY DiasCredito ASC, IdFormaPago ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_FormaPago_Buscar]
    @Texto            NVARCHAR(100) = NULL,
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdFormaPago,
        Codigo,
        Descripcion,
        DiasCredito,
        FechaRegistro,
        Estado
    FROM dbo.FormaPago
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Codigo LIKE N'%' + @Texto + N'%'
          OR Descripcion LIKE N'%' + @Texto + N'%'
      )
    ORDER BY DiasCredito ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_FormaPago_Insertar]
    @Codigo      NVARCHAR(20),
    @Descripcion NVARCHAR(100),
    @DiasCredito INT,
    @IdFormaPago INT = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.FormaPago WHERE Codigo = @Codigo)
            THROW 50005, N'Ya existe una forma de pago con el mismo código.', 1;

        INSERT INTO dbo.FormaPago (Codigo, Descripcion, DiasCredito, Estado)
        VALUES (UPPER(LTRIM(RTRIM(@Codigo))), LTRIM(RTRIM(@Descripcion)), @DiasCredito, 1);

        SET @IdFormaPago = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_FormaPago_Actualizar]
    @IdFormaPago INT,
    @Codigo      NVARCHAR(20),
    @Descripcion NVARCHAR(100),
    @DiasCredito INT,
    @Estado      BIT = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.FormaPago WHERE IdFormaPago = @IdFormaPago)
            THROW 50006, N'La forma de pago especificada no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.FormaPago WHERE Codigo = @Codigo AND IdFormaPago <> @IdFormaPago)
            THROW 50007, N'El código ingresado ya pertenece a otra forma de pago.', 1;

        UPDATE dbo.FormaPago
        SET Codigo      = UPPER(LTRIM(RTRIM(@Codigo))),
            Descripcion = LTRIM(RTRIM(@Descripcion)),
            DiasCredito = @DiasCredito,
            Estado      = @Estado
        WHERE IdFormaPago = @IdFormaPago;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_FormaPago_Inhabilitar]
    @IdFormaPago INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.FormaPago WHERE IdFormaPago = @IdFormaPago)
            THROW 50008, N'La forma de pago especificada no existe.', 1;

        UPDATE dbo.FormaPago
        SET Estado = 0
        WHERE IdFormaPago = @IdFormaPago;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_MateriaPrima_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdMateriaPrima,
        Codigo,
        Nombre,
        UnidadMedida,
        StockMinimo,
        StockActual,
        CAST(CASE WHEN StockActual < StockMinimo THEN 1 ELSE 0 END AS BIT) AS RequiereReposicion,
        FechaRegistro,
        Estado
    FROM dbo.MateriaPrima
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY IdMateriaPrima ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_MateriaPrima_Buscar]
    @Texto            NVARCHAR(100) = NULL,
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdMateriaPrima,
        Codigo,
        Nombre,
        UnidadMedida,
        StockMinimo,
        StockActual,
        CAST(CASE WHEN StockActual < StockMinimo THEN 1 ELSE 0 END AS BIT) AS RequiereReposicion,
        FechaRegistro,
        Estado
    FROM dbo.MateriaPrima
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Codigo LIKE N'%' + @Texto + N'%'
          OR Nombre LIKE N'%' + @Texto + N'%'
      )
    ORDER BY IdMateriaPrima ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_MateriaPrima_Insertar]
    @Codigo         NVARCHAR(20),
    @Nombre         NVARCHAR(100),
    @UnidadMedida   NVARCHAR(20)  = N'TONELADA',
    @StockMinimo    DECIMAL(12,2),
    @IdMateriaPrima INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE Codigo = @Codigo)
            THROW 50009, N'Ya existe una materia prima con el mismo código.', 1;

        IF EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE Nombre = @Nombre)
            THROW 50010, N'Ya existe una materia prima con el mismo nombre.', 1;

        INSERT INTO dbo.MateriaPrima (Codigo, Nombre, UnidadMedida, StockMinimo, StockActual, Estado)
        VALUES (UPPER(LTRIM(RTRIM(@Codigo))), LTRIM(RTRIM(@Nombre)), UPPER(LTRIM(RTRIM(@UnidadMedida))), @StockMinimo, 0.00, 1);

        SET @IdMateriaPrima = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_MateriaPrima_Actualizar]
    @IdMateriaPrima INT,
    @Codigo         NVARCHAR(20),
    @Nombre         NVARCHAR(100),
    @UnidadMedida   NVARCHAR(20),
    @StockMinimo    DECIMAL(12,2),
    @Estado         BIT = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE IdMateriaPrima = @IdMateriaPrima)
            THROW 50011, N'La materia prima especificada no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE Codigo = @Codigo AND IdMateriaPrima <> @IdMateriaPrima)
            THROW 50012, N'El código ingresado ya pertenece a otra materia prima.', 1;

        IF EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE Nombre = @Nombre AND IdMateriaPrima <> @IdMateriaPrima)
            THROW 50013, N'El nombre ingresado ya pertenece a otra materia prima.', 1;

        IF @Estado = 0 AND EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE IdMateriaPrima = @IdMateriaPrima AND StockActual > 0.00)
            THROW 50014, N'No se puede inhabilitar una materia prima que aún posee stock disponible en silos.', 1;

        IF @Estado = 0 AND EXISTS (
            SELECT 1
            FROM dbo.FormulaDetalle fd
            INNER JOIN dbo.FormulaNutricional fn ON fd.IdFormula = fn.IdFormula
            WHERE fd.IdMateriaPrima = @IdMateriaPrima AND fd.Estado = 1 AND fn.Estado = 1
        )
            THROW 50017, N'No se puede inhabilitar una materia prima utilizada en una fórmula nutricional activa.', 1;

        UPDATE dbo.MateriaPrima
        SET Codigo       = UPPER(LTRIM(RTRIM(@Codigo))),
            Nombre       = LTRIM(RTRIM(@Nombre)),
            UnidadMedida = UPPER(LTRIM(RTRIM(@UnidadMedida))),
            StockMinimo  = @StockMinimo,
            Estado       = @Estado
        WHERE IdMateriaPrima = @IdMateriaPrima;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_MateriaPrima_Inhabilitar]
    @IdMateriaPrima INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE IdMateriaPrima = @IdMateriaPrima)
            THROW 50015, N'La materia prima especificada no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.MateriaPrima WHERE IdMateriaPrima = @IdMateriaPrima AND StockActual > 0.00)
            THROW 50016, N'No se puede inhabilitar una materia prima que aún posee stock actual mayor a cero.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.FormulaDetalle fd
            INNER JOIN dbo.FormulaNutricional fn ON fd.IdFormula = fn.IdFormula
            WHERE fd.IdMateriaPrima = @IdMateriaPrima AND fd.Estado = 1 AND fn.Estado = 1
        )
            THROW 50017, N'No se puede inhabilitar una materia prima utilizada en una fórmula nutricional activa.', 1;

        UPDATE dbo.MateriaPrima
        SET Estado = 0
        WHERE IdMateriaPrima = @IdMateriaPrima;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Silo_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdSilo,
        Codigo,
        Nombre,
        CapacidadToneladas,
        StockActualToneladas,
        (CapacidadToneladas - StockActualToneladas) AS CapacidadDisponibleToneladas,
        EstadoOperativo,
        FechaRegistro,
        Estado
    FROM dbo.Silo
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY Codigo ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_Silo_Buscar]
    @Texto            NVARCHAR(100) = NULL,
    @EstadoOperativo  NVARCHAR(30)  = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        IdSilo,
        Codigo,
        Nombre,
        CapacidadToneladas,
        StockActualToneladas,
        (CapacidadToneladas - StockActualToneladas) AS CapacidadDisponibleToneladas,
        EstadoOperativo,
        FechaRegistro,
        Estado
    FROM dbo.Silo
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (@EstadoOperativo IS NULL OR @EstadoOperativo = N'' OR EstadoOperativo = @EstadoOperativo)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Codigo LIKE N'%' + @Texto + N'%'
          OR Nombre LIKE N'%' + @Texto + N'%'
      )
    ORDER BY Codigo ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_Silo_Insertar]
    @Codigo             NVARCHAR(20),
    @Nombre             NVARCHAR(100),
    @CapacidadToneladas DECIMAL(12,2),
    @EstadoOperativo    NVARCHAR(30) = N'OPERATIVO',
    @IdSilo             INT          = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.Silo WHERE Codigo = @Codigo)
            THROW 50018, N'Ya existe un silo registrado con el mismo código.', 1;

        INSERT INTO dbo.Silo (Codigo, Nombre, CapacidadToneladas, StockActualToneladas, EstadoOperativo, Estado)
        VALUES (UPPER(LTRIM(RTRIM(@Codigo))), LTRIM(RTRIM(@Nombre)), @CapacidadToneladas, 0.00, UPPER(LTRIM(RTRIM(@EstadoOperativo))), 1);

        SET @IdSilo = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Silo_Actualizar]
    @IdSilo             INT,
    @Codigo             NVARCHAR(20),
    @Nombre             NVARCHAR(100),
    @CapacidadToneladas DECIMAL(12,2),
    @EstadoOperativo    NVARCHAR(30),
    @Estado             BIT = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Silo WHERE IdSilo = @IdSilo)
            THROW 50019, N'El silo especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Silo WHERE Codigo = @Codigo AND IdSilo <> @IdSilo)
            THROW 50020, N'El código ingresado ya pertenece a otro silo.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Silo WHERE IdSilo = @IdSilo AND @CapacidadToneladas < StockActualToneladas)
            THROW 50021, N'La nueva capacidad máxima no puede ser inferior al stock actual almacenado en el silo.', 1;

        IF @Estado = 0 AND EXISTS (SELECT 1 FROM dbo.Silo WHERE IdSilo = @IdSilo AND StockActualToneladas > 0.00)
            THROW 50022, N'No se puede inhabilitar un silo que contiene grano almacenado.', 1;

        UPDATE dbo.Silo
        SET Codigo             = UPPER(LTRIM(RTRIM(@Codigo))),
            Nombre             = LTRIM(RTRIM(@Nombre)),
            CapacidadToneladas = @CapacidadToneladas,
            EstadoOperativo    = UPPER(LTRIM(RTRIM(@EstadoOperativo))),
            Estado             = @Estado
        WHERE IdSilo = @IdSilo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Silo_Inhabilitar]
    @IdSilo INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Silo WHERE IdSilo = @IdSilo)
            THROW 50023, N'El silo especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Silo WHERE IdSilo = @IdSilo AND StockActualToneladas > 0.00)
            THROW 50024, N'No se puede inhabilitar un silo que aún posee stock almacenado.', 1;

        UPDATE dbo.Silo
        SET Estado = 0
        WHERE IdSilo = @IdSilo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_UbicacionAlmacen_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdUbicacion,
        Codigo,
        Zona,
        Pasillo,
        CapacidadSacos,
        SacosOcupados,
        (CapacidadSacos - SacosOcupados) AS SacosDisponibles,
        FechaRegistro,
        Estado
    FROM dbo.UbicacionAlmacen
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY Codigo ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_UbicacionAlmacen_Buscar]
    @Texto            NVARCHAR(100) = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        IdUbicacion,
        Codigo,
        Zona,
        Pasillo,
        CapacidadSacos,
        SacosOcupados,
        (CapacidadSacos - SacosOcupados) AS SacosDisponibles,
        FechaRegistro,
        Estado
    FROM dbo.UbicacionAlmacen
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Codigo LIKE N'%' + @Texto + N'%'
          OR Zona LIKE N'%' + @Texto + N'%'
          OR Pasillo LIKE N'%' + @Texto + N'%'
      )
    ORDER BY Codigo ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_UbicacionAlmacen_Insertar]
    @Codigo         NVARCHAR(20),
    @Zona           NVARCHAR(50),
    @Pasillo        NVARCHAR(30),
    @CapacidadSacos INT,
    @IdUbicacion    INT = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE Codigo = @Codigo)
            THROW 50025, N'Ya existe una ubicación de almacén con el mismo código.', 1;

        IF EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE Zona = @Zona AND Pasillo = @Pasillo)
            THROW 50026, N'Ya existe una ubicación registrada para la misma combinación de Zona y Pasillo.', 1;

        INSERT INTO dbo.UbicacionAlmacen (Codigo, Zona, Pasillo, CapacidadSacos, SacosOcupados, Estado)
        VALUES (UPPER(LTRIM(RTRIM(@Codigo))), UPPER(LTRIM(RTRIM(@Zona))), UPPER(LTRIM(RTRIM(@Pasillo))), @CapacidadSacos, 0, 1);

        SET @IdUbicacion = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_UbicacionAlmacen_Actualizar]
    @IdUbicacion    INT,
    @Codigo         NVARCHAR(20),
    @Zona           NVARCHAR(50),
    @Pasillo        NVARCHAR(30),
    @CapacidadSacos INT,
    @Estado         BIT = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE IdUbicacion = @IdUbicacion)
            THROW 50027, N'La ubicación de almacén especificada no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE Codigo = @Codigo AND IdUbicacion <> @IdUbicacion)
            THROW 50028, N'El código ingresado ya pertenece a otra ubicación.', 1;

        IF EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE Zona = @Zona AND Pasillo = @Pasillo AND IdUbicacion <> @IdUbicacion)
            THROW 50029, N'La combinación de Zona y Pasillo ya pertenece a otra ubicación.', 1;

        IF EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE IdUbicacion = @IdUbicacion AND @CapacidadSacos < SacosOcupados)
            THROW 50030, N'La capacidad en sacos no puede ser menor a los sacos actualmente ocupados.', 1;

        IF @Estado = 0 AND EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE IdUbicacion = @IdUbicacion AND SacosOcupados > 0)
            THROW 50031, N'No se puede inhabilitar una ubicación con sacos actualmente internados.', 1;

        UPDATE dbo.UbicacionAlmacen
        SET Codigo         = UPPER(LTRIM(RTRIM(@Codigo))),
            Zona           = UPPER(LTRIM(RTRIM(@Zona))),
            Pasillo        = UPPER(LTRIM(RTRIM(@Pasillo))),
            CapacidadSacos = @CapacidadSacos,
            Estado         = @Estado
        WHERE IdUbicacion = @IdUbicacion;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_UbicacionAlmacen_Inhabilitar]
    @IdUbicacion INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE IdUbicacion = @IdUbicacion)
            THROW 50032, N'La ubicación de almacén especificada no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.UbicacionAlmacen WHERE IdUbicacion = @IdUbicacion AND SacosOcupados > 0)
            THROW 50033, N'No se puede inhabilitar una ubicación que contiene sacos ocupados.', 1;

        UPDATE dbo.UbicacionAlmacen
        SET Estado = 0
        WHERE IdUbicacion = @IdUbicacion;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Cliente_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdCliente,
        TipoDocumento,
        NumeroDocumento,
        RazonSocial,
        DireccionEntrega,
        Telefono,
        Correo,
        FechaRegistro,
        Estado
    FROM dbo.Cliente
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY IdCliente DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Cliente_Buscar]
    @Texto            NVARCHAR(150) = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        IdCliente,
        TipoDocumento,
        NumeroDocumento,
        RazonSocial,
        DireccionEntrega,
        Telefono,
        Correo,
        FechaRegistro,
        Estado
    FROM dbo.Cliente
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR NumeroDocumento LIKE N'%' + @Texto + N'%'
          OR RazonSocial LIKE N'%' + @Texto + N'%'
          OR DireccionEntrega LIKE N'%' + @Texto + N'%'
      )
    ORDER BY IdCliente DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Cliente_Insertar]
    @TipoDocumento    NVARCHAR(10)  = N'RUC',
    @NumeroDocumento  NVARCHAR(11),
    @RazonSocial      NVARCHAR(150),
    @DireccionEntrega NVARCHAR(200),
    @Telefono         NVARCHAR(20)  = NULL,
    @Correo           NVARCHAR(100) = NULL,
    @IdCliente        INT           = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.Cliente WHERE NumeroDocumento = @NumeroDocumento)
            THROW 50034, N'Ya existe un cliente registrado con el mismo número de documento (RUC/DNI).', 1;

        INSERT INTO dbo.Cliente (TipoDocumento, NumeroDocumento, RazonSocial, DireccionEntrega, Telefono, Correo, Estado)
        VALUES (UPPER(LTRIM(RTRIM(@TipoDocumento))), LTRIM(RTRIM(@NumeroDocumento)), LTRIM(RTRIM(@RazonSocial)), LTRIM(RTRIM(@DireccionEntrega)), @Telefono, @Correo, 1);

        SET @IdCliente = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Cliente_Actualizar]
    @IdCliente        INT,
    @TipoDocumento    NVARCHAR(10),
    @NumeroDocumento  NVARCHAR(11),
    @RazonSocial      NVARCHAR(150),
    @DireccionEntrega NVARCHAR(200),
    @Telefono         NVARCHAR(20)  = NULL,
    @Correo           NVARCHAR(100) = NULL,
    @Estado           BIT           = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE IdCliente = @IdCliente)
            THROW 50035, N'El cliente especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Cliente WHERE NumeroDocumento = @NumeroDocumento AND IdCliente <> @IdCliente)
            THROW 50036, N'El número de documento ya pertenece a otro cliente.', 1;

        UPDATE dbo.Cliente
        SET TipoDocumento    = UPPER(LTRIM(RTRIM(@TipoDocumento))),
            NumeroDocumento  = LTRIM(RTRIM(@NumeroDocumento)),
            RazonSocial      = LTRIM(RTRIM(@RazonSocial)),
            DireccionEntrega = LTRIM(RTRIM(@DireccionEntrega)),
            Telefono         = @Telefono,
            Correo           = @Correo,
            Estado           = @Estado
        WHERE IdCliente = @IdCliente;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Cliente_Inhabilitar]
    @IdCliente INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE IdCliente = @IdCliente)
            THROW 50037, N'El cliente especificado no existe.', 1;

        UPDATE dbo.Cliente
        SET Estado = 0
        WHERE IdCliente = @IdCliente;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_ProductoBalanceado_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdProducto,
        Codigo,
        Nombre,
        EtapaNutricional,
        PesoSacoKg,
        PrecioPorTonelada,
        CAST(ROUND((PrecioPorTonelada * PesoSacoKg) / 1000.00, 2) AS DECIMAL(12,2)) AS PrecioPorSacoReferencial,
        StockSacos,
        CAST(ROUND((StockSacos * PesoSacoKg) / 1000.00, 2) AS DECIMAL(12,2)) AS StockToneladasEquivalente,
        FechaRegistro,
        Estado
    FROM dbo.ProductoBalanceado
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY IdProducto ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_ProductoBalanceado_Buscar]
    @Texto            NVARCHAR(120) = NULL,
    @EtapaNutricional NVARCHAR(40)  = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        IdProducto,
        Codigo,
        Nombre,
        EtapaNutricional,
        PesoSacoKg,
        PrecioPorTonelada,
        CAST(ROUND((PrecioPorTonelada * PesoSacoKg) / 1000.00, 2) AS DECIMAL(12,2)) AS PrecioPorSacoReferencial,
        StockSacos,
        CAST(ROUND((StockSacos * PesoSacoKg) / 1000.00, 2) AS DECIMAL(12,2)) AS StockToneladasEquivalente,
        FechaRegistro,
        Estado
    FROM dbo.ProductoBalanceado
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (@EtapaNutricional IS NULL OR @EtapaNutricional = N'' OR EtapaNutricional = @EtapaNutricional)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Codigo LIKE N'%' + @Texto + N'%'
          OR Nombre LIKE N'%' + @Texto + N'%'
      )
    ORDER BY IdProducto ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_ProductoBalanceado_Insertar]
    @Codigo            NVARCHAR(20),
    @Nombre            NVARCHAR(120),
    @EtapaNutricional  NVARCHAR(40),
    @PesoSacoKg        INT = 50,
    @PrecioPorTonelada DECIMAL(12,2),
    @IdProducto        INT = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE Codigo = @Codigo)
            THROW 50038, N'Ya existe un producto balanceado con el mismo código.', 1;

        IF EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE Nombre = @Nombre)
            THROW 50039, N'Ya existe un producto balanceado con el mismo nombre.', 1;

        INSERT INTO dbo.ProductoBalanceado (Codigo, Nombre, EtapaNutricional, PesoSacoKg, PrecioPorTonelada, StockSacos, Estado)
        VALUES (UPPER(LTRIM(RTRIM(@Codigo))), LTRIM(RTRIM(@Nombre)), UPPER(LTRIM(RTRIM(@EtapaNutricional))), @PesoSacoKg, @PrecioPorTonelada, 0, 1);

        SET @IdProducto = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_ProductoBalanceado_Actualizar]
    @IdProducto        INT,
    @Codigo            NVARCHAR(20),
    @Nombre            NVARCHAR(120),
    @EtapaNutricional  NVARCHAR(40),
    @PesoSacoKg        INT,
    @PrecioPorTonelada DECIMAL(12,2),
    @Estado            BIT = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE IdProducto = @IdProducto)
            THROW 50040, N'El producto balanceado especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE Codigo = @Codigo AND IdProducto <> @IdProducto)
            THROW 50041, N'El código ingresado ya pertenece a otro producto balanceado.', 1;

        IF EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE Nombre = @Nombre AND IdProducto <> @IdProducto)
            THROW 50042, N'El nombre ingresado ya pertenece a otro producto balanceado.', 1;

        IF @Estado = 0 AND EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE IdProducto = @IdProducto AND StockSacos > 0)
            THROW 50043, N'No se puede inhabilitar un producto balanceado que posee sacos en stock.', 1;

        UPDATE dbo.ProductoBalanceado
        SET Codigo            = UPPER(LTRIM(RTRIM(@Codigo))),
            Nombre            = LTRIM(RTRIM(@Nombre)),
            EtapaNutricional  = UPPER(LTRIM(RTRIM(@EtapaNutricional))),
            PesoSacoKg        = @PesoSacoKg,
            PrecioPorTonelada = @PrecioPorTonelada,
            Estado            = @Estado
        WHERE IdProducto = @IdProducto;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_ProductoBalanceado_Inhabilitar]
    @IdProducto INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE IdProducto = @IdProducto)
            THROW 50044, N'El producto balanceado especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE IdProducto = @IdProducto AND StockSacos > 0)
            THROW 50045, N'No se puede inhabilitar un producto balanceado con stock disponible en almacén.', 1;

        UPDATE dbo.ProductoBalanceado
        SET Estado = 0
        WHERE IdProducto = @IdProducto;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Transportista_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdTransportista,
        Ruc,
        RazonSocial,
        LicenciaConducir,
        Telefono,
        FechaRegistro,
        Estado
    FROM dbo.Transportista
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY IdTransportista DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Transportista_Buscar]
    @Texto            NVARCHAR(150) = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        IdTransportista,
        Ruc,
        RazonSocial,
        LicenciaConducir,
        Telefono,
        FechaRegistro,
        Estado
    FROM dbo.Transportista
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Ruc LIKE N'%' + @Texto + N'%'
          OR RazonSocial LIKE N'%' + @Texto + N'%'
          OR LicenciaConducir LIKE N'%' + @Texto + N'%'
      )
    ORDER BY IdTransportista DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_Transportista_Insertar]
    @Ruc              NVARCHAR(11),
    @RazonSocial      NVARCHAR(150),
    @LicenciaConducir NVARCHAR(30),
    @Telefono         NVARCHAR(20) = NULL,
    @IdTransportista  INT          = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.Transportista WHERE Ruc = @Ruc)
            THROW 50046, N'Ya existe un transportista registrado con el mismo RUC.', 1;

        INSERT INTO dbo.Transportista (Ruc, RazonSocial, LicenciaConducir, Telefono, Estado)
        VALUES (LTRIM(RTRIM(@Ruc)), LTRIM(RTRIM(@RazonSocial)), UPPER(LTRIM(RTRIM(@LicenciaConducir))), @Telefono, 1);

        SET @IdTransportista = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Transportista_Actualizar]
    @IdTransportista  INT,
    @Ruc              NVARCHAR(11),
    @RazonSocial      NVARCHAR(150),
    @LicenciaConducir NVARCHAR(30),
    @Telefono         NVARCHAR(20) = NULL,
    @Estado           BIT          = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Transportista WHERE IdTransportista = @IdTransportista)
            THROW 50047, N'El transportista especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Transportista WHERE Ruc = @Ruc AND IdTransportista <> @IdTransportista)
            THROW 50048, N'El RUC ingresado ya pertenece a otro transportista.', 1;

        UPDATE dbo.Transportista
        SET Ruc              = LTRIM(RTRIM(@Ruc)),
            RazonSocial      = LTRIM(RTRIM(@RazonSocial)),
            LicenciaConducir = UPPER(LTRIM(RTRIM(@LicenciaConducir))),
            Telefono         = @Telefono,
            Estado           = @Estado
        WHERE IdTransportista = @IdTransportista;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_Transportista_Inhabilitar]
    @IdTransportista INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Transportista WHERE IdTransportista = @IdTransportista)
            THROW 50049, N'El transportista especificado no existe.', 1;

        UPDATE dbo.Transportista
        SET Estado = 0
        WHERE IdTransportista = @IdTransportista;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_UnidadVehicular_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        uv.IdUnidadVehicular,
        uv.IdTransportista,
        t.Ruc AS RucTransportista,
        t.RazonSocial AS RazonSocialTransportista,
        uv.Placa,
        uv.Marca,
        uv.CapacidadToneladas,
        uv.FechaRegistro,
        uv.Estado
    FROM dbo.UnidadVehicular uv
    INNER JOIN dbo.Transportista t ON uv.IdTransportista = t.IdTransportista
    WHERE (@IncluirInactivos = 1 OR uv.Estado = 1)
    ORDER BY uv.IdUnidadVehicular DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_UnidadVehicular_Buscar]
    @Texto            NVARCHAR(100) = NULL,
    @IdTransportista  INT           = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        uv.IdUnidadVehicular,
        uv.IdTransportista,
        t.Ruc AS RucTransportista,
        t.RazonSocial AS RazonSocialTransportista,
        uv.Placa,
        uv.Marca,
        uv.CapacidadToneladas,
        uv.FechaRegistro,
        uv.Estado
    FROM dbo.UnidadVehicular uv
    INNER JOIN dbo.Transportista t ON uv.IdTransportista = t.IdTransportista
    WHERE (@IncluirInactivos = 1 OR uv.Estado = 1)
      AND (@IdTransportista IS NULL OR @IdTransportista = 0 OR uv.IdTransportista = @IdTransportista)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR uv.Placa LIKE N'%' + @Texto + N'%'
          OR uv.Marca LIKE N'%' + @Texto + N'%'
          OR t.RazonSocial LIKE N'%' + @Texto + N'%'
      )
    ORDER BY uv.IdUnidadVehicular DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_UnidadVehicular_Insertar]
    @IdTransportista    INT,
    @Placa              NVARCHAR(15),
    @Marca              NVARCHAR(60),
    @CapacidadToneladas DECIMAL(12,2),
    @IdUnidadVehicular  INT = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Transportista WHERE IdTransportista = @IdTransportista AND Estado = 1)
            THROW 50050, N'El transportista asignado no existe o se encuentra inhabilitado.', 1;

        IF EXISTS (SELECT 1 FROM dbo.UnidadVehicular WHERE Placa = @Placa)
            THROW 50051, N'Ya existe una unidad vehicular registrada con la misma placa.', 1;

        INSERT INTO dbo.UnidadVehicular (IdTransportista, Placa, Marca, CapacidadToneladas, Estado)
        VALUES (@IdTransportista, UPPER(LTRIM(RTRIM(@Placa))), LTRIM(RTRIM(@Marca)), @CapacidadToneladas, 1);

        SET @IdUnidadVehicular = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_UnidadVehicular_Actualizar]
    @IdUnidadVehicular  INT,
    @IdTransportista    INT,
    @Placa              NVARCHAR(15),
    @Marca              NVARCHAR(60),
    @CapacidadToneladas DECIMAL(12,2),
    @Estado             BIT = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.UnidadVehicular WHERE IdUnidadVehicular = @IdUnidadVehicular)
            THROW 50052, N'La unidad vehicular especificada no existe.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Transportista WHERE IdTransportista = @IdTransportista AND Estado = 1)
            THROW 50053, N'El transportista asignado no existe o se encuentra inhabilitado.', 1;

        IF EXISTS (SELECT 1 FROM dbo.UnidadVehicular WHERE Placa = @Placa AND IdUnidadVehicular <> @IdUnidadVehicular)
            THROW 50054, N'La placa ingresada ya pertenece a otra unidad vehicular.', 1;

        UPDATE dbo.UnidadVehicular
        SET IdTransportista    = @IdTransportista,
            Placa              = UPPER(LTRIM(RTRIM(@Placa))),
            Marca              = LTRIM(RTRIM(@Marca)),
            CapacidadToneladas = @CapacidadToneladas,
            Estado             = @Estado
        WHERE IdUnidadVehicular = @IdUnidadVehicular;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_UnidadVehicular_Inhabilitar]
    @IdUnidadVehicular INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.UnidadVehicular WHERE IdUnidadVehicular = @IdUnidadVehicular)
            THROW 50055, N'La unidad vehicular especificada no existe.', 1;

        UPDATE dbo.UnidadVehicular
        SET Estado = 0
        WHERE IdUnidadVehicular = @IdUnidadVehicular;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_FormulaNutricional_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        fn.IdFormula,
        fn.Codigo,
        fn.Nombre,
        fn.IdProducto,
        pb.Codigo AS CodigoProducto,
        pb.Nombre AS NombreProducto,
        pb.EtapaNutricional,
        fn.Observacion,
        ISNULL((
            SELECT SUM(fd.Porcentaje)
            FROM dbo.FormulaDetalle fd
            WHERE fd.IdFormula = fn.IdFormula AND fd.Estado = 1
        ), 0.00) AS SumaPorcentaje,
        fn.FechaRegistro,
        fn.Estado
    FROM dbo.FormulaNutricional fn
    INNER JOIN dbo.ProductoBalanceado pb ON fn.IdProducto = pb.IdProducto
    WHERE (@IncluirInactivos = 1 OR fn.Estado = 1)
    ORDER BY fn.IdFormula DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_FormulaNutricional_ListarDetalle]
    @IdFormula INT
AS
BEGIN
    SELECT
        fd.IdFormulaDetalle,
        fd.IdFormula,
        fd.IdMateriaPrima,
        mp.Codigo AS CodigoMateriaPrima,
        mp.Nombre AS NombreMateriaPrima,
        mp.UnidadMedida,
        fd.Porcentaje,
        fd.Estado
    FROM dbo.FormulaDetalle fd
    INNER JOIN dbo.MateriaPrima mp ON fd.IdMateriaPrima = mp.IdMateriaPrima
    WHERE fd.IdFormula = @IdFormula
      AND fd.Estado = 1
    ORDER BY fd.Porcentaje DESC, fd.IdMateriaPrima ASC;
END
GO

CREATE PROCEDURE [dbo].[sp_FormulaNutricional_Buscar]
    @Texto            NVARCHAR(120) = NULL,
    @IdProducto       INT           = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        fn.IdFormula,
        fn.Codigo,
        fn.Nombre,
        fn.IdProducto,
        pb.Codigo AS CodigoProducto,
        pb.Nombre AS NombreProducto,
        pb.EtapaNutricional,
        fn.Observacion,
        ISNULL((
            SELECT SUM(fd.Porcentaje)
            FROM dbo.FormulaDetalle fd
            WHERE fd.IdFormula = fn.IdFormula AND fd.Estado = 1
        ), 0.00) AS SumaPorcentaje,
        fn.FechaRegistro,
        fn.Estado
    FROM dbo.FormulaNutricional fn
    INNER JOIN dbo.ProductoBalanceado pb ON fn.IdProducto = pb.IdProducto
    WHERE (@IncluirInactivos = 1 OR fn.Estado = 1)
      AND (@IdProducto IS NULL OR @IdProducto = 0 OR fn.IdProducto = @IdProducto)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR fn.Codigo LIKE N'%' + @Texto + N'%'
          OR fn.Nombre LIKE N'%' + @Texto + N'%'
          OR pb.Nombre LIKE N'%' + @Texto + N'%'
      )
    ORDER BY fn.IdFormula DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_FormulaNutricional_Insertar]
    @Codigo      NVARCHAR(20),
    @Nombre      NVARCHAR(120),
    @IdProducto  INT,
    @Observacion NVARCHAR(250) = NULL,
    @Detalles    dbo.TipoFormulaDetalle READONLY,
    @IdFormula   INT = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE IdProducto = @IdProducto AND Estado = 1)
            THROW 50056, N'El producto balanceado seleccionado no existe o está inhabilitado.', 1;

        IF EXISTS (SELECT 1 FROM dbo.FormulaNutricional WHERE Codigo = @Codigo)
            THROW 50057, N'Ya existe una fórmula nutricional con el mismo código.', 1;

        IF EXISTS (SELECT 1 FROM dbo.FormulaNutricional WHERE IdProducto = @IdProducto AND Estado = 1)
            THROW 50058, N'El producto balanceado ya cuenta con una fórmula nutricional activa vigente. Inhabilite la anterior antes de registrar una nueva.', 1;

        IF NOT EXISTS (SELECT 1 FROM @Detalles)
            THROW 50059, N'Debe especificar al menos una materia prima en el detalle de la fórmula.', 1;

        IF EXISTS (SELECT IdMateriaPrima FROM @Detalles GROUP BY IdMateriaPrima HAVING COUNT(1) > 1)
            THROW 50060, N'No se permiten materias primas duplicadas dentro de la misma fórmula nutricional.', 1;

        IF EXISTS (SELECT 1 FROM @Detalles WHERE Porcentaje <= 0.00 OR Porcentaje > 100.00)
            THROW 50061, N'Todo porcentaje de insumo en la fórmula debe ser mayor a 0.00 % y menor o igual a 100.00 %.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN dbo.MateriaPrima mp ON d.IdMateriaPrima = mp.IdMateriaPrima AND mp.Estado = 1
            WHERE mp.IdMateriaPrima IS NULL
        )
            THROW 50062, N'Una o más materias primas de la fórmula no existen o se encuentran inhabilitadas.', 1;

        DECLARE @SumaPorcentajes DECIMAL(12,2);
        SELECT @SumaPorcentajes = SUM(CAST(Porcentaje AS DECIMAL(12,2))) FROM @Detalles;

        IF @SumaPorcentajes <> 100.00
            THROW 50063, N'Regla de formulación incumplida: la suma de porcentajes de la fórmula nutricional debe ser exactamente 100.00 %.', 1;

        INSERT INTO dbo.FormulaNutricional (Codigo, Nombre, IdProducto, Observacion, Estado)
        VALUES (UPPER(LTRIM(RTRIM(@Codigo))), LTRIM(RTRIM(@Nombre)), @IdProducto, @Observacion, 1);

        SET @IdFormula = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.FormulaDetalle (IdFormula, IdMateriaPrima, Porcentaje, Estado)
        SELECT @IdFormula, IdMateriaPrima, Porcentaje, 1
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

CREATE PROCEDURE [dbo].[sp_FormulaNutricional_Actualizar]
    @IdFormula   INT,
    @Codigo      NVARCHAR(20),
    @Nombre      NVARCHAR(120),
    @IdProducto  INT,
    @Observacion NVARCHAR(250) = NULL,
    @Estado      BIT           = 1,
    @Detalles    dbo.TipoFormulaDetalle READONLY
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.FormulaNutricional WHERE IdFormula = @IdFormula)
            THROW 50064, N'La fórmula nutricional especificada no existe.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.ProductoBalanceado WHERE IdProducto = @IdProducto AND Estado = 1)
            THROW 50065, N'El producto balanceado seleccionado no existe o está inhabilitado.', 1;

        IF EXISTS (SELECT 1 FROM dbo.FormulaNutricional WHERE Codigo = @Codigo AND IdFormula <> @IdFormula)
            THROW 50066, N'El código ingresado ya pertenece a otra fórmula nutricional.', 1;

        IF @Estado = 1 AND EXISTS (SELECT 1 FROM dbo.FormulaNutricional WHERE IdProducto = @IdProducto AND Estado = 1 AND IdFormula <> @IdFormula)
            THROW 50067, N'El producto balanceado ya posee otra fórmula nutricional activa vigente.', 1;

        IF NOT EXISTS (SELECT 1 FROM @Detalles)
            THROW 50068, N'Debe especificar los insumos de la fórmula nutricional.', 1;

        IF EXISTS (SELECT IdMateriaPrima FROM @Detalles GROUP BY IdMateriaPrima HAVING COUNT(1) > 1)
            THROW 50069, N'No se permiten materias primas duplicadas dentro de la misma fórmula nutricional.', 1;

        IF EXISTS (SELECT 1 FROM @Detalles WHERE Porcentaje <= 0.00 OR Porcentaje > 100.00)
            THROW 50070, N'Todo porcentaje de insumo en la fórmula debe ser mayor a 0.00 % y menor o igual a 100.00 %.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN dbo.MateriaPrima mp ON d.IdMateriaPrima = mp.IdMateriaPrima AND mp.Estado = 1
            WHERE mp.IdMateriaPrima IS NULL
        )
            THROW 50071, N'Una o más materias primas de la fórmula no existen o están inhabilitadas.', 1;

        DECLARE @SumaPorcentajes DECIMAL(12,2);
        SELECT @SumaPorcentajes = SUM(CAST(Porcentaje AS DECIMAL(12,2))) FROM @Detalles;

        IF @SumaPorcentajes <> 100.00
            THROW 50072, N'Regla de formulación incumplida: la suma de porcentajes de la fórmula nutricional debe ser exactamente 100.00 %.', 1;

        UPDATE dbo.FormulaNutricional
        SET Codigo      = UPPER(LTRIM(RTRIM(@Codigo))),
            Nombre      = LTRIM(RTRIM(@Nombre)),
            IdProducto  = @IdProducto,
            Observacion = @Observacion,
            Estado      = @Estado
        WHERE IdFormula = @IdFormula;

        UPDATE dbo.FormulaDetalle
        SET Estado = 0
        WHERE IdFormula = @IdFormula;

        UPDATE fd
        SET fd.Porcentaje = d.Porcentaje,
            fd.Estado     = 1
        FROM dbo.FormulaDetalle fd
        INNER JOIN @Detalles d ON fd.IdMateriaPrima = d.IdMateriaPrima
        WHERE fd.IdFormula = @IdFormula;

        INSERT INTO dbo.FormulaDetalle (IdFormula, IdMateriaPrima, Porcentaje, Estado)
        SELECT @IdFormula, d.IdMateriaPrima, d.Porcentaje, 1
        FROM @Detalles d
        WHERE NOT EXISTS (
            SELECT 1
            FROM dbo.FormulaDetalle fd
            WHERE fd.IdFormula = @IdFormula
              AND fd.IdMateriaPrima = d.IdMateriaPrima
        );

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_FormulaNutricional_Inhabilitar]
    @IdFormula INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.FormulaNutricional WHERE IdFormula = @IdFormula)
            THROW 50073, N'La fórmula nutricional especificada no existe.', 1;

        UPDATE dbo.FormulaNutricional
        SET Estado = 0
        WHERE IdFormula = @IdFormula;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OperarioProduccion_Listar]
    @IncluirInactivos BIT = 0
AS
BEGIN
    SELECT
        IdOperario,
        Dni,
        Nombres,
        Apellidos,
        (Nombres + N' ' + Apellidos) AS NombreCompleto,
        TurnoHabitual,
        Telefono,
        FechaRegistro,
        Estado
    FROM dbo.OperarioProduccion
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
    ORDER BY IdOperario DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_OperarioProduccion_Buscar]
    @Texto            NVARCHAR(120) = NULL,
    @TurnoHabitual    NVARCHAR(20)  = NULL,
    @IncluirInactivos BIT           = 0
AS
BEGIN
    SELECT
        IdOperario,
        Dni,
        Nombres,
        Apellidos,
        (Nombres + N' ' + Apellidos) AS NombreCompleto,
        TurnoHabitual,
        Telefono,
        FechaRegistro,
        Estado
    FROM dbo.OperarioProduccion
    WHERE (@IncluirInactivos = 1 OR Estado = 1)
      AND (@TurnoHabitual IS NULL OR @TurnoHabitual = N'' OR TurnoHabitual = @TurnoHabitual)
      AND (
          @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = N''
          OR Dni LIKE N'%' + @Texto + N'%'
          OR Nombres LIKE N'%' + @Texto + N'%'
          OR Apellidos LIKE N'%' + @Texto + N'%'
      )
    ORDER BY IdOperario DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_OperarioProduccion_Insertar]
    @Dni           NVARCHAR(8),
    @Nombres       NVARCHAR(100),
    @Apellidos     NVARCHAR(100),
    @TurnoHabitual NVARCHAR(20),
    @Telefono      NVARCHAR(20) = NULL,
    @IdOperario    INT          = NULL OUTPUT
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.OperarioProduccion WHERE Dni = @Dni)
            THROW 50074, N'Ya existe un operario de producción registrado con el mismo DNI.', 1;

        INSERT INTO dbo.OperarioProduccion (Dni, Nombres, Apellidos, TurnoHabitual, Telefono, Estado)
        VALUES (LTRIM(RTRIM(@Dni)), LTRIM(RTRIM(@Nombres)), LTRIM(RTRIM(@Apellidos)), UPPER(LTRIM(RTRIM(@TurnoHabitual))), @Telefono, 1);

        SET @IdOperario = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OperarioProduccion_Actualizar]
    @IdOperario    INT,
    @Dni           NVARCHAR(8),
    @Nombres       NVARCHAR(100),
    @Apellidos     NVARCHAR(100),
    @TurnoHabitual NVARCHAR(20),
    @Telefono      NVARCHAR(20) = NULL,
    @Estado        BIT          = 1
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.OperarioProduccion WHERE IdOperario = @IdOperario)
            THROW 50075, N'El operario de producción especificado no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.OperarioProduccion WHERE Dni = @Dni AND IdOperario <> @IdOperario)
            THROW 50076, N'El DNI ingresado ya pertenece a otro operario de producción.', 1;

        UPDATE dbo.OperarioProduccion
        SET Dni           = LTRIM(RTRIM(@Dni)),
            Nombres       = LTRIM(RTRIM(@Nombres)),
            Apellidos     = LTRIM(RTRIM(@Apellidos)),
            TurnoHabitual = UPPER(LTRIM(RTRIM(@TurnoHabitual))),
            Telefono      = @Telefono,
            Estado        = @Estado
        WHERE IdOperario = @IdOperario;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[sp_OperarioProduccion_Inhabilitar]
    @IdOperario INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.OperarioProduccion WHERE IdOperario = @IdOperario)
            THROW 50077, N'El operario de producción especificado no existe.', 1;

        UPDATE dbo.OperarioProduccion
        SET Estado = 0
        WHERE IdOperario = @IdOperario;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
