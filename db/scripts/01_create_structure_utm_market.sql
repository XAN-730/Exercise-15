-- =================================================================================================
-- Script: 01_create_structure_utm_market.sql
-- Description: Creates the initial table structure for the UTMMRKT database.
-- Author: Gemini CLI
-- Date: 2026-02-19
-- =================================================================================================

-- Set recommended options for performance and error handling.
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Ensure the script operates within the context of the correct database.
USE UTMMRKT;
GO

-- =================================================================================================
-- Table: Producto
-- Description: Stores product information, including inventory and pricing.
-- =================================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Producto (
        -- Core Fields
        ProductoID INT IDENTITY(1,1) NOT NULL,
        Nombre NVARCHAR(100) NOT NULL,
        SKU VARCHAR(20) NOT NULL,
        Marca NVARCHAR(50) NULL,
        Precio DECIMAL(19,4) NOT NULL,
        Stock INT NOT NULL,

        -- Constraints
        CONSTRAINT PK_Producto PRIMARY KEY CLUSTERED (ProductoID ASC),
        CONSTRAINT UQ_Producto_SKU UNIQUE (SKU),

        -- Business Rule: Price and stock cannot be negative.
        CONSTRAINT CK_Producto_Precio_NonNegative CHECK (Precio >= 0),
        CONSTRAINT CK_Producto_Stock_NonNegative CHECK (Stock >= 0)
    );
END
GO

-- =================================================================================================
-- Table: Cliente
-- Description: Stores customer identity and loyalty information.
-- =================================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cliente]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Cliente (
        ClienteID  INT           NOT NULL PRIMARY KEY IDENTITY,
        NombreCompleto    NVARCHAR(100) NOT NULL,
        Email       NVARCHAR(150) NOT NULL UNIQUE,
        EsActivo    BIT           NOT NULL DEFAULT 1
    );
END
GO

-- =================================================================================================
-- Table: Venta
-- Description: Header table for sales transactions.
-- =================================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Venta (
        -- Core Fields
        VentaID INT IDENTITY(1,1) NOT NULL,
        ClienteID INT NULL,
        Folio VARCHAR(20) NOT NULL,
        FechaVenta DATETIME NOT NULL DEFAULT GETDATE(),
        TotalArticulos INT NOT NULL,
        TotalVenta DECIMAL(19,4) NOT NULL,
        Estatus TINYINT NOT NULL,

        -- Constraints
        CONSTRAINT PK_Venta PRIMARY KEY CLUSTERED (VentaID ASC),
        CONSTRAINT UQ_Venta_Folio UNIQUE (Folio),

        -- Relationships
        CONSTRAINT FK_Venta_Cliente FOREIGN KEY (ClienteID)
            REFERENCES dbo.Cliente (ClienteID),

        -- Business Rule: Estatus acts as an enumeration.
        -- 1: Pendiente (Pending)
        -- 2: Completada (Completed)
        -- 3: Cancelada (Cancelled)
        CONSTRAINT CK_Venta_Estatus CHECK (Estatus IN (1, 2, 3))
    );
END
GO

-- =================================================================================================
-- Table: DetalleVenta
-- Description: Detail table for sales, linking products to a specific sale (line items).
-- =================================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.DetalleVenta (
        -- Core Fields
        DetalleID INT IDENTITY(1,1) NOT NULL,
        VentaID INT NOT NULL,
        ProductoID INT NOT NULL,
        PrecioUnitario DECIMAL(19,4) NOT NULL,
        Cantidad INT NOT NULL,
        TotalDetalle AS (PrecioUnitario * Cantidad), -- Computed column for line total

        -- Constraints
        CONSTRAINT PK_DetalleVenta PRIMARY KEY CLUSTERED (DetalleID ASC),

        -- Relationships
        CONSTRAINT FK_DetalleVenta_Venta FOREIGN KEY (VentaID)
            REFERENCES dbo.Venta (VentaID),
        
        CONSTRAINT FK_DetalleVenta_Producto FOREIGN KEY (ProductoID)
            REFERENCES dbo.Producto (ProductoID),

        -- Business Rules
        CONSTRAINT CK_DetalleVenta_PrecioUnitario_NonNegative CHECK (PrecioUnitario >= 0),
        CONSTRAINT CK_DetalleVenta_Cantidad_Positive CHECK (Cantidad > 0)
    );
END
GO

PRINT 'Script 01_create_structure_utm_market.sql executed successfully.';
PRINT 'Database structure created with the following security and integrity features:';
PRINT '- Primary Keys enforce entity integrity.';
PRINT '- Foreign Keys maintain referential integrity between tables.';
PRINT '- UNIQUE constraints prevent duplicate SKU and Folio numbers.';
PRINT '- CHECK constraints enforce business rules (non-negative values, status enumeration).';
GO
