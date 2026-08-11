using Microsoft.Data.Sqlite;

namespace SarasaviLibrary.Data;

public static class Database
{
    public static string DbPath => Path.Combine(AppContext.BaseDirectory, "sarasavi.db");
    public static string ConnectionString => $"Data Source={DbPath}";

    public static SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        // SQLite PRAGMA settings are connection-scoped. Apply them to every
        // connection so foreign-key rules work consistently throughout the app.
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
PRAGMA foreign_keys = ON;
PRAGMA busy_timeout = 5000;";
        cmd.ExecuteNonQuery();

        return connection;
    }

    public static void Initialize()
    {
        using var connection = OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserNumber TEXT NOT NULL UNIQUE,
    Name TEXT NOT NULL,
    Sex TEXT NOT NULL,
    Nic TEXT NOT NULL UNIQUE,
    Address TEXT NOT NULL,
    UserType TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS BookTitles (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    BookNumber TEXT NOT NULL UNIQUE,
    Classification TEXT NOT NULL,
    Title TEXT NOT NULL,
    Author TEXT NOT NULL,
    Publisher TEXT NOT NULL,
    Isbn TEXT
);

CREATE TABLE IF NOT EXISTS BookCopies (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    BookTitleId INTEGER NOT NULL,
    AccessionNumber TEXT NOT NULL UNIQUE,
    CopyType TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Available',
    FOREIGN KEY(BookTitleId) REFERENCES BookTitles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Loans (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    CopyId INTEGER NOT NULL,
    LoanDate TEXT NOT NULL,
    DueDate TEXT NOT NULL,
    ReturnDate TEXT,
    Status TEXT NOT NULL,
    FOREIGN KEY(UserId) REFERENCES Users(Id),
    FOREIGN KEY(CopyId) REFERENCES BookCopies(Id)
);

CREATE TABLE IF NOT EXISTS Reservations (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    BookTitleId INTEGER NOT NULL,
    ReservedAt TEXT NOT NULL,
    Status TEXT NOT NULL,
    FOREIGN KEY(UserId) REFERENCES Users(Id),
    FOREIGN KEY(BookTitleId) REFERENCES BookTitles(Id)
);

CREATE TABLE IF NOT EXISTS Notifications (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    Message TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    IsRead INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY(UserId) REFERENCES Users(Id)
);";
        cmd.ExecuteNonQuery();
    }
}
