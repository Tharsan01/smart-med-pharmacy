/* ============================================================
   SmartMed Pharmacy - Database Schema
   Run this script in SQL Server Management Studio (SSMS)
   before running the application for the first time.
   ============================================================ */

IF DB_ID('SmartMedPharmacyDB') IS NOT NULL
BEGIN
    ALTER DATABASE SmartMedPharmacyDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SmartMedPharmacyDB;
END
GO

CREATE DATABASE SmartMedPharmacyDB;
GO

USE SmartMedPharmacyDB;
GO

/* ----------------- Admins ----------------- */
CREATE TABLE Admins (
    AdminId       INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    Password      NVARCHAR(100) NOT NULL,
    FullName      NVARCHAR(100) NOT NULL
);
GO

/* ----------------- Customers ----------------- */
CREATE TABLE Customers (
    CustomerId    INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    Password      NVARCHAR(100) NOT NULL,
    FullName      NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(100) NULL,
    Phone         NVARCHAR(20)  NULL,
    Address       NVARCHAR(200) NULL
);
GO

/* ----------------- Medicines ----------------- */
CREATE TABLE Medicines (
    MedicineId       INT IDENTITY(1,1) PRIMARY KEY,
    Name             NVARCHAR(100) NOT NULL,
    Category         NVARCHAR(50)  NOT NULL,
    Dosage           NVARCHAR(50)  NULL,
    Price            DECIMAL(10,2) NOT NULL,
    Stock            INT           NOT NULL DEFAULT 0,
    Supplier         NVARCHAR(100) NULL,
    ExpiryDate       DATE          NULL,
    DiscountPercent  DECIMAL(5,2)  NOT NULL DEFAULT 0,
    RequiresPrescription BIT       NOT NULL DEFAULT 0
);
GO

/* ----------------- Orders ----------------- */
CREATE TABLE Orders (
    OrderId       INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId    INT NOT NULL FOREIGN KEY REFERENCES Customers(CustomerId),
    OrderDate     DATETIME NOT NULL DEFAULT GETDATE(),
    Status        NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Ready for Pickup, Delivered
    TotalAmount   DECIMAL(10,2) NOT NULL DEFAULT 0,
    PrescriptionFilePath NVARCHAR(300) NULL
);
GO

/* ----------------- OrderItems ----------------- */
CREATE TABLE OrderItems (
    OrderItemId   INT IDENTITY(1,1) PRIMARY KEY,
    OrderId       INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderId),
    MedicineId    INT NOT NULL FOREIGN KEY REFERENCES Medicines(MedicineId),
    MedicineName  NVARCHAR(100) NOT NULL,
    Quantity      INT NOT NULL,
    UnitPrice     DECIMAL(10,2) NOT NULL
);
GO

/* ----------------- Seed data ----------------- */
INSERT INTO Admins (Username, Password, FullName) VALUES
('admin', 'admin123', 'Kabilan Sinnathurai');

INSERT INTO Customers (Username, Password, FullName, Email, Phone, Address) VALUES
('sinthu', 'pass123', 'Sinthuja Pathmanathan', 'sinthu@example.com', '0771234567', '45 Kandy Road, Chundikuli, Jaffna'),
('ranjan', 'pass456', 'Ranjan Sivakumar', 'ranjan@example.com', '0212224455', '108 Stanley Road, Jaffna');

INSERT INTO Medicines (Name, Category, Dosage, Price, Stock, Supplier, ExpiryDate, DiscountPercent, RequiresPrescription) VALUES
('Paracetamol', 'Painkiller', '500mg', 150.00, 200, 'ABC Pharma', '2027-06-01', 0, 0),
('Amoxicillin', 'Antibiotic', '250mg', 350.00, 80, 'MedSupply Co', '2026-12-15', 5, 1),
('Cetirizine', 'Antihistamine', '10mg', 120.00, 150, 'ABC Pharma', '2027-03-20', 0, 0),
('Ibuprofen', 'Painkiller', '400mg', 180.00, 100, 'HealthCorp', '2026-09-10', 10, 0),
('Omeprazole', 'Antacid', '20mg', 220.00, 60, 'MedSupply Co', '2026-08-01', 0, 1),
('Vitamin C', 'Wellness', '1000mg', 90.00, 300, 'WellLife', '2027-11-01', 0, 0);
GO
