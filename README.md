# VetLife – Veterinary Clinic Management System

A C# Windows Forms (.NET) desktop application built with SQLite and layered OOP architecture for managing veterinary clinic operations and online pet owner appointments.

## Features
- **Role-Based Authentication:** Admin, Veterinarian, and Pet Owner (Customer) portals with registration.
- **Owners & Patients (CRUD):** Manage customers and pets with search and species filtering.
- **Appointments:** Schedule/manage appointments with ±30 min veterinarian conflict validation.
- **Treatments & Vaccinations:** Record diagnoses, prescriptions, fees, and next vaccine dates using SQL transactions.
- **Reports & Analytics:** Date-filtered revenue reports, species revenue bar chart (GDI+), CSV (Excel) export, and Print/PDF output.
- **Customer Self-Service Portal:** Pet owners can register pets, book/cancel appointments, and view medical history.

## Architecture & Database
- `Models/` – OOP Entities inheriting from `abstract class BaseEntity` (`User`, `Owner`, `Pet`, `Appointment`, `Treatment`) + `Session`
- `DataAccess/` – SQLite database helper (`PRAGMA foreign_keys = ON`) and parameterized repositories
- `Forms/` – Code-based WinForms UI modules

## Default Demo Accounts
- **Admin:** `admin` / `1234` (Veterinarian / Admin portal)
- **Veterinarian:** `vet` / `1234` (Veterinarian / Admin portal)
- **Customer:** `customer` / `1234` (Pet Owner portal)

## How to Run
1. Open `VetLifeDesktop.sln` in Visual Studio.
2. Restore NuGet packages (`Microsoft.Data.Sqlite`).
3. Press **F5** to build and run. The SQLite database (`vetlife.db`) is created automatically on first launch.
