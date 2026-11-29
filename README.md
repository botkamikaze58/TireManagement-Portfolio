# TireManagement — Portfolio

A business web application for managing tire inventory, purchasing, sales, warehouse operations, and payments.

Developed by **Elharith Elsiddig** as an ongoing project demonstrating practical application development with C#, ASP.NET Core MVC, Entity Framework Core, and SQL Server.

## Features

- **Product catalog:** products, brands, categories, and units.
- **Inventory:** warehouse stock, stock adjustments, and transfers between warehouses.
- **Purchasing:** suppliers, purchase invoices, shipping information, and goods received notes.
- **Sales:** customers, sales invoices, and invoice printing.
- **Payments:** customer and supplier payments, account statements, cash/bank accounts, and money movements.
- **Business settings:** company details, currencies, and exchange rates.
- **Localization:** English/Arabic culture selection and localized fields; translation coverage is still in progress.

The application is under active development. This repository demonstrates implementation work; it is not a claim of a finished, production-ready accounting system.

## Screenshots

Captured from the running application with fictional demo data. The purchase screenshot shows an example form before saving.

### Product catalog
![Product catalog with fictional tire products](docs/screenshots/products.jpg)

### Stock overview
![Warehouse stock quantities for demo products](docs/screenshots/inventory.jpg)

### Purchase invoice
![Purchase invoice example with a fictional supplier](docs/screenshots/purchase-invoice.jpg)

## Technologies

| Area | Technologies |
| --- | --- |
| Web application | C#, ASP.NET Core MVC, Razor views, .NET 9 |
| Data access | Entity Framework Core 9, LINQ, SQL Server |
| Application structure | Business services, repositories, dependency injection, view models |
| Mapping | AutoMapper |
| Localization | ASP.NET Core localization, English and Arabic |
| Tests | xUnit, EF Core InMemory, .NET 10 |

## Architecture

The solution separates the web interface, business logic, and data access:

```text
TireManagement.Web       MVC controllers, Razor views, view models, localization
        |
TireManagement.BLL       Business services and application mapping
        |
TireManagement.DAL       Repositories, EF Core DbContext, entities, migrations
        |
SQL Server              Relational data storage

TireManagement.Tests     Automated tests for business and data workflows
```

## Quick demo (Windows)

Install the .NET 10 SDK and SQL Server Express LocalDB, then clone this repository. From the repository directory:

```powershell
dotnet run --project tools/DemoSeed
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=TireManagementPortfolioDemo;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run --project TireManagement.Web --launch-profile http
```

Open [the product catalog](http://localhost:5260/Products) or [stock overview](http://localhost:5260/Inventory).

The seed utility uses a fixed, separate local database and creates fictional records. It skips seeding when company or product records already exist. It uses `EnsureCreated` for this disposable demo database; do not apply migrations to that database. The standard migration setup below is an alternative for a separate development database.

## Run locally

### Prerequisites

- .NET SDK capable of building the application's `net9.0` projects.
- .NET 10 SDK to build and run the `net10.0` test project.
- SQL Server or SQL Server Express.
- EF Core CLI tools matching the project's EF Core major version (9).

### 1. Clone and restore

```powershell
git clone https://github.com/botkamikaze58/TireManagement-Portfolio.git
cd TireManagement-Portfolio
dotnet restore TireManagement.sln
```

### 2. Configure a development database

The development configuration uses a local SQL Server Express instance with Windows authentication:

```text
Server=.\SQLEXPRESS;Database=TireSystem;Trusted_Connection=True;TrustServerCertificate=True;
```

For a different instance, set the connection string in your PowerShell session before running the database and application commands:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=TireManagementDemo;Trusted_Connection=True;TrustServerCertificate=True;"
```

Use a dedicated development database. Keep credentials out of committed configuration files. The certificate-trust setting above is for local development.

### 3. Apply database migrations

Install the CLI tool if it is not already installed:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.18
```

Create or update the configured development database:

```powershell
dotnet ef database update --project TireManagement.DAL --startup-project TireManagement.Web
```

### 4. Start the application

```powershell
dotnet run --project TireManagement.Web --launch-profile http
```

Open [localhost:5260](http://localhost:5260). Populate your development database with fictional demonstration records.

## Run the tests

The test project targets .NET 10:

```powershell
dotnet test TireManagement.Tests/TireManagement.Tests.csproj
```

The repository contains tests for workflows including purchases, goods receiving, sales invoice warehouse handling, stock transfers, payments, and finance services. Tests using EF Core InMemory do not replace integration testing against SQL Server.

## Validation

The portfolio snapshot was built and run locally. All 40 existing tests passed on November 29, 2026.

## Project scope

This project demonstrates MVC application development, relational data modeling, business workflow implementation, asynchronous database access, localization, and automated testing. Review authentication, authorization, deployment configuration, and operational requirements before exposing an instance to the internet.

## Author

**Elharith Elsiddig** — .NET Developer, Riyadh, Saudi Arabia

[LinkedIn](https://www.linkedin.com/in/elharith-elsiddiq/) · [GitHub](https://github.com/botkamikaze58)


