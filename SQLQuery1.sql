-- ============================================================
-- Agricultural Export Management System - Database Script
-- Run this script in SQL Server Management Studio (SSMS)
-- ============================================================

USE master;
GO

-- Create database if it does not exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AgriculturalExportDB')
BEGIN
    CREATE DATABASE AgriculturalExportDB;
END
GO

USE AgriculturalExportDB;
GO

-- ============================================================
-- DROP TABLES (for clean re-run)
-- ============================================================
IF OBJECT_ID('Shipments', 'U') IS NOT NULL DROP TABLE Shipments;
IF OBJECT_ID('Orders', 'U') IS NOT NULL DROP TABLE Orders;
IF OBJECT_ID('Inventory', 'U') IS NOT NULL DROP TABLE Inventory;
IF OBJECT_ID('Customers', 'U') IS NOT NULL DROP TABLE Customers;
IF OBJECT_ID('Farmers', 'U') IS NOT NULL DROP TABLE Farmers;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

-- ============================================================
-- USERS TABLE
-- ============================================================
CREATE TABLE Users (
    UserID   INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Username VARCHAR(50)  NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    Phone    VARCHAR(20),
    Role     VARCHAR(20)  NOT NULL  -- Admin, Farmer, Customer, Employee
);
GO

-- ============================================================
-- FARMERS TABLE
-- ============================================================
CREATE TABLE Farmers (
    FarmerID    INT IDENTITY(1,1) PRIMARY KEY,
    UserID      INT REFERENCES Users(UserID),
    Name        VARCHAR(100) NOT NULL,
    Phone       VARCHAR(20),
    ProductType VARCHAR(100)
);
GO

-- ============================================================
-- CUSTOMERS TABLE
-- ============================================================
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    UserID     INT REFERENCES Users(UserID),
    Name       VARCHAR(100) NOT NULL,
    Country    VARCHAR(100),
    Phone      VARCHAR(20)
);
GO

-- ============================================================
-- INVENTORY TABLE
-- ============================================================
CREATE TABLE Inventory (
    ProductID   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName VARCHAR(100) NOT NULL,
    Quantity    INT          NOT NULL DEFAULT 0,
    FarmerID    INT REFERENCES Farmers(FarmerID),
    DateAdded   DATE         NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- ORDERS TABLE
-- ============================================================
CREATE TABLE Orders (
    OrderID    INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT REFERENCES Customers(CustomerID),
    ProductID  INT REFERENCES Inventory(ProductID),
    Quantity   INT NOT NULL,
    OrderDate  DATETIME NOT NULL DEFAULT GETDATE(),
    Status     VARCHAR(50) NOT NULL DEFAULT 'Pending'
);
GO

-- ============================================================
-- SHIPMENTS TABLE
-- ============================================================
CREATE TABLE Shipments (
    ShipmentID     INT IDENTITY(1,1) PRIMARY KEY,
    OrderID        INT REFERENCES Orders(OrderID),
    ShipmentMethod VARCHAR(50) NOT NULL,  -- Air, Sea, Land
    Status         VARCHAR(50) NOT NULL DEFAULT 'Pending',  -- Pending, Shipped, Delivered
    LastUpdated    DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- DEFAULT ADMIN ACCOUNT
-- Username: admin | Password: admin123
-- ============================================================
INSERT INTO Users (FullName, Username, Password, Phone, Role)
VALUES ('System Administrator', 'admin', 'admin123', '0000000000', 'Admin');
GO

-- ============================================================
-- SAMPLE DATA
-- ============================================================

-- Sample Farmer User
INSERT INTO Users (FullName, Username, Password, Phone, Role)
VALUES ('Ahmed Al-Rashid', 'farmer1', 'farmer123', '0501234567', 'Farmer');

INSERT INTO Farmers (UserID, Name, Phone, ProductType)
VALUES (2, 'Ahmed Al-Rashid', '0501234567', 'Grains & Vegetables');

-- Sample Customer User
INSERT INTO Users (FullName, Username, Password, Phone, Role)
VALUES ('Sarah Johnson', 'customer1', 'cust123', '0559876543', 'Customer');

INSERT INTO Customers (UserID, Name, Country, Phone)
VALUES (3, 'Sarah Johnson', 'United States', '0559876543');

-- Sample Employee User
INSERT INTO Users (FullName, Username, Password, Phone, Role)
VALUES ('Mohammed Hassan', 'employee1', 'emp123', '0521112233', 'Employee');

-- Sample Inventory
INSERT INTO Inventory (ProductName, Quantity, FarmerID, DateAdded)
VALUES ('Wheat', 500, 1, GETDATE());

INSERT INTO Inventory (ProductName, Quantity, FarmerID, DateAdded)
VALUES ('Tomatoes', 200, 1, GETDATE());

INSERT INTO Inventory (ProductName, Quantity, FarmerID, DateAdded)
VALUES ('Dates', 350, 1, GETDATE());

-- Sample Order
INSERT INTO Orders (CustomerID, ProductID, Quantity, OrderDate, Status)
VALUES (1, 1, 50, GETDATE(), 'Pending');

-- Sample Shipment
INSERT INTO Shipments (OrderID, ShipmentMethod, Status, LastUpdated)
VALUES (1, 'Sea', 'Pending', GETDATE());

GO

PRINT 'AgriculturalExportDB created and seeded successfully.';
PRINT 'Default Admin -> Username: admin | Password: admin123';
