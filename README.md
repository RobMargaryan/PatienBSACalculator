# Patient BSA Calculator

A Windows Forms application built with .NET 8 for calculating Body Surface Area (BSA) for patients using different formulas and managing patient data with SQL Server integration.

## Features

- **BSA Calculation**: Calculate Body Surface Area using two formulas:
  - Du Bois BSA Formula
  - Mosteller Formula
- **Patient Management**: Save and retrieve patient information from a SQL Server database
- **Data Persistence**: Store patient records with height, weight, gender, age, and calculated BSA
- **LINQ Exercises**: View assignment results demonstrating LINQ query operations:
  - Assignment 1: Filter patients by age and site
  - Assignment 2: Group patients by site ID

## Screenshots

The application includes:
- **Patient Form**: Main form for entering patient data and calculating BSA
- **Results Form**: Display LINQ assignment query results

## Technology Stack

- **Framework**: .NET 8 with Windows Forms
- **Language**: C# 12.0
- **Database**: SQL Server (LocalDB)
- **Data Access**: Microsoft.Data.SqlClient
- **Architecture**: Repository pattern for data access

## Prerequisites

- Windows 10 or later
- .NET 8 Runtime
- SQL Server LocalDB or SQL Server Express
- Visual Studio 2022 or later (for development)

## Installation

### 1. Clone the Repository

### 2. Set Up the Database

1. Open SQL Server Management Studio or Azure Data Studio
2. Connect to your SQL Server instance (LocalDB or Express)
3. Create a new database named `PatientDB`
4. Run the SQL script from `SQLScripts\PatientTableCreation.sql`:

### 3. Update Connection String (Optional)

If you're not using LocalDB, update the connection string in `PatientForm.cs`:

### 4. Build and Run

Or open the solution in Visual Studio and press `F5`.

## Usage

### Calculating BSA

1. **Enter Patient Information**:
   - Height (cm)
   - Weight (kg)
   - Gender (Male/Female/Other)
   - Age

2. **Select BSA Formula**:
   - Du Bois BSA Formula (default)
   - Mosteller Formula

3. **Click Save** to:
   - Calculate BSA
   - Store patient record in database
   - Display calculated BSA value

4. **View Saved Patients**: All saved patients are displayed in the grid below

### View LINQ Assignments

Click the **View Assignments** button to see:
- **Assignment 1**: Patients older than 18 with SiteID > 0
- **Assignment 2**: Patients grouped by SiteID

## Project Structure
