USE [ASM5]
GO

IF OBJECT_ID('dbo.Product', 'U') IS NOT NULL
    DROP TABLE dbo.Product
GO

IF OBJECT_ID('dbo.Category', 'U') IS NOT NULL
    DROP TABLE dbo.Category
GO

CREATE TABLE [dbo].[Category](
    [CategoryId] INT IDENTITY(1,1) NOT NULL,
    [CategoryName] NVARCHAR(50) NOT NULL,
    [Description] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Category] PRIMARY KEY CLUSTERED ([CategoryId] ASC)
)
GO

CREATE TABLE [dbo].[Product](
    [ProductID] INT IDENTITY(1,1) NOT NULL,
    [ProductName] NVARCHAR(100) NOT NULL,
    [Price] DECIMAL(18,2) NOT NULL,
    [Quantity] INT NOT NULL,
    [CategoryId] INT NULL,
    [Description] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Product] PRIMARY KEY CLUSTERED ([ProductID] ASC)
)
GO

ALTER TABLE [dbo].[Product]
ADD CONSTRAINT [FK_Product_Category]
FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Category]([CategoryId])
GO
USE [ASM5]
GO

INSERT INTO Category (CategoryName, Description)
VALUES 
(N'Điện thoại', N'Các loại điện thoại'),
(N'Laptop', N'Các loại máy tính xách tay'),
(N'Phụ kiện', N'Các phụ kiện điện tử')
GO

INSERT INTO Product (ProductName, Price, Quantity, CategoryId, Description)
VALUES
(N'iPhone 15', 25000000, 10, 1, N'Điện thoại Apple'),
(N'Samsung S24', 22000000, 8, 1, N'Điện thoại Samsung'),
(N'Dell XPS 13', 32000000, 5, 2, N'Laptop Dell cao cấp'),
(N'Chuột Logitech', 500000, 20, 3, N'Chuột không dây')
GO