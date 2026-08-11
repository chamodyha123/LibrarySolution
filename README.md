# Sarasavi Library Management System

A modernized Windows desktop library management system built with **.NET 8 WinForms** and **SQLite**.

## What's improved

### Modern UI / UX
- Clean dashboard with KPI cards for members, titles, copies, active loans, reservations and overdue items.
- Persistent dark sidebar navigation with clear active-state feedback.
- Consistent typography, spacing, borders and teal accent system.
- Cleaner data grids with readable headers, alternating rows and selection states.
- Quick-action buttons on the dashboard for common desk operations.
- Dedicated page titles and contextual descriptions.
- Live date/time display.
- Confirmation dialogs for destructive actions.
- Clear success/error feedback in the bottom status bar.
- Overdue active loans are visually highlighted.

### System reliability improvements
- Book-number generation now avoids duplicate numbers after titles are deleted.
- Members with loan/reservation history cannot be deleted accidentally.
- Book titles with loan/reservation history cannot be deleted accidentally.
- Existing loan, return, reservation and notification workflows are preserved.

## Main features
- Member registration and management
- Book title and physical copy management
- Loan processing with 14-day due dates
- Return processing
- Automatic reservation fulfilment when a reserved title is returned
- Catalogue search by book number, accession number, title or author
- Notifications
- Dashboard statistics
- Overdue loan visibility

## Run
Open `SarasaviLibrarySolution.sln` in Visual Studio 2022 with the .NET 8 SDK installed and run the `SarasaviLibrary` project.

The SQLite database is created automatically beside the application executable as `sarasavi.db`.

## Project structure

- `SarasaviLibrary/UI/MainForm.cs` — modern WinForms interface
- `SarasaviLibrary/Services/LibraryService.cs` — library business logic
- `SarasaviLibrary/Data/Database.cs` — SQLite schema and connection
- `SarasaviLibrary/Models/Entities.cs` — domain models
- `SarasaviLibrary/Program.cs` — application startup


## Important fix in the latest build

The previous UI version had a form-layout bug: input controls and action buttons were being added to a normal `Panel` without positions, so multiple controls could overlap at the same location. This made actions such as **Add Member**, **Register Book**, **Create Reservation**, **Confirm Loan**, and **Accept Return** appear broken.

This version uses a responsive `FlowLayoutPanel` for all data-entry areas, so fields and buttons remain visible and clickable at different window sizes.

Database connections also now enable SQLite foreign keys and a short busy timeout on every connection.

### If you already have an old database

The application database is stored as `sarasavi.db` beside the running executable. If you want a completely fresh test database, close the application and remove that file from the application's output folder, then run the program again. The application will recreate the database automatically.
