# Hospital Management System

## 1. Project Overview
git config --global user.name "Your Name"
git config --global user.email "your-email@example.com"

## 2. Technologies Used
- C#
- .NET
- PostgreSQL
- Npgsql
- CsvHelper
- Visual Studio Code

## 3. Project Folder Structure

```text
HospitalManagementSystem/
│
├── Data/
│   ├── DatabaseConnection.cs
│   └── StaffRepository.cs
│
├── DataFiles/
│   └── hospital_staff_sample_20.csv
│
├── Program.cs
├── Staff.cs
├── Doctor.cs
├── Nurse.cs
├── AdministrativeStaff.cs
├── StaffManager.cs
├── StaffCsvRecord.cs
│
├── HospitalManagementSystem.csproj
├── bin/
└── obj/
```

### File and Folder Description

| File / Folder | Purpose |
|---|---|
| `Program.cs` | Main application entry point, menu and user interactions. |
| `Staff.cs` | Abstract base class containing common staff properties and methods. |
| `Doctor.cs` | Represents doctors and their specializations. |
| `Nurse.cs` | Represents nurses and their shifts. |
| `AdministrativeStaff.cs` | Represents administrative employees and their roles. |
| `StaffManager.cs` | Manages staff objects using a List collection. |
| `StaffCsvRecord.cs` | Defines the structure of staff records imported from CSV. |
| `Data/` | Contains database-related classes. |
| `DatabaseConnection.cs` | Establishes the PostgreSQL connection. |
| `StaffRepository.cs` | Handles database operations, including adding, displaying, searching and importing staff records. |
| `DataFiles/` | Stores CSV input files. |
| `hospital_staff_sample_20.csv` | Contains 20 sample staff records for CSV import. |
| `.csproj` | Contains project configuration and package references. |
| `bin/` and `obj/` | Generated build and intermediate files. |

## 4. Features
1. Add Doctor details.
2. Add Nurse details.
3. Add Administrative Staff details.
4. Display all staff records.
5. Search staff using Staff ID.
6. Import staff records from a CSV file.
7. Store staff information permanently in PostgreSQL.
8. Handle duplicate staff records during CSV import.

## 5. Object-Oriented Programming
- **Abstraction:** Abstract Staff class.
- **Inheritance:** Doctor, Nurse and AdministrativeStaff inherit from Staff.
- **Encapsulation:** Properties manage staff information.
- **Polymorphism:** Overridden staff duty and display methods.

## 6. Data Structures and Algorithms
- List collection for managing staff objects.
- Parameterized SQL queries for database operations.
- Duplicate-record checking using PostgreSQL primary key constraints.
- Search functionality using Staff ID.

## 7. Database Design
Database: `HospitalManagementDB`

Tables:
- `staff`
- `doctors`
- `nurses`
- `administrative_staff`

The database uses primary keys and foreign key relationships to maintain data consistency.

## 8. CSV Import
The application uses CsvHelper to read staff records from:

`DataFiles/hospital_staff_sample_20.csv`

Duplicate Staff IDs are skipped during import.

## 9. Database Configuration
The application connects to PostgreSQL using Npgsql.

Configure the following Windows user environment variable:

**Variable Name:** `DB_PASSWORD`

**Variable Value:** Your PostgreSQL password.

The application reads the password from the environment variable instead of storing it directly in the source code.

## 10. How to Run
1. Open the project in Visual Studio Code.
2. Open the terminal in the project directory.
3. Restore packages:

   `dotnet restore`

4. Build:

   `dotnet build`

5. Run:

   `dotnet run`

## 11. Conclusion
The project demonstrates C# OOP concepts, PostgreSQL database integration, structured data management, collections, database operations and CSV file processing.
