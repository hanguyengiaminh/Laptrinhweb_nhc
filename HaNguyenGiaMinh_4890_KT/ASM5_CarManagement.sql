CREATE DATABASE ASM5_CarManagement;
GO
USE ASM5_CarManagement;
GO

CREATE TABLE Branch (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL,
    country NVARCHAR(100) NOT NULL
);

CREATE TABLE GasCar (
    id INT IDENTITY(1,1) PRIMARY KEY,
    fuel_eff FLOAT NOT NULL,                -- L/100km
    model NVARCHAR(100) NOT NULL,
    branch_id INT NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    ImageUrl NVARCHAR(500) NULL,
    FOREIGN KEY (branch_id) REFERENCES Branch(id)
);

CREATE TABLE ElectricCar (
    id INT IDENTITY(1,1) PRIMARY KEY,
    battery FLOAT NOT NULL,                 -- kWh
    range_km INT NOT NULL,                  -- km
    model NVARCHAR(100) NOT NULL,
    branch_id INT NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    ImageUrl NVARCHAR(500) NULL,
    FOREIGN KEY (branch_id) REFERENCES Branch(id)
);


USE ASM5_CarManagement;
GO

-- Branch
SET IDENTITY_INSERT dbo.Branch ON;
INSERT [dbo].[Branch] ([id], [name], [country]) VALUES (1, N'Toyota', N'Nhật Bản');
INSERT [dbo].[Branch] ([id], [name], [country]) VALUES (2, N'VinFast', N'Việt Nam');
SET IDENTITY_INSERT dbo.Branch OFF;
GO

SET IDENTITY_INSERT dbo.GasCar ON;
INSERT [dbo].[GasCar] ([id], [fuel_eff], [model], [branch_id], [price], [ImageUrl])
VALUES (1, 6, N'Toyota Corolla', 1, CAST(12000.00 AS Decimal(10, 2)),
N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT_2Zho88Ax2eMPlyzi5m74Lqv014sdIJhlUg&s');
SET IDENTITY_INSERT dbo.GasCar OFF;

-- ElectricCar
SET IDENTITY_INSERT dbo.ElectricCar ON;
INSERT [dbo].[ElectricCar] ([id], [battery], [range_km], [model], [branch_id], [price], [ImageUrl])
VALUES (1, 71, 405, N'Toyota bZ4X', 1, CAST(42000.00 AS Decimal(10, 2)),
N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ-9a3y7mU00ZX_c3W5fn4VpigiNtetVb9xPQ&s');

INSERT [dbo].[ElectricCar] ([id], [battery], [range_km], [model], [branch_id], [price], [ImageUrl])
VALUES (2, 37, 300, N'VF5', 2, CAST(18930.00 AS Decimal(10, 2)),
N'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSU8sOwL2DV86Slyci6ow1FjHcE_FizvexF3Q&sv');
SET IDENTITY_INSERT dbo.ElectricCar OFF;
GO