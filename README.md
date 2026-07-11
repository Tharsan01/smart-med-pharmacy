# SmartMed Pharmacy Management System

A Windows Forms desktop application (C#, .NET Framework) for SmartMed Pharmacy, built for the
CS6004ES individual coursework. Supports Admin and Customer roles with a SQL Server backend.

## How to run it

### 1. Set up the database
1. Install **SQL Server Express** (or use an existing SQL Server instance) and **SQL Server Management Studio (SSMS)**.
2. Open SSMS, connect to your server, open `SmartMedPharmacy/Database/SmartMedPharmacy_Schema.sql`, and execute it (F5).
   This creates the `SmartMedPharmacyDB` database with all tables and some sample data.

### 2. Update the connection string
Open `SmartMedPharmacy/App.config` and check the `connectionStrings` section. By default it points to:
```
Data Source=localhost\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True
```
If your SQL Server instance name is different (e.g. `(localdb)\MSSQLLocalDB`, or just `.`), change
`Data Source` to match.

### 3. Open and run in Visual Studio
1. Open `SmartMedPharmacy.sln` in Visual Studio (2015 or newer).
2. Let it restore/reload — no NuGet packages are required, everything uses the standard .NET Framework libraries.
3. Press **F5** to build and run.
4. The app opens on the Login screen.

### Default test accounts (from the seed data)
| Role     | Username | Password |
|----------|----------|----------|
| Admin    | admin    | admin123 |
| Customer | jdoe     | pass123  |

You can also register a brand-new customer from the Login screen.

## Project structure
```
SmartMedPharmacy/
  Database/SmartMedPharmacy_Schema.sql   -- run this first, in SSMS
  Models/                                -- Person (base), Admin, Customer, Medicine, Order, OrderItem
  Data/                                  -- DatabaseHelper + repository classes (all SQL lives here)
  Common/Session.cs                      -- tracks who is currently logged in
  Forms/                                 -- all Windows Forms screens
  Program.cs                             -- application entry point (opens LoginForm)
  App.config                             -- connection string
```

## Features implemented
**Admin:** secure login, manage medicine details (add/update/delete, discounts, expiry, prescription
flag), manage customer details, manage orders (view + update status), reports (sales / stock / customer
order history + export to Excel-readable CSV), dashboard (total sales, stock levels, active orders,
expiry alerts).

**Customer:** register/login, search medicines (linear search + price-range filter, plus an exact-name
binary search after sorting), add to cart and place orders (with prescription upload where required),
track order status, update profile.

## Notes for your reflective essay
- `Models/Person.cs` is the abstract base class; `Admin` and `Customer` both inherit from it and override
  `GetRole()` — this is the inheritance the brief asks you to demonstrate.
- Search algorithms are implemented (not just SQL `LIKE`) in `Data/MedicineRepository.cs`:
  `LinearSearchByKeyword` (O(n)) and `SortByName` + `BinarySearchByExactName` (O(n log n) sort, then
  O(log n) lookup) for the "more efficient search" bonus requirement.
- All SQL access goes through `Data/DatabaseHelper.cs` using parameterised queries (protects against
  SQL injection — worth mentioning as a design decision in your essay).
- Validation & exception handling: numeric/empty-field checks happen before any DB call (see
  `TryBuildMedicineFromForm` in `ManageMedicineForm.cs`), and every DB call is wrapped in try/catch with
  a user-facing message.
