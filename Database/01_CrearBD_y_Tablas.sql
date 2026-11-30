IF DB_ID(N'BD_MolinoBalanceados') IS NULL
CREATE DATABASE [BD_MolinoBalanceados]
GO

USE [BD_MolinoBalanceados]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_UnidadVehicular_Transportista]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [UnidadVehicular] DROP CONSTRAINT [FK_UnidadVehicular_Transportista]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_FormulaNutricional_Producto]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [FormulaNutricional] DROP CONSTRAINT [FK_FormulaNutricional_Producto]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_FormulaDetalle_Formula]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [FormulaDetalle] DROP CONSTRAINT [FK_FormulaDetalle_Formula]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_FormulaDetalle_MateriaPrima]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [FormulaDetalle] DROP CONSTRAINT [FK_FormulaDetalle_MateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_OrdenCompra_Proveedor]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [OrdenCompra] DROP CONSTRAINT [FK_OrdenCompra_Proveedor]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_OrdenCompra_FormaPago]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [OrdenCompra] DROP CONSTRAINT [FK_OrdenCompra_FormaPago]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleOC_OrdenCompra]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleOrdenCompra] DROP CONSTRAINT [FK_DetalleOC_OrdenCompra]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleOC_MateriaPrima]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleOrdenCompra] DROP CONSTRAINT [FK_DetalleOC_MateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_NotaIngreso_OrdenCompra]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [NotaIngreso] DROP CONSTRAINT [FK_NotaIngreso_OrdenCompra]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_LoteMP_NotaIngreso]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [LoteMateriaPrima] DROP CONSTRAINT [FK_LoteMP_NotaIngreso]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_LoteMP_MateriaPrima]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [LoteMateriaPrima] DROP CONSTRAINT [FK_LoteMP_MateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_LoteMP_Silo]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [LoteMateriaPrima] DROP CONSTRAINT [FK_LoteMP_Silo]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_PedidoVenta_Cliente]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [PedidoVenta] DROP CONSTRAINT [FK_PedidoVenta_Cliente]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetallePV_PedidoVenta]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetallePedidoVenta] DROP CONSTRAINT [FK_DetallePV_PedidoVenta]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetallePV_Producto]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetallePedidoVenta] DROP CONSTRAINT [FK_DetallePV_Producto]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_OrdenFabricacion_PedidoVenta]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [OrdenFabricacion] DROP CONSTRAINT [FK_OrdenFabricacion_PedidoVenta]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_SolicitudMP_OrdenFabricacion]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [SolicitudMateriaPrima] DROP CONSTRAINT [FK_SolicitudMP_OrdenFabricacion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_SolicitudMP_Formula]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [SolicitudMateriaPrima] DROP CONSTRAINT [FK_SolicitudMP_Formula]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleSMP_Solicitud]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleSolicitudMateriaPrima] DROP CONSTRAINT [FK_DetalleSMP_Solicitud]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleSMP_MateriaPrima]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleSolicitudMateriaPrima] DROP CONSTRAINT [FK_DetalleSMP_MateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_SalidaAbastecimiento_SolicitudMP]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [SalidaAbastecimiento] DROP CONSTRAINT [FK_SalidaAbastecimiento_SolicitudMP]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleSalida_Salida]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleSalidaAbastecimiento] DROP CONSTRAINT [FK_DetalleSalida_Salida]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleSalida_LoteMP]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleSalidaAbastecimiento] DROP CONSTRAINT [FK_DetalleSalida_LoteMP]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleSalida_MateriaPrima]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleSalidaAbastecimiento] DROP CONSTRAINT [FK_DetalleSalida_MateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleSalida_Silo]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleSalidaAbastecimiento] DROP CONSTRAINT [FK_DetalleSalida_Silo]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_LoteProducto_OrdenFabricacion]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [LoteProducto] DROP CONSTRAINT [FK_LoteProducto_OrdenFabricacion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_LoteProducto_Salida]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [LoteProducto] DROP CONSTRAINT [FK_LoteProducto_Salida]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_LoteProducto_Producto]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [LoteProducto] DROP CONSTRAINT [FK_LoteProducto_Producto]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_LoteProducto_Operario]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [LoteProducto] DROP CONSTRAINT [FK_LoteProducto_Operario]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_ConsumoLote_LoteProducto]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [ConsumoInsumoLote] DROP CONSTRAINT [FK_ConsumoLote_LoteProducto]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_ConsumoLote_DetalleSalida]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [ConsumoInsumoLote] DROP CONSTRAINT [FK_ConsumoLote_DetalleSalida]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_ConsumoLote_LoteMP]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [ConsumoInsumoLote] DROP CONSTRAINT [FK_ConsumoLote_LoteMP]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_ConsumoLote_MateriaPrima]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [ConsumoInsumoLote] DROP CONSTRAINT [FK_ConsumoLote_MateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleNT_NotaTransferencia]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleNotaTransferencia] DROP CONSTRAINT [FK_DetalleNT_NotaTransferencia]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_DetalleNT_LoteProducto]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [DetalleNotaTransferencia] DROP CONSTRAINT [FK_DetalleNT_LoteProducto]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_ConstanciaInternamiento_Nota]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [ConstanciaInternamiento] DROP CONSTRAINT [FK_ConstanciaInternamiento_Nota]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_ConstanciaInternamiento_Ubicacion]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [ConstanciaInternamiento] DROP CONSTRAINT [FK_ConstanciaInternamiento_Ubicacion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_OrdenEnvio_PedidoVenta]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [OrdenEnvio] DROP CONSTRAINT [FK_OrdenEnvio_PedidoVenta]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_OrdenEnvio_Constancia]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [OrdenEnvio] DROP CONSTRAINT [FK_OrdenEnvio_Constancia]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_OrdenEnvio_Transportista]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [OrdenEnvio] DROP CONSTRAINT [FK_OrdenEnvio_Transportista]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_OrdenEnvio_UnidadVehicular]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [OrdenEnvio] DROP CONSTRAINT [FK_OrdenEnvio_UnidadVehicular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FK_GuiaRemision_OrdenEnvio]') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1)
ALTER TABLE [GuiaRemision] DROP CONSTRAINT [FK_GuiaRemision_OrdenEnvio]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[Proveedor]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [Proveedor]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FormaPago]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [FormaPago]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[MateriaPrima]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [MateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[Silo]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [Silo]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[UbicacionAlmacen]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [UbicacionAlmacen]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[Cliente]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [Cliente]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[ProductoBalanceado]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [ProductoBalanceado]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[Transportista]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [Transportista]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[UnidadVehicular]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [UnidadVehicular]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FormulaNutricional]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [FormulaNutricional]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[FormulaDetalle]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [FormulaDetalle]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[OperarioProduccion]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [OperarioProduccion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[OrdenCompra]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [OrdenCompra]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[DetalleOrdenCompra]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [DetalleOrdenCompra]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[NotaIngreso]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [NotaIngreso]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[LoteMateriaPrima]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [LoteMateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[PedidoVenta]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [PedidoVenta]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[DetallePedidoVenta]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [DetallePedidoVenta]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[OrdenFabricacion]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [OrdenFabricacion]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[SolicitudMateriaPrima]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [SolicitudMateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[DetalleSolicitudMateriaPrima]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [DetalleSolicitudMateriaPrima]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[SalidaAbastecimiento]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [SalidaAbastecimiento]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[DetalleSalidaAbastecimiento]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [DetalleSalidaAbastecimiento]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[LoteProducto]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [LoteProducto]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[ConsumoInsumoLote]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [ConsumoInsumoLote]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[NotaTransferencia]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [NotaTransferencia]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[DetalleNotaTransferencia]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [DetalleNotaTransferencia]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[ConstanciaInternamiento]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [ConstanciaInternamiento]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[OrdenEnvio]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [OrdenEnvio]
GO

IF EXISTS (SELECT 1 FROM dbo.sysobjects WHERE id = object_id(N'[GuiaRemision]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
DROP TABLE [GuiaRemision]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_OrdenCompra]'))
DROP SEQUENCE [Seq_OrdenCompra]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_NotaIngreso]'))
DROP SEQUENCE [Seq_NotaIngreso]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_LoteMateriaPrima]'))
DROP SEQUENCE [Seq_LoteMateriaPrima]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_SalidaAbastecimiento]'))
DROP SEQUENCE [Seq_SalidaAbastecimiento]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_ConstanciaInterna]'))
DROP SEQUENCE [Seq_ConstanciaInterna]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_GuiaRemision]'))
DROP SEQUENCE [Seq_GuiaRemision]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_PedidoVenta]'))
DROP SEQUENCE [Seq_PedidoVenta]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_OrdenFabricacion]'))
DROP SEQUENCE [Seq_OrdenFabricacion]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_OrdenEnvio]'))
DROP SEQUENCE [Seq_OrdenEnvio]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_SolicitudMP]'))
DROP SEQUENCE [Seq_SolicitudMP]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_LoteProducto]'))
DROP SEQUENCE [Seq_LoteProducto]
GO

IF EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = object_id(N'[Seq_NotaTransferencia]'))
DROP SEQUENCE [Seq_NotaTransferencia]
GO

CREATE SEQUENCE [Seq_OrdenCompra] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_NotaIngreso] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_LoteMateriaPrima] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_SalidaAbastecimiento] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_ConstanciaInterna] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_GuiaRemision] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_PedidoVenta] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_OrdenFabricacion] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_OrdenEnvio] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_SolicitudMP] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_LoteProducto] AS INT START WITH 1 INCREMENT BY 1
GO

CREATE SEQUENCE [Seq_NotaTransferencia] AS INT START WITH 1 INCREMENT BY 1
GO

IF TYPE_ID(N'[TipoFormulaDetalle]') IS NULL
CREATE TYPE [TipoFormulaDetalle] AS TABLE
(
	[IdMateriaPrima] INT NOT NULL,
	[Porcentaje] DECIMAL(5,2) NOT NULL
)
GO

IF TYPE_ID(N'[TipoDetalleOrdenCompra]') IS NULL
CREATE TYPE [TipoDetalleOrdenCompra] AS TABLE
(
	[IdMateriaPrima] INT NOT NULL,
	[CantidadToneladas] DECIMAL(12,2) NOT NULL,
	[PrecioUnitario] DECIMAL(12,2) NOT NULL
)
GO

IF TYPE_ID(N'[TipoDetalleNotaIngreso]') IS NULL
CREATE TYPE [TipoDetalleNotaIngreso] AS TABLE
(
	[IdMateriaPrima] INT NOT NULL,
	[IdSilo] INT NOT NULL,
	[CantidadToneladas] DECIMAL(12,2) NOT NULL,
	[PorcentajeHumedad] DECIMAL(5,2) NOT NULL
)
GO

IF TYPE_ID(N'[TipoDetallePedidoVenta]') IS NULL
CREATE TYPE [TipoDetallePedidoVenta] AS TABLE
(
	[IdProducto] INT NOT NULL,
	[CantidadSacos] INT NOT NULL
)
GO

IF TYPE_ID(N'[TipoDetalleSolicitudMP]') IS NULL
CREATE TYPE [TipoDetalleSolicitudMP] AS TABLE
(
	[IdMateriaPrima] INT NOT NULL,
	[CantidadRequeridaToneladas] DECIMAL(12,2) NOT NULL
)
GO

IF TYPE_ID(N'[TipoDetalleNotaTransferencia]') IS NULL
CREATE TYPE [TipoDetalleNotaTransferencia] AS TABLE
(
	[IdLoteProducto] INT NOT NULL,
	[CantidadSacos] INT NOT NULL
)
GO

CREATE TABLE [Proveedor]
(
	[IdProveedor] INT IDENTITY(1,1) NOT NULL,
	[Ruc] NVARCHAR(11) NOT NULL,
	[RazonSocial] NVARCHAR(150) NOT NULL,
	[Direccion] NVARCHAR(200) NOT NULL,
	[Telefono] NVARCHAR(20) NULL,
	[Correo] NVARCHAR(100) NULL,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [FormaPago]
(
	[IdFormaPago] INT IDENTITY(1,1) NOT NULL,
	[Codigo] NVARCHAR(20) NOT NULL,
	[Descripcion] NVARCHAR(100) NOT NULL,
	[DiasCredito] INT NOT NULL DEFAULT 0,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [MateriaPrima]
(
	[IdMateriaPrima] INT IDENTITY(1,1) NOT NULL,
	[Codigo] NVARCHAR(20) NOT NULL,
	[Nombre] NVARCHAR(100) NOT NULL,
	[UnidadMedida] NVARCHAR(20) NOT NULL DEFAULT N'TONELADA',
	[StockMinimo] DECIMAL(12,2) NOT NULL,
	[StockActual] DECIMAL(12,2) NOT NULL DEFAULT 0.00,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [Silo]
(
	[IdSilo] INT IDENTITY(1,1) NOT NULL,
	[Codigo] NVARCHAR(20) NOT NULL,
	[Nombre] NVARCHAR(100) NOT NULL,
	[CapacidadToneladas] DECIMAL(12,2) NOT NULL,
	[StockActualToneladas] DECIMAL(12,2) NOT NULL DEFAULT 0.00,
	[EstadoOperativo] NVARCHAR(30) NOT NULL DEFAULT N'OPERATIVO',
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [UbicacionAlmacen]
(
	[IdUbicacion] INT IDENTITY(1,1) NOT NULL,
	[Codigo] NVARCHAR(20) NOT NULL,
	[Zona] NVARCHAR(50) NOT NULL,
	[Pasillo] NVARCHAR(30) NOT NULL,
	[CapacidadSacos] INT NOT NULL,
	[SacosOcupados] INT NOT NULL DEFAULT 0,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [Cliente]
(
	[IdCliente] INT IDENTITY(1,1) NOT NULL,
	[TipoDocumento] NVARCHAR(10) NOT NULL DEFAULT N'RUC',
	[NumeroDocumento] NVARCHAR(11) NOT NULL,
	[RazonSocial] NVARCHAR(150) NOT NULL,
	[DireccionEntrega] NVARCHAR(200) NOT NULL,
	[Telefono] NVARCHAR(20) NULL,
	[Correo] NVARCHAR(100) NULL,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [ProductoBalanceado]
(
	[IdProducto] INT IDENTITY(1,1) NOT NULL,
	[Codigo] NVARCHAR(20) NOT NULL,
	[Nombre] NVARCHAR(120) NOT NULL,
	[EtapaNutricional] NVARCHAR(40) NOT NULL,
	[PesoSacoKg] INT NOT NULL DEFAULT 50,
	[PrecioPorTonelada] DECIMAL(12,2) NOT NULL,
	[StockSacos] INT NOT NULL DEFAULT 0,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [Transportista]
(
	[IdTransportista] INT IDENTITY(1,1) NOT NULL,
	[Ruc] NVARCHAR(11) NOT NULL,
	[RazonSocial] NVARCHAR(150) NOT NULL,
	[LicenciaConducir] NVARCHAR(30) NOT NULL,
	[Telefono] NVARCHAR(20) NULL,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [UnidadVehicular]
(
	[IdUnidadVehicular] INT IDENTITY(1,1) NOT NULL,
	[IdTransportista] INT NOT NULL,
	[Placa] NVARCHAR(15) NOT NULL,
	[Marca] NVARCHAR(60) NOT NULL,
	[CapacidadToneladas] DECIMAL(12,2) NOT NULL,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [FormulaNutricional]
(
	[IdFormula] INT IDENTITY(1,1) NOT NULL,
	[Codigo] NVARCHAR(20) NOT NULL,
	[Nombre] NVARCHAR(120) NOT NULL,
	[IdProducto] INT NOT NULL,
	[Observacion] NVARCHAR(250) NULL,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [FormulaDetalle]
(
	[IdFormulaDetalle] INT IDENTITY(1,1) NOT NULL,
	[IdFormula] INT NOT NULL,
	[IdMateriaPrima] INT NOT NULL,
	[Porcentaje] DECIMAL(5,2) NOT NULL,
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [OperarioProduccion]
(
	[IdOperario] INT IDENTITY(1,1) NOT NULL,
	[Dni] NVARCHAR(8) NOT NULL,
	[Nombres] NVARCHAR(100) NOT NULL,
	[Apellidos] NVARCHAR(100) NOT NULL,
	[TurnoHabitual] NVARCHAR(20) NOT NULL,
	[Telefono] NVARCHAR(20) NULL,
	[FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE [OrdenCompra]
(
	[IdOrdenCompra] INT IDENTITY(1,1) NOT NULL,
	[NumeroOrden] NVARCHAR(25) NOT NULL,
	[IdProveedor] INT NOT NULL,
	[IdFormaPago] INT NOT NULL,
	[FechaEmision] DATETIME NOT NULL DEFAULT GETDATE(),
	[FechaEnvio] DATETIME NULL,
	[ImporteTotal] DECIMAL(12,2) NOT NULL,
	[Observacion] NVARCHAR(250) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'PENDIENTE'
)
GO

CREATE TABLE [DetalleOrdenCompra]
(
	[IdDetalleOC] INT IDENTITY(1,1) NOT NULL,
	[IdOrdenCompra] INT NOT NULL,
	[IdMateriaPrima] INT NOT NULL,
	[CantidadToneladas] DECIMAL(12,2) NOT NULL,
	[CantidadRecibidaToneladas] DECIMAL(12,2) NOT NULL DEFAULT 0.00,
	[PrecioUnitario] DECIMAL(12,2) NOT NULL,
	[Subtotal] DECIMAL(12,2) NOT NULL
)
GO

CREATE TABLE [NotaIngreso]
(
	[IdNotaIngreso] INT IDENTITY(1,1) NOT NULL,
	[NumeroNotaIngreso] NVARCHAR(25) NOT NULL,
	[IdOrdenCompra] INT NOT NULL,
	[GuiaProveedor] NVARCHAR(40) NOT NULL,
	[PorcentajeHumedad] DECIMAL(5,2) NOT NULL,
	[FechaIngreso] DATETIME NOT NULL DEFAULT GETDATE(),
	[ObservacionRechazo] NVARCHAR(300) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'CONFIRMADO'
)
GO

CREATE TABLE [LoteMateriaPrima]
(
	[IdLoteMP] INT IDENTITY(1,1) NOT NULL,
	[CodigoLoteMP] NVARCHAR(30) NOT NULL,
	[IdNotaIngreso] INT NOT NULL,
	[IdMateriaPrima] INT NOT NULL,
	[IdSilo] INT NOT NULL,
	[GuiaProveedor] NVARCHAR(40) NOT NULL,
	[PorcentajeHumedad] DECIMAL(5,2) NOT NULL,
	[CantidadToneladas] DECIMAL(12,2) NOT NULL,
	[SaldoDisponibleToneladas] DECIMAL(12,2) NOT NULL,
	[FechaIngreso] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'ACTIVO'
)
GO

CREATE TABLE [PedidoVenta]
(
	[IdPedidoVenta] INT IDENTITY(1,1) NOT NULL,
	[NumeroPedido] NVARCHAR(25) NOT NULL,
	[IdCliente] INT NOT NULL,
	[FechaPedido] DATETIME NOT NULL DEFAULT GETDATE(),
	[FechaLimiteEntrega] DATETIME NOT NULL,
	[CantidadTotalSacos] INT NOT NULL,
	[VolumenTotalToneladas] DECIMAL(12,2) NOT NULL,
	[ImporteTotal] DECIMAL(12,2) NOT NULL,
	[MotivoRechazo] NVARCHAR(300) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'CONFIRMADO'
)
GO

CREATE TABLE [DetallePedidoVenta]
(
	[IdDetallePV] INT IDENTITY(1,1) NOT NULL,
	[IdPedidoVenta] INT NOT NULL,
	[IdProducto] INT NOT NULL,
	[CantidadSacos] INT NOT NULL,
	[PesoSacoKg] INT NOT NULL,
	[CantidadToneladas] DECIMAL(12,2) NOT NULL,
	[PrecioPorTonelada] DECIMAL(12,2) NOT NULL,
	[Subtotal] DECIMAL(12,2) NOT NULL
)
GO

CREATE TABLE [OrdenFabricacion]
(
	[IdOrdenFabricacion] INT IDENTITY(1,1) NOT NULL,
	[NumeroOrdenFab] NVARCHAR(25) NOT NULL,
	[IdPedidoVenta] INT NOT NULL,
	[FechaEmision] DATETIME NOT NULL DEFAULT GETDATE(),
	[FechaLimiteEntrega] DATETIME NOT NULL,
	[VolumenRequeridoToneladas] DECIMAL(12,2) NOT NULL,
	[CantidadTotalSacos] INT NOT NULL,
	[FechaConfirmacionProduccion] DATETIME NULL,
	[Observacion] NVARCHAR(250) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'PENDIENTE'
)
GO

CREATE TABLE [SolicitudMateriaPrima]
(
	[IdSolicitudMP] INT IDENTITY(1,1) NOT NULL,
	[NumeroSolicitud] NVARCHAR(25) NOT NULL,
	[IdOrdenFabricacion] INT NOT NULL,
	[IdFormula] INT NOT NULL,
	[EsComplementaria] BIT NOT NULL DEFAULT 0,
	[VolumenObjetivoToneladas] DECIMAL(12,2) NOT NULL,
	[FechaSolicitud] DATETIME NOT NULL DEFAULT GETDATE(),
	[Observacion] NVARCHAR(250) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'PENDIENTE'
)
GO

CREATE TABLE [DetalleSolicitudMateriaPrima]
(
	[IdDetalleSMP] INT IDENTITY(1,1) NOT NULL,
	[IdSolicitudMP] INT NOT NULL,
	[IdMateriaPrima] INT NOT NULL,
	[PorcentajeFormula] DECIMAL(5,2) NOT NULL,
	[CantidadRequeridaToneladas] DECIMAL(12,2) NOT NULL
)
GO

CREATE TABLE [SalidaAbastecimiento]
(
	[IdSalida] INT IDENTITY(1,1) NOT NULL,
	[NumeroSalida] NVARCHAR(25) NOT NULL,
	[IdSolicitudMP] INT NOT NULL,
	[FechaSalida] DATETIME NOT NULL DEFAULT GETDATE(),
	[TotalExtraidoToneladas] DECIMAL(12,2) NOT NULL DEFAULT 0.00,
	[ObservacionAlerta] NVARCHAR(500) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'COMPLETADO'
)
GO

CREATE TABLE [DetalleSalidaAbastecimiento]
(
	[IdDetalleSalida] INT IDENTITY(1,1) NOT NULL,
	[IdSalida] INT NOT NULL,
	[IdLoteMP] INT NOT NULL,
	[IdMateriaPrima] INT NOT NULL,
	[IdSilo] INT NOT NULL,
	[CantidadExtraidaToneladas] DECIMAL(12,2) NOT NULL
)
GO

CREATE TABLE [LoteProducto]
(
	[IdLoteProducto] INT IDENTITY(1,1) NOT NULL,
	[CodigoLote] NVARCHAR(30) NOT NULL,
	[IdOrdenFabricacion] INT NOT NULL,
	[IdSalida] INT NOT NULL,
	[IdProducto] INT NOT NULL,
	[IdOperario] INT NOT NULL,
	[InsumosCompletos] BIT NOT NULL,
	[TemperaturaPeletizado] DECIMAL(5,2) NOT NULL,
	[CantidadSacos] INT NOT NULL,
	[PesoTotalToneladas] DECIMAL(12,2) NOT NULL,
	[FechaElaboracion] DATETIME NOT NULL DEFAULT GETDATE(),
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'COMPLETADO'
)
GO

CREATE TABLE [ConsumoInsumoLote]
(
	[IdConsumoLote] INT IDENTITY(1,1) NOT NULL,
	[IdLoteProducto] INT NOT NULL,
	[IdDetalleSalida] INT NOT NULL,
	[IdLoteMP] INT NOT NULL,
	[IdMateriaPrima] INT NOT NULL,
	[CantidadConsumidaToneladas] DECIMAL(12,2) NOT NULL
)
GO

CREATE TABLE [NotaTransferencia]
(
	[IdNotaTransferencia] INT IDENTITY(1,1) NOT NULL,
	[NumeroNota] NVARCHAR(25) NOT NULL,
	[FechaEmision] DATETIME NOT NULL DEFAULT GETDATE(),
	[CantidadTotalSacos] INT NOT NULL,
	[EstadoRecepcionAlmacen] NVARCHAR(30) NOT NULL DEFAULT N'PENDIENTE',
	[ObservacionAlmacen] NVARCHAR(300) NULL,
	[FechaRecepcionAlmacen] DATETIME NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'PENDIENTE'
)
GO

CREATE TABLE [DetalleNotaTransferencia]
(
	[IdDetalleNT] INT IDENTITY(1,1) NOT NULL,
	[IdNotaTransferencia] INT NOT NULL,
	[IdLoteProducto] INT NOT NULL,
	[CantidadSacos] INT NOT NULL
)
GO

CREATE TABLE [ConstanciaInternamiento]
(
	[IdConstancia] INT IDENTITY(1,1) NOT NULL,
	[NumeroConstancia] NVARCHAR(25) NOT NULL,
	[IdNotaTransferencia] INT NOT NULL,
	[IdUbicacion] INT NOT NULL,
	[CantidadSacos] INT NOT NULL,
	[FechaInternamiento] DATETIME NOT NULL DEFAULT GETDATE(),
	[Observacion] NVARCHAR(250) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'CONFIRMADO'
)
GO

CREATE TABLE [OrdenEnvio]
(
	[IdOrdenEnvio] INT IDENTITY(1,1) NOT NULL,
	[NumeroOrdenEnvio] NVARCHAR(25) NOT NULL,
	[IdPedidoVenta] INT NOT NULL,
	[IdConstancia] INT NULL,
	[IdTransportista] INT NULL,
	[IdUnidadVehicular] INT NULL,
	[TarifaFlete] DECIMAL(12,2) NOT NULL DEFAULT 0.00,
	[FechaProgramacion] DATETIME NOT NULL DEFAULT GETDATE(),
	[MotivoPostergacion] NVARCHAR(300) NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'CONFIRMADO'
)
GO

CREATE TABLE [GuiaRemision]
(
	[IdGuiaRemision] INT IDENTITY(1,1) NOT NULL,
	[NumeroGuia] NVARCHAR(25) NOT NULL,
	[IdOrdenEnvio] INT NOT NULL,
	[PuntoPartida] NVARCHAR(200) NOT NULL DEFAULT N'Planta Industrial Molino Balanceados - Zona Industrial Norte',
	[PuntoLlegada] NVARCHAR(200) NOT NULL,
	[CantidadSacosGuia] INT NOT NULL,
	[CantidadFisicaValidada] INT NOT NULL DEFAULT 0,
	[SalidaAutorizada] BIT NOT NULL DEFAULT 0,
	[FechaEmision] DATETIME NOT NULL DEFAULT GETDATE(),
	[FechaAutorizacionSalida] DATETIME NULL,
	[CodigoCargoEntrega] NVARCHAR(50) NULL,
	[FechaCierreDespacho] DATETIME NULL,
	[Estado] NVARCHAR(30) NOT NULL DEFAULT N'PENDIENTE'
)
GO

ALTER TABLE [Proveedor]
 ADD CONSTRAINT [PK_Proveedor]
	PRIMARY KEY CLUSTERED ([IdProveedor] ASC)
GO

ALTER TABLE [FormaPago]
 ADD CONSTRAINT [PK_FormaPago]
	PRIMARY KEY CLUSTERED ([IdFormaPago] ASC)
GO

ALTER TABLE [MateriaPrima]
 ADD CONSTRAINT [PK_MateriaPrima]
	PRIMARY KEY CLUSTERED ([IdMateriaPrima] ASC)
GO

ALTER TABLE [Silo]
 ADD CONSTRAINT [PK_Silo]
	PRIMARY KEY CLUSTERED ([IdSilo] ASC)
GO

ALTER TABLE [UbicacionAlmacen]
 ADD CONSTRAINT [PK_UbicacionAlmacen]
	PRIMARY KEY CLUSTERED ([IdUbicacion] ASC)
GO

ALTER TABLE [Cliente]
 ADD CONSTRAINT [PK_Cliente]
	PRIMARY KEY CLUSTERED ([IdCliente] ASC)
GO

ALTER TABLE [ProductoBalanceado]
 ADD CONSTRAINT [PK_ProductoBalanceado]
	PRIMARY KEY CLUSTERED ([IdProducto] ASC)
GO

ALTER TABLE [Transportista]
 ADD CONSTRAINT [PK_Transportista]
	PRIMARY KEY CLUSTERED ([IdTransportista] ASC)
GO

ALTER TABLE [UnidadVehicular]
 ADD CONSTRAINT [PK_UnidadVehicular]
	PRIMARY KEY CLUSTERED ([IdUnidadVehicular] ASC)
GO

ALTER TABLE [FormulaNutricional]
 ADD CONSTRAINT [PK_FormulaNutricional]
	PRIMARY KEY CLUSTERED ([IdFormula] ASC)
GO

ALTER TABLE [FormulaDetalle]
 ADD CONSTRAINT [PK_FormulaDetalle]
	PRIMARY KEY CLUSTERED ([IdFormulaDetalle] ASC)
GO

ALTER TABLE [OperarioProduccion]
 ADD CONSTRAINT [PK_OperarioProduccion]
	PRIMARY KEY CLUSTERED ([IdOperario] ASC)
GO

ALTER TABLE [OrdenCompra]
 ADD CONSTRAINT [PK_OrdenCompra]
	PRIMARY KEY CLUSTERED ([IdOrdenCompra] ASC)
GO

ALTER TABLE [DetalleOrdenCompra]
 ADD CONSTRAINT [PK_DetalleOrdenCompra]
	PRIMARY KEY CLUSTERED ([IdDetalleOC] ASC)
GO

ALTER TABLE [NotaIngreso]
 ADD CONSTRAINT [PK_NotaIngreso]
	PRIMARY KEY CLUSTERED ([IdNotaIngreso] ASC)
GO

ALTER TABLE [LoteMateriaPrima]
 ADD CONSTRAINT [PK_LoteMateriaPrima]
	PRIMARY KEY CLUSTERED ([IdLoteMP] ASC)
GO

ALTER TABLE [PedidoVenta]
 ADD CONSTRAINT [PK_PedidoVenta]
	PRIMARY KEY CLUSTERED ([IdPedidoVenta] ASC)
GO

ALTER TABLE [DetallePedidoVenta]
 ADD CONSTRAINT [PK_DetallePedidoVenta]
	PRIMARY KEY CLUSTERED ([IdDetallePV] ASC)
GO

ALTER TABLE [OrdenFabricacion]
 ADD CONSTRAINT [PK_OrdenFabricacion]
	PRIMARY KEY CLUSTERED ([IdOrdenFabricacion] ASC)
GO

ALTER TABLE [SolicitudMateriaPrima]
 ADD CONSTRAINT [PK_SolicitudMateriaPrima]
	PRIMARY KEY CLUSTERED ([IdSolicitudMP] ASC)
GO

ALTER TABLE [DetalleSolicitudMateriaPrima]
 ADD CONSTRAINT [PK_DetalleSolicitudMP]
	PRIMARY KEY CLUSTERED ([IdDetalleSMP] ASC)
GO

ALTER TABLE [SalidaAbastecimiento]
 ADD CONSTRAINT [PK_SalidaAbastecimiento]
	PRIMARY KEY CLUSTERED ([IdSalida] ASC)
GO

ALTER TABLE [DetalleSalidaAbastecimiento]
 ADD CONSTRAINT [PK_DetalleSalidaAbastecimiento]
	PRIMARY KEY CLUSTERED ([IdDetalleSalida] ASC)
GO

ALTER TABLE [LoteProducto]
 ADD CONSTRAINT [PK_LoteProducto]
	PRIMARY KEY CLUSTERED ([IdLoteProducto] ASC)
GO

ALTER TABLE [ConsumoInsumoLote]
 ADD CONSTRAINT [PK_ConsumoInsumoLote]
	PRIMARY KEY CLUSTERED ([IdConsumoLote] ASC)
GO

ALTER TABLE [NotaTransferencia]
 ADD CONSTRAINT [PK_NotaTransferencia]
	PRIMARY KEY CLUSTERED ([IdNotaTransferencia] ASC)
GO

ALTER TABLE [DetalleNotaTransferencia]
 ADD CONSTRAINT [PK_DetalleNotaTransferencia]
	PRIMARY KEY CLUSTERED ([IdDetalleNT] ASC)
GO

ALTER TABLE [ConstanciaInternamiento]
 ADD CONSTRAINT [PK_ConstanciaInternamiento]
	PRIMARY KEY CLUSTERED ([IdConstancia] ASC)
GO

ALTER TABLE [OrdenEnvio]
 ADD CONSTRAINT [PK_OrdenEnvio]
	PRIMARY KEY CLUSTERED ([IdOrdenEnvio] ASC)
GO

ALTER TABLE [GuiaRemision]
 ADD CONSTRAINT [PK_GuiaRemision]
	PRIMARY KEY CLUSTERED ([IdGuiaRemision] ASC)
GO

ALTER TABLE [Proveedor]
 ADD CONSTRAINT [UQ_Proveedor_Ruc]
	UNIQUE NONCLUSTERED ([Ruc] ASC)
GO

ALTER TABLE [FormaPago]
 ADD CONSTRAINT [UQ_FormaPago_Codigo]
	UNIQUE NONCLUSTERED ([Codigo] ASC)
GO

ALTER TABLE [MateriaPrima]
 ADD CONSTRAINT [UQ_MateriaPrima_Codigo]
	UNIQUE NONCLUSTERED ([Codigo] ASC)
GO

ALTER TABLE [MateriaPrima]
 ADD CONSTRAINT [UQ_MateriaPrima_Nombre]
	UNIQUE NONCLUSTERED ([Nombre] ASC)
GO

ALTER TABLE [Silo]
 ADD CONSTRAINT [UQ_Silo_Codigo]
	UNIQUE NONCLUSTERED ([Codigo] ASC)
GO

ALTER TABLE [UbicacionAlmacen]
 ADD CONSTRAINT [UQ_UbicacionAlmacen_Codigo]
	UNIQUE NONCLUSTERED ([Codigo] ASC)
GO

ALTER TABLE [UbicacionAlmacen]
 ADD CONSTRAINT [UQ_UbicacionAlmacen_ZonaPasillo]
	UNIQUE NONCLUSTERED ([Zona] ASC, [Pasillo] ASC)
GO

ALTER TABLE [Cliente]
 ADD CONSTRAINT [UQ_Cliente_NumeroDocumento]
	UNIQUE NONCLUSTERED ([NumeroDocumento] ASC)
GO

ALTER TABLE [ProductoBalanceado]
 ADD CONSTRAINT [UQ_ProductoBalanceado_Codigo]
	UNIQUE NONCLUSTERED ([Codigo] ASC)
GO

ALTER TABLE [ProductoBalanceado]
 ADD CONSTRAINT [UQ_ProductoBalanceado_Nombre]
	UNIQUE NONCLUSTERED ([Nombre] ASC)
GO

ALTER TABLE [Transportista]
 ADD CONSTRAINT [UQ_Transportista_Ruc]
	UNIQUE NONCLUSTERED ([Ruc] ASC)
GO

ALTER TABLE [UnidadVehicular]
 ADD CONSTRAINT [UQ_UnidadVehicular_Placa]
	UNIQUE NONCLUSTERED ([Placa] ASC)
GO

ALTER TABLE [FormulaNutricional]
 ADD CONSTRAINT [UQ_FormulaNutricional_Codigo]
	UNIQUE NONCLUSTERED ([Codigo] ASC)
GO

ALTER TABLE [FormulaDetalle]
 ADD CONSTRAINT [UQ_FormulaDetalle_FormulaMP]
	UNIQUE NONCLUSTERED ([IdFormula] ASC, [IdMateriaPrima] ASC)
GO

ALTER TABLE [OperarioProduccion]
 ADD CONSTRAINT [UQ_OperarioProduccion_Dni]
	UNIQUE NONCLUSTERED ([Dni] ASC)
GO

ALTER TABLE [OrdenCompra]
 ADD CONSTRAINT [UQ_OrdenCompra_Numero]
	UNIQUE NONCLUSTERED ([NumeroOrden] ASC)
GO

ALTER TABLE [DetalleOrdenCompra]
 ADD CONSTRAINT [UQ_DetalleOC_OrdenMP]
	UNIQUE NONCLUSTERED ([IdOrdenCompra] ASC, [IdMateriaPrima] ASC)
GO

ALTER TABLE [NotaIngreso]
 ADD CONSTRAINT [UQ_NotaIngreso_Numero]
	UNIQUE NONCLUSTERED ([NumeroNotaIngreso] ASC)
GO

ALTER TABLE [LoteMateriaPrima]
 ADD CONSTRAINT [UQ_LoteMP_Codigo]
	UNIQUE NONCLUSTERED ([CodigoLoteMP] ASC)
GO

ALTER TABLE [PedidoVenta]
 ADD CONSTRAINT [UQ_PedidoVenta_Numero]
	UNIQUE NONCLUSTERED ([NumeroPedido] ASC)
GO

ALTER TABLE [DetallePedidoVenta]
 ADD CONSTRAINT [UQ_DetallePV_PedidoProducto]
	UNIQUE NONCLUSTERED ([IdPedidoVenta] ASC, [IdProducto] ASC)
GO

ALTER TABLE [OrdenFabricacion]
 ADD CONSTRAINT [UQ_OrdenFabricacion_Numero]
	UNIQUE NONCLUSTERED ([NumeroOrdenFab] ASC)
GO

ALTER TABLE [SolicitudMateriaPrima]
 ADD CONSTRAINT [UQ_SolicitudMP_Numero]
	UNIQUE NONCLUSTERED ([NumeroSolicitud] ASC)
GO

ALTER TABLE [DetalleSolicitudMateriaPrima]
 ADD CONSTRAINT [UQ_DetalleSMP_SolicitudMP]
	UNIQUE NONCLUSTERED ([IdSolicitudMP] ASC, [IdMateriaPrima] ASC)
GO

ALTER TABLE [SalidaAbastecimiento]
 ADD CONSTRAINT [UQ_SalidaAbastecimiento_Numero]
	UNIQUE NONCLUSTERED ([NumeroSalida] ASC)
GO

ALTER TABLE [DetalleSalidaAbastecimiento]
 ADD CONSTRAINT [UQ_DetalleSalida_SalidaLote]
	UNIQUE NONCLUSTERED ([IdSalida] ASC, [IdLoteMP] ASC)
GO

ALTER TABLE [LoteProducto]
 ADD CONSTRAINT [UQ_LoteProducto_CodigoLote]
	UNIQUE NONCLUSTERED ([CodigoLote] ASC)
GO

ALTER TABLE [ConsumoInsumoLote]
 ADD CONSTRAINT [UQ_ConsumoLote_LoteDetalle]
	UNIQUE NONCLUSTERED ([IdLoteProducto] ASC, [IdDetalleSalida] ASC)
GO

ALTER TABLE [NotaTransferencia]
 ADD CONSTRAINT [UQ_NotaTransferencia_Numero]
	UNIQUE NONCLUSTERED ([NumeroNota] ASC)
GO

ALTER TABLE [DetalleNotaTransferencia]
 ADD CONSTRAINT [UQ_DetalleNT_NotaLote]
	UNIQUE NONCLUSTERED ([IdNotaTransferencia] ASC, [IdLoteProducto] ASC)
GO

ALTER TABLE [ConstanciaInternamiento]
 ADD CONSTRAINT [UQ_ConstanciaInternamiento_Numero]
	UNIQUE NONCLUSTERED ([NumeroConstancia] ASC)
GO

ALTER TABLE [OrdenEnvio]
 ADD CONSTRAINT [UQ_OrdenEnvio_Numero]
	UNIQUE NONCLUSTERED ([NumeroOrdenEnvio] ASC)
GO

ALTER TABLE [GuiaRemision]
 ADD CONSTRAINT [UQ_GuiaRemision_Numero]
	UNIQUE NONCLUSTERED ([NumeroGuia] ASC)
GO

ALTER TABLE [Proveedor]
 ADD CONSTRAINT [CK_Proveedor_Ruc]
	CHECK (LEN(Ruc) = 11 AND Ruc NOT LIKE N'%[^0-9]%')
GO

ALTER TABLE [FormaPago]
 ADD CONSTRAINT [CK_FormaPago_DiasCredito]
	CHECK (DiasCredito >= 0)
GO

ALTER TABLE [MateriaPrima]
 ADD CONSTRAINT [CK_MateriaPrima_StockMinimo]
	CHECK (StockMinimo >= 0.00)
GO

ALTER TABLE [MateriaPrima]
 ADD CONSTRAINT [CK_MateriaPrima_StockActual]
	CHECK (StockActual >= 0.00)
GO

ALTER TABLE [Silo]
 ADD CONSTRAINT [CK_Silo_Capacidad]
	CHECK (CapacidadToneladas > 0.00)
GO

ALTER TABLE [Silo]
 ADD CONSTRAINT [CK_Silo_StockActual]
	CHECK (StockActualToneladas >= 0.00 AND StockActualToneladas <= CapacidadToneladas)
GO

ALTER TABLE [Silo]
 ADD CONSTRAINT [CK_Silo_EstadoOperativo]
	CHECK (EstadoOperativo IN (N'OPERATIVO', N'MANTENIMIENTO', N'CLAUSURADO'))
GO

ALTER TABLE [UbicacionAlmacen]
 ADD CONSTRAINT [CK_UbicacionAlmacen_Capacidad]
	CHECK (CapacidadSacos > 0)
GO

ALTER TABLE [UbicacionAlmacen]
 ADD CONSTRAINT [CK_UbicacionAlmacen_Ocupados]
	CHECK (SacosOcupados >= 0 AND SacosOcupados <= CapacidadSacos)
GO

ALTER TABLE [Cliente]
 ADD CONSTRAINT [CK_Cliente_TipoDocumento]
	CHECK (TipoDocumento IN (N'RUC', N'DNI'))
GO

ALTER TABLE [Cliente]
 ADD CONSTRAINT [CK_Cliente_FormatoDocumento]
	CHECK ((TipoDocumento = N'RUC' AND LEN(NumeroDocumento) = 11 AND NumeroDocumento NOT LIKE N'%[^0-9]%') OR (TipoDocumento = N'DNI' AND LEN(NumeroDocumento) = 8 AND NumeroDocumento NOT LIKE N'%[^0-9]%'))
GO

ALTER TABLE [ProductoBalanceado]
 ADD CONSTRAINT [CK_ProductoBalanceado_Etapa]
	CHECK (EtapaNutricional IN (N'INICIO', N'CRECIMIENTO', N'ENGORDE', N'POSTURA', N'MANTENIMIENTO'))
GO

ALTER TABLE [ProductoBalanceado]
 ADD CONSTRAINT [CK_ProductoBalanceado_PesoSaco]
	CHECK (PesoSacoKg > 0)
GO

ALTER TABLE [ProductoBalanceado]
 ADD CONSTRAINT [CK_ProductoBalanceado_Precio]
	CHECK (PrecioPorTonelada > 0.00)
GO

ALTER TABLE [ProductoBalanceado]
 ADD CONSTRAINT [CK_ProductoBalanceado_Stock]
	CHECK (StockSacos >= 0)
GO

ALTER TABLE [Transportista]
 ADD CONSTRAINT [CK_Transportista_Ruc]
	CHECK (LEN(Ruc) = 11 AND Ruc NOT LIKE N'%[^0-9]%')
GO

ALTER TABLE [UnidadVehicular]
 ADD CONSTRAINT [CK_UnidadVehicular_Capacidad]
	CHECK (CapacidadToneladas > 0.00)
GO

ALTER TABLE [FormulaDetalle]
 ADD CONSTRAINT [CK_FormulaDetalle_Porcentaje]
	CHECK (Porcentaje > 0.00 AND Porcentaje <= 100.00)
GO

ALTER TABLE [OperarioProduccion]
 ADD CONSTRAINT [CK_OperarioProduccion_Dni]
	CHECK (LEN(Dni) = 8 AND Dni NOT LIKE N'%[^0-9]%')
GO

ALTER TABLE [OperarioProduccion]
 ADD CONSTRAINT [CK_OperarioProduccion_Turno]
	CHECK (TurnoHabitual IN (N'MAÑANA', N'TARDE', N'NOCHE'))
GO

ALTER TABLE [OrdenCompra]
 ADD CONSTRAINT [CK_OrdenCompra_Importe]
	CHECK (ImporteTotal > 0.00)
GO

ALTER TABLE [OrdenCompra]
 ADD CONSTRAINT [CK_OrdenCompra_Estado]
	CHECK (Estado IN (N'PENDIENTE', N'ENVIADA', N'ATENDIDA_PARCIAL', N'COMPLETADO', N'ANULADO'))
GO

ALTER TABLE [DetalleOrdenCompra]
 ADD CONSTRAINT [CK_DetalleOC_Cantidad]
	CHECK (CantidadToneladas > 0.00)
GO

ALTER TABLE [DetalleOrdenCompra]
 ADD CONSTRAINT [CK_DetalleOC_Recibida]
	CHECK (CantidadRecibidaToneladas >= 0.00 AND CantidadRecibidaToneladas <= CantidadToneladas)
GO

ALTER TABLE [DetalleOrdenCompra]
 ADD CONSTRAINT [CK_DetalleOC_Precio]
	CHECK (PrecioUnitario > 0.00)
GO

ALTER TABLE [DetalleOrdenCompra]
 ADD CONSTRAINT [CK_DetalleOC_Subtotal]
	CHECK (Subtotal > 0.00)
GO

ALTER TABLE [NotaIngreso]
 ADD CONSTRAINT [CK_NotaIngreso_Humedad]
	CHECK (PorcentajeHumedad >= 0.00 AND PorcentajeHumedad <= 100.00)
GO

ALTER TABLE [NotaIngreso]
 ADD CONSTRAINT [CK_NotaIngreso_Estado]
	CHECK (Estado IN (N'CONFIRMADO', N'RECHAZADO', N'ANULADO'))
GO

ALTER TABLE [NotaIngreso]
 ADD CONSTRAINT [CK_NotaIngreso_RechazoMotivo]
	CHECK (Estado <> N'RECHAZADO' OR ObservacionRechazo IS NOT NULL)
GO

ALTER TABLE [LoteMateriaPrima]
 ADD CONSTRAINT [CK_LoteMP_HumedadMaxima]
	CHECK (PorcentajeHumedad >= 0.00 AND PorcentajeHumedad <= 14.00)
GO

ALTER TABLE [LoteMateriaPrima]
 ADD CONSTRAINT [CK_LoteMP_Cantidad]
	CHECK (CantidadToneladas > 0.00)
GO

ALTER TABLE [LoteMateriaPrima]
 ADD CONSTRAINT [CK_LoteMP_Saldo]
	CHECK (SaldoDisponibleToneladas >= 0.00 AND SaldoDisponibleToneladas <= CantidadToneladas)
GO

ALTER TABLE [LoteMateriaPrima]
 ADD CONSTRAINT [CK_LoteMP_Estado]
	CHECK (Estado IN (N'ACTIVO', N'AGOTADO', N'ANULADO'))
GO

ALTER TABLE [PedidoVenta]
 ADD CONSTRAINT [CK_PedidoVenta_Sacos]
	CHECK (CantidadTotalSacos > 0)
GO

ALTER TABLE [PedidoVenta]
 ADD CONSTRAINT [CK_PedidoVenta_VolumenMinimo]
	CHECK ((Estado = N'RECHAZADO' AND VolumenTotalToneladas > 0.00 AND MotivoRechazo IS NOT NULL) OR (Estado <> N'RECHAZADO' AND VolumenTotalToneladas >= 1.00))
GO

ALTER TABLE [PedidoVenta]
 ADD CONSTRAINT [CK_PedidoVenta_Importe]
	CHECK (ImporteTotal > 0.00)
GO

ALTER TABLE [PedidoVenta]
 ADD CONSTRAINT [CK_PedidoVenta_Estado]
	CHECK (Estado IN (N'CONFIRMADO', N'COMPLETADO', N'RECHAZADO', N'ANULADO'))
GO

ALTER TABLE [DetallePedidoVenta]
 ADD CONSTRAINT [CK_DetallePV_Sacos]
	CHECK (CantidadSacos > 0)
GO

ALTER TABLE [DetallePedidoVenta]
 ADD CONSTRAINT [CK_DetallePV_PesoSaco]
	CHECK (PesoSacoKg > 0)
GO

ALTER TABLE [DetallePedidoVenta]
 ADD CONSTRAINT [CK_DetallePV_Toneladas]
	CHECK (CantidadToneladas > 0.00)
GO

ALTER TABLE [DetallePedidoVenta]
 ADD CONSTRAINT [CK_DetallePV_Precio]
	CHECK (PrecioPorTonelada > 0.00)
GO

ALTER TABLE [DetallePedidoVenta]
 ADD CONSTRAINT [CK_DetallePV_Subtotal]
	CHECK (Subtotal > 0.00)
GO

ALTER TABLE [OrdenFabricacion]
 ADD CONSTRAINT [CK_OrdenFabricacion_Volumen]
	CHECK (VolumenRequeridoToneladas >= 1.00)
GO

ALTER TABLE [OrdenFabricacion]
 ADD CONSTRAINT [CK_OrdenFabricacion_Sacos]
	CHECK (CantidadTotalSacos > 0)
GO

ALTER TABLE [OrdenFabricacion]
 ADD CONSTRAINT [CK_OrdenFabricacion_Estado]
	CHECK (Estado IN (N'PENDIENTE', N'CONFIRMADO', N'EN_PROCESO', N'COMPLETADO', N'ANULADO'))
GO

ALTER TABLE [SolicitudMateriaPrima]
 ADD CONSTRAINT [CK_SolicitudMP_Volumen]
	CHECK (VolumenObjetivoToneladas > 0.00)
GO

ALTER TABLE [SolicitudMateriaPrima]
 ADD CONSTRAINT [CK_SolicitudMP_Estado]
	CHECK (Estado IN (N'PENDIENTE', N'ATENDIDA', N'SIN_STOCK', N'ANULADO'))
GO

ALTER TABLE [DetalleSolicitudMateriaPrima]
 ADD CONSTRAINT [CK_DetalleSMP_Porcentaje]
	CHECK (PorcentajeFormula > 0.00 AND PorcentajeFormula <= 100.00)
GO

ALTER TABLE [DetalleSolicitudMateriaPrima]
 ADD CONSTRAINT [CK_DetalleSMP_Cantidad]
	CHECK (CantidadRequeridaToneladas > 0.00)
GO

ALTER TABLE [SalidaAbastecimiento]
 ADD CONSTRAINT [CK_SalidaAbastecimiento_Total]
	CHECK (TotalExtraidoToneladas >= 0.00)
GO

ALTER TABLE [SalidaAbastecimiento]
 ADD CONSTRAINT [CK_SalidaAbastecimiento_Estado]
	CHECK (Estado IN (N'COMPLETADO', N'ALERTA_FALTA_STOCK', N'ANULADO'))
GO

ALTER TABLE [DetalleSalidaAbastecimiento]
 ADD CONSTRAINT [CK_DetalleSalida_Cantidad]
	CHECK (CantidadExtraidaToneladas > 0.00)
GO

ALTER TABLE [LoteProducto]
 ADD CONSTRAINT [CK_LoteProducto_InsumosCompletos]
	CHECK (InsumosCompletos = 1)
GO

ALTER TABLE [LoteProducto]
 ADD CONSTRAINT [CK_LoteProducto_Temperatura]
	CHECK (TemperaturaPeletizado BETWEEN 80.00 AND 85.00)
GO

ALTER TABLE [LoteProducto]
 ADD CONSTRAINT [CK_LoteProducto_Sacos]
	CHECK (CantidadSacos > 0)
GO

ALTER TABLE [LoteProducto]
 ADD CONSTRAINT [CK_LoteProducto_Peso]
	CHECK (PesoTotalToneladas > 0.00)
GO

ALTER TABLE [LoteProducto]
 ADD CONSTRAINT [CK_LoteProducto_Estado]
	CHECK (Estado IN (N'COMPLETADO', N'ANULADO'))
GO

ALTER TABLE [ConsumoInsumoLote]
 ADD CONSTRAINT [CK_ConsumoLote_Cantidad]
	CHECK (CantidadConsumidaToneladas > 0.00)
GO

ALTER TABLE [NotaTransferencia]
 ADD CONSTRAINT [CK_NotaTransferencia_Sacos]
	CHECK (CantidadTotalSacos > 0)
GO

ALTER TABLE [NotaTransferencia]
 ADD CONSTRAINT [CK_NotaTransferencia_Recepcion]
	CHECK (EstadoRecepcionAlmacen IN (N'PENDIENTE', N'CONFORME', N'DISCONFORME'))
GO

ALTER TABLE [NotaTransferencia]
 ADD CONSTRAINT [CK_NotaTransferencia_DisconformidadObs]
	CHECK (EstadoRecepcionAlmacen <> N'DISCONFORME' OR ObservacionAlmacen IS NOT NULL)
GO

ALTER TABLE [NotaTransferencia]
 ADD CONSTRAINT [CK_NotaTransferencia_Estado]
	CHECK (Estado IN (N'PENDIENTE', N'CONFIRMADO', N'OBSERVADO', N'INTERNADO', N'ANULADO'))
GO

ALTER TABLE [DetalleNotaTransferencia]
 ADD CONSTRAINT [CK_DetalleNT_Sacos]
	CHECK (CantidadSacos > 0)
GO

ALTER TABLE [ConstanciaInternamiento]
 ADD CONSTRAINT [CK_ConstanciaInternamiento_Sacos]
	CHECK (CantidadSacos > 0)
GO

ALTER TABLE [ConstanciaInternamiento]
 ADD CONSTRAINT [CK_ConstanciaInternamiento_Estado]
	CHECK (Estado IN (N'CONFIRMADO', N'COMPROMETIDO', N'COMPLETADO', N'ANULADO'))
GO

ALTER TABLE [OrdenEnvio]
 ADD CONSTRAINT [CK_OrdenEnvio_Tarifa]
	CHECK (TarifaFlete >= 0.00)
GO

ALTER TABLE [OrdenEnvio]
 ADD CONSTRAINT [CK_OrdenEnvio_Estado]
	CHECK (Estado IN (N'CONFIRMADO', N'POSTERGADO', N'EN_RUTA', N'COMPLETADO', N'ANULADO'))
GO

ALTER TABLE [OrdenEnvio]
 ADD CONSTRAINT [CK_OrdenEnvio_IntegridadSegunEstado]
	CHECK ((Estado = N'POSTERGADO' AND MotivoPostergacion IS NOT NULL) OR (Estado <> N'POSTERGADO' AND IdConstancia IS NOT NULL AND IdTransportista IS NOT NULL AND IdUnidadVehicular IS NOT NULL AND TarifaFlete > 0.00))
GO

ALTER TABLE [GuiaRemision]
 ADD CONSTRAINT [CK_GuiaRemision_SacosGuia]
	CHECK (CantidadSacosGuia > 0)
GO

ALTER TABLE [GuiaRemision]
 ADD CONSTRAINT [CK_GuiaRemision_Fisica]
	CHECK (CantidadFisicaValidada >= 0)
GO

ALTER TABLE [GuiaRemision]
 ADD CONSTRAINT [CK_GuiaRemision_CoincidenciaSalida]
	CHECK (SalidaAutorizada = 0 OR CantidadFisicaValidada = CantidadSacosGuia)
GO

ALTER TABLE [GuiaRemision]
 ADD CONSTRAINT [CK_GuiaRemision_Estado]
	CHECK (Estado IN (N'PENDIENTE', N'CONFIRMADO', N'COMPLETADO', N'ANULADO'))
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_FormulaNutricional_ProductoActivo]
	ON [FormulaNutricional] ([IdProducto] ASC)
	WHERE Estado = 1
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_OrdenFabricacion_PedidoActivo]
	ON [OrdenFabricacion] ([IdPedidoVenta] ASC)
	WHERE Estado <> N'ANULADO'
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_ConstanciaInternamiento_NotaActiva]
	ON [ConstanciaInternamiento] ([IdNotaTransferencia] ASC)
	WHERE Estado <> N'ANULADO'
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_OrdenEnvio_ConstanciaActiva]
	ON [OrdenEnvio] ([IdConstancia] ASC)
	WHERE IdConstancia IS NOT NULL AND Estado IN (N'CONFIRMADO', N'EN_RUTA', N'COMPLETADO')
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_GuiaRemision_OrdenEnvioActiva]
	ON [GuiaRemision] ([IdOrdenEnvio] ASC)
	WHERE Estado <> N'ANULADO'
GO

CREATE NONCLUSTERED INDEX [IX_LoteMateriaPrima_FIFO]
	ON [LoteMateriaPrima] ([IdMateriaPrima] ASC, [Estado] ASC, [FechaIngreso] ASC, [IdLoteMP] ASC)
	INCLUDE ([IdSilo], [SaldoDisponibleToneladas], [CantidadToneladas], [CodigoLoteMP], [PorcentajeHumedad], [GuiaProveedor])
GO

CREATE NONCLUSTERED INDEX [IX_LoteMateriaPrima_Silo]
	ON [LoteMateriaPrima] ([IdSilo] ASC, [Estado] ASC, [FechaIngreso] ASC)
	INCLUDE ([IdMateriaPrima], [SaldoDisponibleToneladas], [CodigoLoteMP])
GO

CREATE NONCLUSTERED INDEX [IX_OrdenCompra_Filtros]
	ON [OrdenCompra] ([FechaEmision] DESC, [IdProveedor] ASC, [Estado] ASC)
	INCLUDE ([NumeroOrden], [IdFormaPago], [ImporteTotal])
GO

CREATE NONCLUSTERED INDEX [IX_NotaIngreso_OrdenEstado]
	ON [NotaIngreso] ([IdOrdenCompra] ASC, [Estado] ASC, [FechaIngreso] DESC)
GO

CREATE NONCLUSTERED INDEX [IX_PedidoVenta_Filtros]
	ON [PedidoVenta] ([FechaPedido] DESC, [IdCliente] ASC, [Estado] ASC)
	INCLUDE ([NumeroPedido], [FechaLimiteEntrega], [VolumenTotalToneladas], [ImporteTotal], [CantidadTotalSacos])
GO

CREATE NONCLUSTERED INDEX [IX_OrdenFabricacion_Filtros]
	ON [OrdenFabricacion] ([Estado] ASC, [FechaLimiteEntrega] ASC)
	INCLUDE ([NumeroOrdenFab], [IdPedidoVenta], [VolumenRequeridoToneladas], [CantidadTotalSacos])
GO

CREATE NONCLUSTERED INDEX [IX_SolicitudMP_OrdenEstado]
	ON [SolicitudMateriaPrima] ([IdOrdenFabricacion] ASC, [Estado] ASC)
GO

CREATE NONCLUSTERED INDEX [IX_SalidaAbastecimiento_SolicitudEstado]
	ON [SalidaAbastecimiento] ([IdSolicitudMP] ASC, [Estado] ASC, [FechaSalida] DESC)
GO

CREATE NONCLUSTERED INDEX [IX_LoteProducto_Filtros]
	ON [LoteProducto] ([FechaElaboracion] DESC, [IdProducto] ASC, [Estado] ASC)
	INCLUDE ([CodigoLote], [IdOrdenFabricacion], [TemperaturaPeletizado], [CantidadSacos], [PesoTotalToneladas])
GO

CREATE NONCLUSTERED INDEX [IX_NotaTransferencia_Filtros]
	ON [NotaTransferencia] ([FechaEmision] DESC, [EstadoRecepcionAlmacen] ASC, [Estado] ASC)
	INCLUDE ([NumeroNota], [CantidadTotalSacos])
GO

CREATE NONCLUSTERED INDEX [IX_ConstanciaInternamiento_Disponibles]
	ON [ConstanciaInternamiento] ([Estado] ASC, [FechaInternamiento] DESC)
	INCLUDE ([NumeroConstancia], [IdNotaTransferencia], [IdUbicacion], [CantidadSacos])
GO

CREATE NONCLUSTERED INDEX [IX_OrdenEnvio_Filtros]
	ON [OrdenEnvio] ([FechaProgramacion] DESC, [IdTransportista] ASC, [IdPedidoVenta] ASC, [Estado] ASC)
	INCLUDE ([NumeroOrdenEnvio], [IdConstancia], [IdUnidadVehicular], [TarifaFlete])
GO

CREATE NONCLUSTERED INDEX [IX_GuiaRemision_OrdenEstado]
	ON [GuiaRemision] ([IdOrdenEnvio] ASC, [Estado] ASC, [SalidaAutorizada] ASC)
	INCLUDE ([NumeroGuia], [CantidadSacosGuia], [CantidadFisicaValidada], [CodigoCargoEntrega])
GO

ALTER TABLE [UnidadVehicular] ADD CONSTRAINT [FK_UnidadVehicular_Transportista]
	FOREIGN KEY ([IdTransportista]) REFERENCES [Transportista] ([IdTransportista]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [FormulaNutricional] ADD CONSTRAINT [FK_FormulaNutricional_Producto]
	FOREIGN KEY ([IdProducto]) REFERENCES [ProductoBalanceado] ([IdProducto]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [FormulaDetalle] ADD CONSTRAINT [FK_FormulaDetalle_Formula]
	FOREIGN KEY ([IdFormula]) REFERENCES [FormulaNutricional] ([IdFormula]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [FormulaDetalle] ADD CONSTRAINT [FK_FormulaDetalle_MateriaPrima]
	FOREIGN KEY ([IdMateriaPrima]) REFERENCES [MateriaPrima] ([IdMateriaPrima]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [OrdenCompra] ADD CONSTRAINT [FK_OrdenCompra_Proveedor]
	FOREIGN KEY ([IdProveedor]) REFERENCES [Proveedor] ([IdProveedor]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [OrdenCompra] ADD CONSTRAINT [FK_OrdenCompra_FormaPago]
	FOREIGN KEY ([IdFormaPago]) REFERENCES [FormaPago] ([IdFormaPago]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleOrdenCompra] ADD CONSTRAINT [FK_DetalleOC_OrdenCompra]
	FOREIGN KEY ([IdOrdenCompra]) REFERENCES [OrdenCompra] ([IdOrdenCompra]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleOrdenCompra] ADD CONSTRAINT [FK_DetalleOC_MateriaPrima]
	FOREIGN KEY ([IdMateriaPrima]) REFERENCES [MateriaPrima] ([IdMateriaPrima]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [NotaIngreso] ADD CONSTRAINT [FK_NotaIngreso_OrdenCompra]
	FOREIGN KEY ([IdOrdenCompra]) REFERENCES [OrdenCompra] ([IdOrdenCompra]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [LoteMateriaPrima] ADD CONSTRAINT [FK_LoteMP_NotaIngreso]
	FOREIGN KEY ([IdNotaIngreso]) REFERENCES [NotaIngreso] ([IdNotaIngreso]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [LoteMateriaPrima] ADD CONSTRAINT [FK_LoteMP_MateriaPrima]
	FOREIGN KEY ([IdMateriaPrima]) REFERENCES [MateriaPrima] ([IdMateriaPrima]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [LoteMateriaPrima] ADD CONSTRAINT [FK_LoteMP_Silo]
	FOREIGN KEY ([IdSilo]) REFERENCES [Silo] ([IdSilo]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [PedidoVenta] ADD CONSTRAINT [FK_PedidoVenta_Cliente]
	FOREIGN KEY ([IdCliente]) REFERENCES [Cliente] ([IdCliente]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetallePedidoVenta] ADD CONSTRAINT [FK_DetallePV_PedidoVenta]
	FOREIGN KEY ([IdPedidoVenta]) REFERENCES [PedidoVenta] ([IdPedidoVenta]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetallePedidoVenta] ADD CONSTRAINT [FK_DetallePV_Producto]
	FOREIGN KEY ([IdProducto]) REFERENCES [ProductoBalanceado] ([IdProducto]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [OrdenFabricacion] ADD CONSTRAINT [FK_OrdenFabricacion_PedidoVenta]
	FOREIGN KEY ([IdPedidoVenta]) REFERENCES [PedidoVenta] ([IdPedidoVenta]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [SolicitudMateriaPrima] ADD CONSTRAINT [FK_SolicitudMP_OrdenFabricacion]
	FOREIGN KEY ([IdOrdenFabricacion]) REFERENCES [OrdenFabricacion] ([IdOrdenFabricacion]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [SolicitudMateriaPrima] ADD CONSTRAINT [FK_SolicitudMP_Formula]
	FOREIGN KEY ([IdFormula]) REFERENCES [FormulaNutricional] ([IdFormula]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleSolicitudMateriaPrima] ADD CONSTRAINT [FK_DetalleSMP_Solicitud]
	FOREIGN KEY ([IdSolicitudMP]) REFERENCES [SolicitudMateriaPrima] ([IdSolicitudMP]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleSolicitudMateriaPrima] ADD CONSTRAINT [FK_DetalleSMP_MateriaPrima]
	FOREIGN KEY ([IdMateriaPrima]) REFERENCES [MateriaPrima] ([IdMateriaPrima]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [SalidaAbastecimiento] ADD CONSTRAINT [FK_SalidaAbastecimiento_SolicitudMP]
	FOREIGN KEY ([IdSolicitudMP]) REFERENCES [SolicitudMateriaPrima] ([IdSolicitudMP]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleSalidaAbastecimiento] ADD CONSTRAINT [FK_DetalleSalida_Salida]
	FOREIGN KEY ([IdSalida]) REFERENCES [SalidaAbastecimiento] ([IdSalida]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleSalidaAbastecimiento] ADD CONSTRAINT [FK_DetalleSalida_LoteMP]
	FOREIGN KEY ([IdLoteMP]) REFERENCES [LoteMateriaPrima] ([IdLoteMP]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleSalidaAbastecimiento] ADD CONSTRAINT [FK_DetalleSalida_MateriaPrima]
	FOREIGN KEY ([IdMateriaPrima]) REFERENCES [MateriaPrima] ([IdMateriaPrima]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleSalidaAbastecimiento] ADD CONSTRAINT [FK_DetalleSalida_Silo]
	FOREIGN KEY ([IdSilo]) REFERENCES [Silo] ([IdSilo]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [LoteProducto] ADD CONSTRAINT [FK_LoteProducto_OrdenFabricacion]
	FOREIGN KEY ([IdOrdenFabricacion]) REFERENCES [OrdenFabricacion] ([IdOrdenFabricacion]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [LoteProducto] ADD CONSTRAINT [FK_LoteProducto_Salida]
	FOREIGN KEY ([IdSalida]) REFERENCES [SalidaAbastecimiento] ([IdSalida]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [LoteProducto] ADD CONSTRAINT [FK_LoteProducto_Producto]
	FOREIGN KEY ([IdProducto]) REFERENCES [ProductoBalanceado] ([IdProducto]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [LoteProducto] ADD CONSTRAINT [FK_LoteProducto_Operario]
	FOREIGN KEY ([IdOperario]) REFERENCES [OperarioProduccion] ([IdOperario]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [ConsumoInsumoLote] ADD CONSTRAINT [FK_ConsumoLote_LoteProducto]
	FOREIGN KEY ([IdLoteProducto]) REFERENCES [LoteProducto] ([IdLoteProducto]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [ConsumoInsumoLote] ADD CONSTRAINT [FK_ConsumoLote_DetalleSalida]
	FOREIGN KEY ([IdDetalleSalida]) REFERENCES [DetalleSalidaAbastecimiento] ([IdDetalleSalida]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [ConsumoInsumoLote] ADD CONSTRAINT [FK_ConsumoLote_LoteMP]
	FOREIGN KEY ([IdLoteMP]) REFERENCES [LoteMateriaPrima] ([IdLoteMP]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [ConsumoInsumoLote] ADD CONSTRAINT [FK_ConsumoLote_MateriaPrima]
	FOREIGN KEY ([IdMateriaPrima]) REFERENCES [MateriaPrima] ([IdMateriaPrima]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleNotaTransferencia] ADD CONSTRAINT [FK_DetalleNT_NotaTransferencia]
	FOREIGN KEY ([IdNotaTransferencia]) REFERENCES [NotaTransferencia] ([IdNotaTransferencia]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [DetalleNotaTransferencia] ADD CONSTRAINT [FK_DetalleNT_LoteProducto]
	FOREIGN KEY ([IdLoteProducto]) REFERENCES [LoteProducto] ([IdLoteProducto]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [ConstanciaInternamiento] ADD CONSTRAINT [FK_ConstanciaInternamiento_Nota]
	FOREIGN KEY ([IdNotaTransferencia]) REFERENCES [NotaTransferencia] ([IdNotaTransferencia]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [ConstanciaInternamiento] ADD CONSTRAINT [FK_ConstanciaInternamiento_Ubicacion]
	FOREIGN KEY ([IdUbicacion]) REFERENCES [UbicacionAlmacen] ([IdUbicacion]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [OrdenEnvio] ADD CONSTRAINT [FK_OrdenEnvio_PedidoVenta]
	FOREIGN KEY ([IdPedidoVenta]) REFERENCES [PedidoVenta] ([IdPedidoVenta]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [OrdenEnvio] ADD CONSTRAINT [FK_OrdenEnvio_Constancia]
	FOREIGN KEY ([IdConstancia]) REFERENCES [ConstanciaInternamiento] ([IdConstancia]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [OrdenEnvio] ADD CONSTRAINT [FK_OrdenEnvio_Transportista]
	FOREIGN KEY ([IdTransportista]) REFERENCES [Transportista] ([IdTransportista]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [OrdenEnvio] ADD CONSTRAINT [FK_OrdenEnvio_UnidadVehicular]
	FOREIGN KEY ([IdUnidadVehicular]) REFERENCES [UnidadVehicular] ([IdUnidadVehicular]) ON DELETE No Action ON UPDATE No Action
GO

ALTER TABLE [GuiaRemision] ADD CONSTRAINT [FK_GuiaRemision_OrdenEnvio]
	FOREIGN KEY ([IdOrdenEnvio]) REFERENCES [OrdenEnvio] ([IdOrdenEnvio]) ON DELETE No Action ON UPDATE No Action
GO
