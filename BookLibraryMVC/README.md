# BookLibrary MVC Application

ASP.NET MVC 5 (.NET Framework 4.5) application for managing books and book borrowing,
built for Visual Studio 2013+ with Entity Framework 6 (Database First).

## Setup Instructions

1. **Database**
   - Open SQL Server Management Studio (or any SQL Server instance).
   - Run `BookLibraryMVC/Database/BookLibrary.sql` — it creates the `BookLibraryDB`
     database, the `Users`, `Books`, `BorrowRecords` tables, seed data, and three
     SQL views matching the required LINQ JOIN queries.

2. **Connection String**
   - Open `BookLibraryMVC/Web.config`.
   - Update the `BookLibraryDB` connection string under `<connectionStrings>` to
     point at your SQL Server instance (default is `.\SQLEXPRESS`).

3. **Open in Visual Studio**
   - Open `BookLibraryMVC.sln`.
   - Restore NuGet packages (Right-click solution → Restore NuGet Packages),
     or NuGet will restore automatically on build since `packages.config` lists:
     EntityFramework 6.1.3, Microsoft.AspNet.Mvc 5.2.3, Razor 3.2.3, WebPages 3.2.3.
   - Build the solution (Ctrl+Shift+B).
   - Run (F5). IIS Express will launch the app in your browser.

## Demo Credentials

| Role    | Email               | Password     |
|---------|---------------------|--------------|
| Admin   | admin@library.com   | Admin@123    |
| Student | ayesha@student.com  | Student@123  |
| Student | bilal@student.com   | Student@123  |
| Student | fatima@student.com  | Student@123  |
| Student | usman@student.com   | Student@123  |

(Fatima and Usman have no borrow history — they demonstrate LINQ Query 3 below.)

## Modules

- **Authentication** — Login / Logout / Session-based auth / Role-based redirects
  (Admin → Dashboard, Student → Borrowing). Passwords are hashed with SHA-256
  before being stored/compared (`AccountController.HashPassword`).
- **Book Management (Admin)** — Add / Update / Delete / View books, with cover
  image upload (`AdminController`, `Views/Admin/*`).
- **Borrowing Management (Student)** — Browse books, borrow, return, and view
  personal borrow history (`BorrowingController`, `Views/Borrowing/*`).
- **File Upload** — Cover images are uploaded via a `multipart/form-data` form,
  saved to `~/Content/images/`, and the relative path is stored in `Books.CoverImage`.
  A default cover (`/Content/images/default-cover.png`) is used if none is provided.

## Required LINQ JOIN Queries (implemented in `AdminController.Dashboard()`)

1. **Query 1** — Student Name, Book Title, Borrow Date
   `BorrowRecords ⨝ Users ⨝ Books`, ordered by most recent borrow.
2. **Query 2** — Book Title, Total Times Borrowed
   `Books` left-joined with `BorrowRecords`, grouped by title, with a count.
3. **Query 3** — Students who never borrowed any book
   `Users` (Role = Student) filtered against the distinct set of `BorrowRecords.UserID`.

All three results are displayed as tables on the Admin Dashboard
(`Views/Admin/Dashboard.cshtml`).

## Architecture

- **MVC** — Controllers: `AccountController`, `AdminController`, `BorrowingController`,
  `HomeController`. Strongly-typed Razor views bound to ViewModels in `Models/ViewModels.cs`.
- **Entity Framework (DB First)** — `Models/BookLibraryContext.cs` defines POCO entity
  classes (`User`, `Book`, `BorrowRecord`) mapped via Data Annotations to the tables
  created by the SQL script, plus the `BookLibraryContext : DbContext`.
- **Bootstrap UI** — Bootstrap 5 + Bootstrap Icons (via CDN) for a responsive,
  styled UI (navbar, admin sidebar, cards, tables, forms) — see `Views/Shared/_Layout.cshtml`.

## Project Structure

```
BookLibraryMVC.sln
BookLibraryMVC/
├── Controllers/        AccountController, AdminController, BorrowingController, HomeController
├── Models/              BookLibraryContext.cs (entities + DbContext), ViewModels.cs
├── Views/
│   ├── Account/         Login.cshtml, Register.cshtml
│   ├── Admin/           Dashboard.cshtml, Books.cshtml, AddBook.cshtml, EditBook.cshtml
│   ├── Borrowing/       Index.cshtml, History.cshtml
│   └── Shared/          _Layout.cshtml
├── Content/images/      default-cover.png + uploaded covers
├── Database/            BookLibrary.sql
├── App_Start/           RouteConfig.cs
├── Global.asax / .cs
└── Web.config
```
