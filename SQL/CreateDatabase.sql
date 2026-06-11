-- Create Neztam Web Application Database
CREATE DATABASE [NeztamDb];
GO

USE [NeztamDb];
GO

-- Create Users Table (for ASP.NET Identity)
CREATE TABLE [dbo].[AspNetUsers] (
    [Id] NVARCHAR(450) NOT NULL,
    [UserName] NVARCHAR(256),
    [NormalizedUserName] NVARCHAR(256),
    [Email] NVARCHAR(256),
    [NormalizedEmail] NVARCHAR(256),
    [EmailConfirmed] BIT NOT NULL,
    [PasswordHash] NVARCHAR(MAX),
    [SecurityStamp] NVARCHAR(MAX),
    [ConcurrencyStamp] NVARCHAR(MAX),
    [PhoneNumber] NVARCHAR(MAX),
    [PhoneNumberConfirmed] BIT NOT NULL,
    [TwoFactorEnabled] BIT NOT NULL,
    [LockoutEnd] DATETIMEOFFSET,
    [LockoutEnabled] BIT NOT NULL,
    [AccessFailedCount] INT NOT NULL,
    [FirstName] NVARCHAR(100),
    [LastName] NVARCHAR(100),
    [CreatedAt] DATETIME2 DEFAULT GETUTCDATE(),
    [IsActive] BIT DEFAULT 1,
    PRIMARY KEY ([Id])
);
GO

-- Create Products Table
CREATE TABLE [dbo].[Products] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Name] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(500),
    [Price] DECIMAL(10, 2) NOT NULL,
    [Quantity] INT NOT NULL,
    [SKU] NVARCHAR(50) NOT NULL UNIQUE,
    [CreatedAt] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 DEFAULT GETUTCDATE()
);
GO

-- Create Orders Table
CREATE TABLE [dbo].[Orders] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [UserId] NVARCHAR(450) NOT NULL,
    [OrderDate] DATETIME2 DEFAULT GETUTCDATE(),
    [TotalAmount] DECIMAL(10, 2) NOT NULL,
    [Status] NVARCHAR(50) DEFAULT 'Pending',
    [DeliveryAddress] NVARCHAR(500),
    [DeliveryDate] DATETIME2,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE RESTRICT
);
GO

-- Create OrderDetails Table
CREATE TABLE [dbo].[OrderDetails] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [OrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    [UnitPrice] DECIMAL(10, 2) NOT NULL,
    [TotalPrice] DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([Id]) ON DELETE RESTRICT
);
GO

-- Create Indexes
CREATE INDEX [IX_Orders_UserId] ON [dbo].[Orders]([UserId]);
CREATE INDEX [IX_OrderDetails_OrderId] ON [dbo].[OrderDetails]([OrderId]);
CREATE INDEX [IX_OrderDetails_ProductId] ON [dbo].[OrderDetails]([ProductId]);
CREATE INDEX [IX_Products_SKU] ON [dbo].[Products]([SKU]);
GO

-- Create Database Views

-- View: Product Sales Summary
CREATE VIEW [dbo].[vw_ProductSales] AS
SELECT
    p.[Id] AS ProductId,
    p.[Name] AS ProductName,
    p.[Price],
    ISNULL(SUM(od.[Quantity]), 0) AS TotalSold,
    ISNULL(SUM(od.[TotalPrice]), 0) AS TotalRevenue
FROM [dbo].[Products] p
LEFT JOIN [dbo].[OrderDetails] od ON p.[Id] = od.[ProductId]
GROUP BY p.[Id], p.[Name], p.[Price];
GO

-- View: Order Summary
CREATE VIEW [dbo].[vw_OrderSummary] AS
SELECT
    o.[Id] AS OrderId,
    o.[OrderDate],
    o.[TotalAmount],
    o.[Status],
    u.[FirstName] + ' ' + u.[LastName] AS CustomerName,
    COUNT(od.[Id]) AS ItemCount,
    o.[DeliveryAddress],
    o.[DeliveryDate]
FROM [dbo].[Orders] o
INNER JOIN [dbo].[AspNetUsers] u ON o.[UserId] = u.[Id]
LEFT JOIN [dbo].[OrderDetails] od ON o.[Id] = od.[OrderId]
GROUP BY o.[Id], o.[OrderDate], o.[TotalAmount], o.[Status], 
         u.[FirstName], u.[LastName], o.[DeliveryAddress], o.[DeliveryDate];
GO

-- View: Customer Orders
CREATE VIEW [dbo].[vw_CustomerOrders] AS
SELECT
    u.[Id] AS UserId,
    u.[UserName],
    u.[Email],
    u.[FirstName] + ' ' + u.[LastName] AS FullName,
    COUNT(o.[Id]) AS TotalOrders,
    ISNULL(SUM(o.[TotalAmount]), 0) AS TotalSpent,
    MAX(o.[OrderDate]) AS LastOrderDate,
    u.[CreatedAt] AS MemberSince
FROM [dbo].[AspNetUsers] u
LEFT JOIN [dbo].[Orders] o ON u.[Id] = o.[UserId]
WHERE u.[IsActive] = 1
GROUP BY u.[Id], u.[UserName], u.[Email], u.[FirstName], u.[LastName], u.[CreatedAt];
GO
