#  Sarasavi Library Management System

A modern desktop-based **Library Management System** developed using **C# and .NET 8**. The system is designed to simplify and digitize daily library operations such as member management, book management, borrowing, returns, reservations, catalogue searching, and notifications.

The application provides a clean, modern, and user-friendly interface designed with a focus on **usability, efficiency, and a better library staff experience**.

---

##  Project Overview

The **Sarasavi Library Management System** is designed to replace traditional manual library management processes with a centralized digital solution.

Library staff can manage books, physical book copies, members, loans, returns, and reservations through an intuitive desktop application.

The system also provides a dashboard where important library information can be viewed at a glance.

---

##  Features

###  Dashboard

The dashboard provides an overview of the current library status.

* Total books
* Available book copies
* Active members
* Active loans
* Overdue loans
* Active reservations
* Quick action buttons
* Recent library activity

---

###  Member Management

Manage library members efficiently.

* Add new members
* View member information
* Search members
* Update member details
* Delete members where applicable
* Track member borrowing activity

---

###  Book Management

Manage the library's book catalogue.

* Register new books
* Store ISBN information
* Manage book titles
* Manage authors
* Manage publishers
* Manage categories
* Add physical copies
* Track copy availability
* Search and filter books

---

###  Loan Management

The Loan Desk allows library staff to process book borrowing.

* Select a library member
* Select an available book copy
* Create new loans
* Set loan dates
* Set due dates
* Track active loans
* Identify overdue loans

---

###  Return Management

Process returned books efficiently.

* Search active loans
* Process book returns
* Automatically update book-copy availability
* Track returned books
* Identify overdue returns

---

###  Reservation Management

Manage book reservations.

* Create reservations
* Select members
* Reserve books
* Track reservation status
* Cancel reservations
* Monitor pending reservations

---

###  Catalogue

A dedicated catalogue interface allows staff to quickly find books.

Search using:

* Book title
* Author
* ISBN
* Category

The catalogue also displays book availability.

---

###  Notifications

The notification section provides important library alerts.

Examples include:

* Overdue books
* Active reservations
* Important library updates

---

##  Modern User Interface

The system has been redesigned with a modern UI/UX approach.

### UI improvements include:

* Modern dashboard
* Sidebar navigation
* Clean typography
* Consistent spacing
* Modern cards and panels
* Clear action buttons
* Improved data tables
* Search interfaces
* Status indicators
* Confirmation dialogs
* Success and error feedback
* Improved form layouts
* User-friendly workflows

The interface focuses on reducing unnecessary steps and making common library operations faster for staff.

---

##  Technologies Used

| Technology                | Purpose                   |
| ------------------------- | ------------------------- |
| **C#**                    | Main programming language |
| **.NET 8**                | Application framework     |
| **Windows Forms**         | Desktop user interface    |
| **SQLite**                | Database                  |
| **Entity Framework Core** | Database access and ORM   |
| **Visual Studio 2022**    | Development environment   |
| **Git**                   | Version control           |
| **GitHub**                | Source code management    |

---

##  System Architecture

The application follows a structured architecture separating the user interface, application logic, and database operations.

```text
Sarasavi Library Management System
│
├── User Interface
│   ├── Dashboard
│   ├── Members
│   ├── Books & Copies
│   ├── Loan Desk
│   ├── Returns
│   ├── Reservations
│   ├── Catalogue
│   └── Notifications
│
├── Application Logic
│   ├── Member Management
│   ├── Book Management
│   ├── Loan Management
│   ├── Return Management
│   └── Reservation Management
│
└── Database
    └── SQLite
```

---

##  Main Data Entities

The system manages several core entities.

```text
Member
   │
   └── Loans
          │
          └── Book Copy
                  │
                  └── Book
                        │
                        ├── Author
                        ├── Publisher
                        └── Category

Member
   │
   └── Reservations
          │
          └── Book
```

### Main entities

* Members
* Books
* Book Copies
* Authors
* Publishers
* Categories
* Loans
* Reservations

---

##  Main Library Workflow

### Borrowing a Book

```text
Select Member
      ↓
Select Available Book
      ↓
Select Book Copy
      ↓
Set Loan Date
      ↓
Set Due Date
      ↓
Confirm Loan
      ↓
Book Copy → Borrowed
```

### Returning a Book

```text
Search Active Loan
      ↓
Select Loan
      ↓
Process Return
      ↓
Update Return Date
      ↓
Book Copy → Available
```

### Reserving a Book

```text
Select Member
      ↓
Search Catalogue
      ↓
Select Book
      ↓
Create Reservation
      ↓
Reservation → Active
```

---

##  Database

The application uses **SQLite** as its database.

Entity Framework Core is used to communicate with the database.

The database stores information about:

* Library members
* Books
* Physical book copies
* Authors
* Publishers
* Categories
* Loans
* Reservations

Foreign key relationships are used to maintain data consistency.

---

##  Getting Started

### Prerequisites

Before running the project, install:

* **Visual Studio 2022**
* **.NET 8 SDK**
* Windows operating system

You can verify your .NET installation using:

```bash
dotnet --version
```

---

##  Installation

### 1. Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/Sarasavi-Library-Management-System.git
```

### 2. Open the project

Open:

```text
SarasaviLibrarySolution.sln
```

using Visual Studio 2022.

### 3. Restore dependencies

Visual Studio should automatically restore the required NuGet packages.

Alternatively:

```bash
dotnet restore
```

### 4. Build the project

```bash
dotnet build
```

### 5. Run the application

```bash
dotnet run
```

Or press:

```text
F5
```

inside Visual Studio.

---

##  Database Setup

The application uses SQLite and can create/use the application database automatically.

If an existing database is being used during development, make sure it is located in the expected application directory.

If you want to start with a clean database, remove the existing SQLite database and run the application again.

>  Deleting the database will remove existing library data. Only do this if you do not need the existing data.

---

##  Testing

The main functionality that should be tested includes:

### Member Management

* [ ] Add member
* [ ] View members
* [ ] Search member
* [ ] Update member
* [ ] Delete member

### Book Management

* [ ] Add book
* [ ] Add book copy
* [ ] Search book
* [ ] View book details
* [ ] Check availability

### Loan Management

* [ ] Create loan
* [ ] Verify copy availability
* [ ] Check due date
* [ ] View active loans

### Return Management

* [ ] Search active loan
* [ ] Process return
* [ ] Verify copy becomes available
* [ ] Check overdue status

### Reservation Management

* [ ] Create reservation
* [ ] View reservations
* [ ] Cancel reservation

---

##  Data Integrity

The system uses database relationships and validation to help maintain consistent library records.

Examples:

* A book copy is associated with a specific book.
* A loan is associated with a member and book copy.
* Reservations are associated with members and books.
* Book availability is updated when loans and returns are processed.
* Foreign key relationships help prevent invalid references.

---

## 📱 User Experience Goals

The system was designed around the following UX principles:

### Simplicity

Common tasks should require as few steps as possible.

### Consistency

Buttons, forms, tables, colors, and navigation follow a consistent design language.

### Visibility

Important information such as overdue loans and availability is easy to identify.

### Feedback

Users receive feedback after important operations such as adding, updating, deleting, borrowing, and returning books.

### Error Prevention

Confirmation dialogs and validation help prevent accidental or invalid operations.

---

##  Academic Project

This project was developed as a **Software Engineering project** and demonstrates practical implementation of:

* Object-Oriented Programming
* Database Management
* CRUD Operations
* Entity Framework Core
* Desktop Application Development
* User Interface Design
* User Experience Design
* Software Architecture
* Data Validation
* Relational Database Design
* Version Control

---

##  Future Improvements

Potential future improvements include:

*  User authentication and role-based access
*  Librarian/Admin accounts
*  Advanced analytics dashboard
*  Library usage reports
*  Printable borrowing receipts
*  Email notifications
*  Mobile companion application
*  Cloud database support
*  Automatic database backups
*  Barcode/QR code scanning
*  Advanced book recommendation system
*  Automated overdue notifications

---



##  Project Structure

```text
SarasaviLibrarySolution/
│
├── SarasaviLibrary/
│   ├── Forms/
│   ├── Models/
│   ├── Data/
│   ├── Services/
│   ├── Properties/
│   └── Program.cs
│
├── SarasaviLibrary.sln
├── README.md
├── .gitignore
└── LICENSE
```

> The exact folder structure may vary depending on the current project version.

---

##  Contributing

Contributions, suggestions, and improvements are welcome.

### Steps

1. Fork the repository
2. Create a new branch

```bash
git checkout -b feature/new-feature
```

3. Make your changes
4. Commit your changes

```bash
git commit -m "Add new feature"
```

5. Push the branch

```bash
git push origin feature/new-feature
```

6. Create a Pull Request

---

##  License

This project is intended primarily for **educational and academic purposes**.

If you want to use or modify this project for another purpose, please check the repository license and project ownership requirements.

---

##  Developer

**Chamodyha Peshan**

Software Engineering Undergraduate
NSBM Green University

---

## ⭐ Support

If you find this project useful, consider giving the repository a ⭐ on GitHub.

---

### Library Management System

> **Manage books. Manage members. Manage the library — smarter.** 📚
