![Minerva Banner](ASI.Basecode.WebApp/wwwroot/img/Minerva%20Banner.png)

Project Minerva is a modern, comprehensive online library management system designed to streamline book inventory, borrowing cycles, and member engagement. Developed as a project for the Alliance Summer Bridge Training Program, this system goes beyond basic cataloging to empower members to browse the collection, track their loan history, and interact with titles through a community-driven book review and rating system, all delivered via a responsive, premium user interface. For library administrators, Minerva provides a robust secure backend to manage inventory, automate overdue fine calculations, and enforce role-based access control. Additionally, it offers a powerful administrative dashboard equipped with real-time analytics, activity audit logs, and downloadable PDF reports to support data-driven library management.

## Features

- **Interactive Book Catalog:** Browse books, filter by genre, check physical availability, and engage with titles through a community-driven 1-5 star rating and review system.
- **Automated Borrowing & Fines:** Seamless borrowing workflows with automatically calculated due dates. A robust background system enforces late fines, generates invoices, and restricts delinquent accounts.
- **System Automation & Email Alerts:** Integrated Mailtrap SMTP dispatches tokenized password resets, electronic checkout receipts, daily overdue notices, and fine payments.
- **Powerful Admin Dashboard:** Visualize borrowing trends, process returns, waive fines, and view real-time KPIs through dynamic charts.
- **Robust Inventory Control:** Full CRUD capabilities for titles and physical copies, including CSV bulk-import, catalog export, and manual status overrides.
- **Reporting & Auditing:** Track every administrative action through an immutable System Audit Trail, and generate downloadable PDF snapshot reports for Borrowing History, Inventory, and Members.

## Tech Stack

| Layer            | Technology                                    | Purpose / Usage                                                 |
| ---------------- | --------------------------------------------- | --------------------------------------------------------------- |
| Frontend         | [ASP.NET Core MVC](https://dotnet.microsoft.com/en-us/apps/aspnet/mvc) | Server-side rendering of web pages using Razor syntax. |
|                  | [Bootstrap 5](https://getbootstrap.com/)      | UI component library for rapid responsive development.          |
|                  | HTML5 / Vanilla CSS / JS                      | Custom styling and client-side logic.                           |
| Backend          | [C# / .NET 10](https://dotnet.microsoft.com/) | Core framework for backend business logic.                      |
|                  | [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/) | ORM for database interactions.                                  |
|                  | [Mailtrap](https://mailtrap.io/)              | Email delivery service for transactional notifications.         |
| Database         | [MS SQL Server](https://www.microsoft.com/en-us/sql-server/) | Relational database management system.                          |

## Prerequisites

| Category         | Tool / Technology         | Purpose / Notes / Installation                                   |
| ---------------- | ------------------------- | ---------------------------------------------------------------- |
| IDE              | Visual Studio 2022        | Recommended IDE for .NET 10 development.                         |
| Framework        | .NET 10 SDK               | Required to build and run the application.                       |
| Database         | SQL Server LocalDB        | Usually installed alongside Visual Studio data workloads.        |

## Installation & Run Locally

**Step 1:** Clone the repository

```bash
  git clone https://github.com/Sharp-Mindz/asi-basecode
```

**Step 2:** Open the Solution
Open the `.sln` file using Visual Studio 2022.

**Step 3:** Configure Database & Mailtrap
- Change connection strings in `appsettings.json` (inside `ASI.Basecode.WebApp`) based on your server if you are not using LocalDB.
- Set up your Mailtrap SMTP credentials in `appsettings.json` under `EmailSettings`.

**Step 4:** Set Startup Project
Set `ASI.Basecode.WebApp` as the Startup project.

**Step 5:** Apply Migrations
Open the Package Manager Console (PMC), set the Default Project to `ASI.Basecode.Data`, and run:
```powershell
  Update-Database
```

**Step 6:** Clean and Rebuild
Clean and ReBuild the solution. Press `F5` to run the application.

## Code Structure

- `ASI.Basecode.Data`
    - This project contains the repositories and other logics that involves with database.
    - Make sure that the repository is for db processing only.
- `ASI.Basecode.Resources`
    - This project is dedicated to storing messages, labels, constants, and other global resources used by the website.
- `ASI.Basecode.Services`
    - This project contains the services and other processing logics before connecting to the repository.
- `ASI.Basecode.WebApp`
    - This project contains the main codes especially the `Controllers` and `Views`.

## Acknowledgements

**C# BaseCode (ASI Bridge/JumpStart Program BaseCode)**
This project was built upon the foundational basecode provided during the bridge and jumpstart program.

**Summer Bridge Training Program**
Alliance's internship program offers students hands-on experience in software development, opportunities to work with global clients, and exposure to industry best practices. Interns gain valuable skills through real-world projects and receive mentorship from experienced professionals, along with an internship allowance to support their learning journey.

## Developer Profiles

- **John Michael Nave** << Project Manager & Frontend >>

  [![github](https://img.shields.io/badge/github-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/Goldenavs)

- **Jamir Oasis Andrade** << Technical Lead & Backend >>

  [![github](https://img.shields.io/badge/github-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/jamir4270)

- **Selena Therese Malig** << Frontend Developer & QA >>

  [![github](https://img.shields.io/badge/github-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/selenamalig)

- **Sol Angelo Singson** << Backend Developer & QA >>

  [![github](https://img.shields.io/badge/github-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/Spynxxxx)