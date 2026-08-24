# NRL MIS Task Management

An ASP.NET MVC 5 application developed as the final project for an industrial internship at NRL. It manages MIS reporting periods, employee task assignments, progress updates, and final submissions through separate admin and employee portals.

## Project Status

This repository is an internship project prepared for academic and portfolio review. It is not a production deployment package.

## Features

- Role-based admin and employee login
- MIS reporting-period management
- Task assignment and editing
- Draft and final task submissions
- Employee task history
- Admin dashboard and submission review

## Technology

- ASP.NET MVC 5
- .NET Framework 4.7.2
- SQL Server / LocalDB
- Bootstrap 5
- jQuery

## Getting Started

1. Open `MIS.slnx` in Visual Studio on Windows with the ASP.NET/.NET Framework workload installed.
2. Restore the NuGet packages listed in `MIS/packages.config`.
3. Create the `EmployeeTaskManagementDB` database in SQL Server or LocalDB.
4. Apply the database schema and stored-procedure scripts documented in `DOC.txt`.
5. Update the `DBCS` connection string in `MIS/Web.config` for the local environment. Do not commit production credentials.
6. Build and run the application with IIS Express.

## Application Areas

- `MIS/Controllers`: authentication, admin, employee, reporting-period, and task workflows
- `MIS/Models`: view models and domain models used by the portals
- `MIS/Repository`: database access and stored-procedure calls
- `MIS/Views`: MVC views and shared portal layouts
- `MIS/Content` and `MIS/Scripts`: frontend stylesheets and client-side assets

## Repository Notes

Build output, Visual Studio state, and locally restored NuGet packages are intentionally excluded from version control. The SQL script in `DOC.txt` should be supplemented with complete schema and seed scripts before the project is deployed to a new environment.

## Internship Project

This repository contains the implementation produced during an NRL industrial internship. Add organization-specific acknowledgements, screenshots, or deployment details only if they are approved for publication.