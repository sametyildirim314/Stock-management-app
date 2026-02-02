# Stock Management App (DBStok)

A simple ASP.NET MVC stock management application that demonstrates basic inventory, sales and customer management features. The user interface and many labels are in Turkish; the codebase follows the classic MVC pattern with Entity Framework Database-First model classes.

This README explains what the project contains, how to get it running locally, and recommended next steps for improvements.

---

## Table of contents

- [Project overview](#project-overview)
- [Key features](#key-features)
- [Tech stack](#tech-stack)
- [Project structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Local setup and run](#local-setup-and-run)
- [Database configuration](#database-configuration)
- [Notes and recommendations](#notes-and-recommendations)
- [Contributing](#contributing)
- [License](#license)

---

## Project overview

This is a straightforward stock application that allows:
- Listing products (Ürünler)
- Adding/updating products and categories (Kategori)
- Managing customers (Musteri)
- Performing simple sales and returns (Satislar)
- Basic views for pages like About and Contact

It uses Entity Framework Database-First (generated context & entity classes) and standard ASP.NET MVC controllers + Razor views.

---

## Key features

- Product listing, add, edit, delete
- Category management
- Customer management
- Simple "purchase" and "return" flows that update stock and record sales
- Clean bootstrap-based UI (views are mostly under Views/…)

---

## Tech stack

- ASP.NET MVC (classic .NET Framework, not ASP.NET Core)
- Entity Framework (Database-First)
- Razor views
- Bootstrap (CSS)
- Microsoft SQL Server / LocalDB for the database

---

## Project structure (high level)

- Controllers/ — main MVC controllers (HomeController, Urun, Kategori, Musteri, User, Login)
- Views/ — Razor views for each controller (look under Views/Urun, Views/Musteri, Views/User, Views/Shared)
- Models/Entity/ — EF generated model and DbContext (StockDBEntities / Model1.Context.cs)
- App_Start/ — MVC configuration (BundleConfig, RouteConfig if present)
- Scripts/, Content/ — static assets (jQuery, bootstrap CSS)
- Properties/AssemblyInfo.cs and solution/project files

I inspected files like:
- Controllers/UrunController (product actions)
- Controllers/MusteriController (customer actions)
- Controllers/UserController (sale/return flows)
- Models/Entity/Model1.Context.cs (DbContext: StockDBEntities)

---

## Prerequisites

- Visual Studio 2017 / 2019 / 2022 (any edition that supports ASP.NET MVC projects)
- .NET Framework (the project targets classic .NET Framework; use the version specified in the project file)
- SQL Server or LocalDB instance
- Git (if you will clone the repo)

---

## Local setup and run

1. Clone the repository
   - git clone https://github.com/sametyildirim314/Stock-management-app.git
2. Open the solution in Visual Studio (the .sln file)
3. Restore NuGet packages (Visual Studio will usually prompt; or use Tools → NuGet Package Manager)
4. Configure the database connection (see next section)
5. Build the solution
6. Run with IIS Express (F5) or select the desired profile

The application uses a Database-First EF model: ensure the database referenced by the EF metadata exists and the connection string matches your environment.

---

## Database configuration

This project uses an Entity Framework Database-First model (StockDBEntities). The generated context throws UnintentionalCodeFirstException in its OnModelCreating — this indicates the model was generated against an existing database. You must provide a working connection string.

Example connection string (Web.config):

```xml
<connectionStrings>
  <add name="StockDBEntities"
       connectionString="metadata=res://*/Models.Entity.Model1.csdl|res://*/Models.Entity.Model1.ssdl|res://*/Models.Entity.Model1.msl;provider=System.Data.SqlClient;provider connection string=&quot;Data Source=.;Initial Catalog=StockDB;Integrated Security=True;MultipleActiveResultSets=True;App=EntityFramework&quot;"
       providerName="System.Data.EntityClient" />
</connectionStrings>
```

- Replace `Data Source=.;Initial Catalog=StockDB;Integrated Security=True;` with your server, database name and credentials if needed.
- If you do not have the original DB, you will need to recreate tables matching the model or re-generate the model from a new database.
- The EF model references entities: Kategori, Musteri, Satislar, Urunler. Ensure those tables and columns exist.

If you prefer code-first or want to migrate to EF Core, consider exporting the model, creating migrations, or rebuilding the model in a new project — that’s a larger migration task.

---

## Notes and recommendations

- Localization / language: Many views and labels are in Turkish. If you want a multilingual app, consider using resource files for strings.
- Security: There's a simple LoginController stub — add proper authentication & authorization (ASP.NET Identity or similar) before production use.
- Validation: Add server-side and client-side validation for product/customer forms.
- Error handling: Centralize error handling (custom error pages or middleware) and add logging (Serilog / NLog).
- Data access: Consider making repository/service layers and using async EF methods (async/await) for better scalability.
- Tests: There are no unit tests in the project. Adding controller and service unit tests will help maintainability.
- Migrations: Since this is Database-First, Migrations are not configured. If you move to Code-First, enable migrations and add seed data.
- Input sanitation: Validate and sanitize user inputs to avoid SQL injection or other issues. Using EF helps but always validate.

Suggested small improvements (quick wins):
- Add a README (this file)
- Add seed/sample data or a SQL script to create/populate the DB for local dev
- Add basic authentication and role-based access
- Use layout view to centralize header/footer and improve UX consistency

---

## Contributing

- Fork the repo, create a feature branch (feature/short-description), make changes and open a pull request.
- Keep commits small and focused; write clear commit messages.
- Follow any code style conventions used in the project (C# naming, spacing).
- If you modify the database model, include SQL or migration steps in the PR description.


