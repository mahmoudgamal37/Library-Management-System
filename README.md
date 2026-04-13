# Library Management System (LMS)

## Overview

A Library Management System built using ASP.NET Core and Entity Framework Core to manage books, authors, categories, members, loans, and fines.

---

## Features

* Manage books, authors, and categories
* Register and manage members
* Borrow and return books
* Automatic fine calculation for overdue books
* Track member status (Active / Suspended)

---

## Technologies Used

* C#
* .NET
* Entity Framework Core
* SQL Server

---

## Project Structure

```
Core/
 ├── Entities
 └── Enums

Infrastructure/
 └── Data
     ├── Configurations
     ├── Seeding
     ├── Migrations
     └── LibraryDbContext

docs/
 ├── documentation.md
 ├── class-diagram.png
 ├── erd.png
 └── schema.png
```

---

## Database Design

* One Author → Many Books
* One Category → Many Books
* One Member → Many Loans
* One Loan → One Fine (optional)

---

## How to Run

1. Clone the repository

```
git clone https://github.com/mahmoudgamal37/Library-Management-System
```

2. Apply migrations

```
Update-Database
```

3. Run the project

---

## Diagrams

### ER Diagram

![ERD](docs/erd.png)

### Class Diagram

![Class Diagram](docs/class-diagram.png)

### Database Schema

![Schema](docs/schema.png)

---

## Documentation

For more details:

* docs/documentation.md

---

## Author

Mahmoud Gamal
