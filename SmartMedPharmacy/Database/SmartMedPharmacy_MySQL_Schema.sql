/* ============================================================
   SmartMed Pharmacy - Database Schema (MySQL Version)
   Run this script in MySQL Workbench or command line
   before running the application for the first time.
   ============================================================ */

DROP DATABASE IF EXISTS SmartMedPharmacyDB;
CREATE DATABASE SmartMedPharmacyDB;
USE SmartMedPharmacyDB;

/* ----------------- Admins ----------------- */
CREATE TABLE Admins (
    AdminId       INT AUTO_INCREMENT PRIMARY KEY,
    Username      VARCHAR(50)  NOT NULL UNIQUE,
    Password      VARCHAR(100) NOT NULL,
    FullName      VARCHAR(100) NOT NULL
);

/* ----------------- Customers ----------------- */
CREATE TABLE Customers (
    CustomerId    INT AUTO_INCREMENT PRIMARY KEY,
    Username      VARCHAR(50)  NOT NULL UNIQUE,
    Password      VARCHAR(100) NOT NULL,
    FullName      VARCHAR(100) NOT NULL,
    Email         VARCHAR(100) NULL,
    Phone         VARCHAR(20)  NULL,
    Address       VARCHAR(200) NULL
);

/* ----------------- Medicines ----------------- */
CREATE TABLE Medicines (
    MedicineId       INT AUTO_INCREMENT PRIMARY KEY,
    Name             VARCHAR(100) NOT NULL,
    Category         VARCHAR(50)  NOT NULL,
    Dosage           VARCHAR(50)  NULL,
    Price            DECIMAL(10,2) NOT NULL,
    Stock            INT           NOT NULL DEFAULT 0,
    Supplier         VARCHAR(100) NULL,
    ExpiryDate       DATE          NULL,
    DiscountPercent  DECIMAL(5,2)  NOT NULL DEFAULT 0,
    RequiresPrescription TINYINT(1) NOT NULL DEFAULT 0
);

/* ----------------- Orders ----------------- */
CREATE TABLE Orders (
    OrderId       INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId    INT NOT NULL,
    OrderDate     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Status        VARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Ready for Pickup, Delivered
    TotalAmount   DECIMAL(10,2) NOT NULL DEFAULT 0,
    PrescriptionFilePath VARCHAR(300) NULL,
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);

/* ----------------- OrderItems ----------------- */
CREATE TABLE OrderItems (
    OrderItemId   INT AUTO_INCREMENT PRIMARY KEY,
    OrderId       INT NOT NULL,
    MedicineId    INT NOT NULL,
    MedicineName  VARCHAR(100) NOT NULL,
    Quantity      INT NOT NULL,
    UnitPrice     DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (MedicineId) REFERENCES Medicines(MedicineId)
);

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
