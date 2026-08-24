# NRL MIS Task Management

An Employee Task Management System developed during an industrial internship at **Numaligarh Refinery Limited (NRL)**. The application digitizes MIS reporting workflows by giving administrators a structured way to define reporting periods, assign weekly tasks, review submissions, and maintain employee work history.

## Project Status

This repository contains the internship project implementation prepared for academic and portfolio review. It is not a production deployment package.

## Problem Statement

Manual, spreadsheet-based, and email-based task tracking makes it difficult to assign work consistently, monitor progress, validate completion, and preserve a reliable history of employee submissions. This system provides a centralized workflow for those activities.

## Objectives

- Centralize MIS reporting periods and weekly task assignments.
- Provide separate, role-based workflows for administrators and employees.
- Support draft work entries and final submissions.
- Improve visibility into task progress and submission status.
- Preserve historical records for review and reference.

## Features

- Role-based administrator and employee authentication
- Administrator dashboard with task and submission summaries
- MIS reporting-period creation and status management
- Weekly task assignment and task editing
- Employee dashboard and assigned-task view
- Draft work entry and final submission workflow
- Submission review and task history

## Technology

- C# and ASP.NET MVC 5
- .NET Framework 4.7.2
- Razor views and IIS Express
- Microsoft SQL Server / LocalDB
- ADO.NET and SQL Server stored procedures
- Bootstrap 5, CSS, and jQuery

## Getting Started

1. Open `MIS.slnx` in Visual Studio on Windows with the ASP.NET/.NET Framework workload installed.
2. Restore the NuGet packages listed in `MIS/packages.config`.
3. Create the `EmployeeTaskManagementDB` database in SQL Server or LocalDB.
4. Apply the database schema and stored-procedure scripts documented in `DOC.txt`.
5. Update the `DBCS` connection string in `MIS/Web.config` for the local environment. Do not commit production credentials.
6. Build and run the application with IIS Express.

The application expects the database objects used by the `sp_MIS` stored procedure. The available SQL notes are in `DOC.txt`; a complete schema and seed-data script should be added before setup is shared with other developers.

## Application Areas

- `MIS/Controllers`: authentication, admin, employee, reporting-period, and task workflows
- `MIS/Models`: view models and domain models used by the portals
- `MIS/Repository`: database access and stored-procedure calls
- `MIS/Views`: MVC views and shared portal layouts
- `MIS/Content` and `MIS/Scripts`: frontend stylesheets and client-side assets

## Workflow

1. An administrator opens an MIS reporting period.
2. Weekly tasks are assigned to employees.
3. Employees save work entries as drafts while work is in progress.
4. Employees submit completed work for review.
5. Administrators review submission details and monitor reporting status.

## Testing and Scope

The internship report covers requirements analysis, system architecture, database design, functional workflows, validation, database testing, security testing, and result analysis. The current implementation is intended for an internal workflow and uses a local SQL Server/LocalDB configuration.

Known areas for future improvement include a complete automated test suite, stronger production authentication and password storage, configurable deployment settings, and complete database installation scripts.

## Repository Notes

Build output, Visual Studio state, locally restored NuGet packages, and private internship reports are intentionally excluded from version control. The SQL notes in `DOC.txt` should be supplemented with complete schema and seed scripts before the project is deployed to a new environment.

## Internship Project

This repository contains the implementation produced during an NRL industrial internship. Add organization-specific acknowledgements, screenshots, or deployment details only if they are approved for publication.