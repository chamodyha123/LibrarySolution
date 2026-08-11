using Microsoft.Data.Sqlite;
using SarasaviLibrary.Data;
using System.Data;

namespace SarasaviLibrary.Services;

public class LibraryService
{
    public DataTable GetUsers()
    {
        return Query("SELECT Id, UserNumber, Name, Sex, Nic, Address, UserType FROM Users ORDER BY Id DESC");
    }

    public void AddUser(string name, string sex, string nic, string address, string userType)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(nic))
            throw new InvalidOperationException("Name and NIC are required.");

        using var c = Database.OpenConnection();
        using var tx = c.BeginTransaction();
        var next = ScalarInt(c, tx, "SELECT COALESCE(MAX(Id),0)+1 FROM Users");
        var userNo = $"U{next:0000}";
        using var cmd = c.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO Users(UserNumber,Name,Sex,Nic,Address,UserType) VALUES($no,$name,$sex,$nic,$address,$type)";
        cmd.Parameters.AddWithValue("$no", userNo);
        cmd.Parameters.AddWithValue("$name", name.Trim());
        cmd.Parameters.AddWithValue("$sex", sex);
        cmd.Parameters.AddWithValue("$nic", nic.Trim());
        cmd.Parameters.AddWithValue("$address", address.Trim());
        cmd.Parameters.AddWithValue("$type", userType);
        cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public void UpdateUser(int id, string name, string sex, string nic, string address, string userType)
    {
        Execute("UPDATE Users SET Name=$name,Sex=$sex,Nic=$nic,Address=$address,UserType=$type WHERE Id=$id",
            ("$name", name.Trim()), ("$sex", sex), ("$nic", nic.Trim()), ("$address", address.Trim()), ("$type", userType), ("$id", id));
    }

    public void DeleteUser(int id)
    {
        var loans = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Loans WHERE UserId=$id", ("$id", id)));
        if (loans > 0) throw new InvalidOperationException("This member has loan history and cannot be deleted.");
        var reservations = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Reservations WHERE UserId=$id", ("$id", id)));
        if (reservations > 0) throw new InvalidOperationException("This member has reservation history and cannot be deleted.");
        Execute("DELETE FROM Users WHERE Id=$id", ("$id", id));
    }

    public DataTable GetBooks()
    {
        return Query(@"SELECT bt.Id, bt.BookNumber, bt.Classification, bt.Title, bt.Author, bt.Publisher, bt.Isbn,
            COUNT(bc.Id) AS Copies,
            SUM(CASE WHEN bc.Status='Available' THEN 1 ELSE 0 END) AS Available
            FROM BookTitles bt LEFT JOIN BookCopies bc ON bt.Id=bc.BookTitleId
            GROUP BY bt.Id ORDER BY bt.Id DESC");
    }

    public DataTable GetCopies(int? bookId = null)
    {
        var sql = @"SELECT bc.Id, bt.BookNumber, bt.Title, bc.AccessionNumber, bc.CopyType, bc.Status
                    FROM BookCopies bc JOIN BookTitles bt ON bt.Id=bc.BookTitleId";
        if (bookId.HasValue) sql += " WHERE bt.Id=$id";
        sql += " ORDER BY bt.Title, bc.AccessionNumber";
        return bookId.HasValue ? Query(sql, ("$id", bookId.Value)) : Query(sql);
    }

    public void AddBook(string classification, string title, string author, string publisher, string isbn, int copies, string copyType)
    {
        classification = classification.Trim().ToUpperInvariant();
        if (classification.Length != 1 || !char.IsLetter(classification[0]))
            throw new InvalidOperationException("Classification must be one letter, e.g. A.");
        if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("Book title is required.");
        if (copies < 1 || copies > 10) throw new InvalidOperationException("Copies must be between 1 and 10.");

        using var c = Database.OpenConnection();
        using var tx = c.BeginTransaction();
        using var seq = c.CreateCommand();
        seq.Transaction = tx;
        seq.CommandText = "SELECT COALESCE(MAX(CAST(SUBSTR(BookNumber, 2) AS INTEGER)), 0) + 1 FROM BookTitles WHERE Classification=$c";
        seq.Parameters.AddWithValue("$c", classification);
        var number = Convert.ToInt32(seq.ExecuteScalar());
        var bookNo = $"{classification}{number:0000}";

        using var cmd = c.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO BookTitles(BookNumber,Classification,Title,Author,Publisher,Isbn) VALUES($no,$c,$t,$a,$p,$i); SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$no", bookNo);
        cmd.Parameters.AddWithValue("$c", classification);
        cmd.Parameters.AddWithValue("$t", title.Trim());
        cmd.Parameters.AddWithValue("$a", author.Trim());
        cmd.Parameters.AddWithValue("$p", publisher.Trim());
        cmd.Parameters.AddWithValue("$i", isbn.Trim());
        var id = Convert.ToInt32((long)cmd.ExecuteScalar()!);

        for (var i = 1; i <= copies; i++)
        {
            using var copy = c.CreateCommand();
            copy.Transaction = tx;
            copy.CommandText = "INSERT INTO BookCopies(BookTitleId,AccessionNumber,CopyType,Status) VALUES($id,$acc,$type,'Available')";
            copy.Parameters.AddWithValue("$id", id);
            copy.Parameters.AddWithValue("$acc", $"{bookNo}-{i:00}");
            copy.Parameters.AddWithValue("$type", copyType);
            copy.ExecuteNonQuery();
        }
        tx.Commit();
    }

    public void AddCopy(int bookId, string copyType)
    {
        using var c = Database.OpenConnection();
        using var tx = c.BeginTransaction();
        using var info = c.CreateCommand();
        info.Transaction = tx;
        info.CommandText = "SELECT BookNumber FROM BookTitles WHERE Id=$id";
        info.Parameters.AddWithValue("$id", bookId);
        var bookNo = info.ExecuteScalar()?.ToString() ?? throw new InvalidOperationException("Book not found.");
        var count = ScalarInt(c, tx, "SELECT COUNT(*) FROM BookCopies WHERE BookTitleId=$id", ("$id", bookId));
        if (count >= 10) throw new InvalidOperationException("Maximum 10 copies are allowed per title.");
        using var cmd = c.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO BookCopies(BookTitleId,AccessionNumber,CopyType,Status) VALUES($id,$acc,$type,'Available')";
        cmd.Parameters.AddWithValue("$id", bookId);
        cmd.Parameters.AddWithValue("$acc", $"{bookNo}-{count + 1:00}");
        cmd.Parameters.AddWithValue("$type", copyType);
        cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public void DeleteBook(int id)
    {
        var loans = Convert.ToInt32(Scalar(@"SELECT COUNT(*) FROM Loans l JOIN BookCopies bc ON bc.Id=l.CopyId WHERE bc.BookTitleId=$id", ("$id", id)));
        if (loans > 0) throw new InvalidOperationException("This title has loan history and cannot be deleted.");
        var reservations = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Reservations WHERE BookTitleId=$id", ("$id", id)));
        if (reservations > 0) throw new InvalidOperationException("This title has reservation history and cannot be deleted.");
        Execute("DELETE FROM BookTitles WHERE Id=$id", ("$id", id));
    }

    public DataTable GetLoans(bool activeOnly = false)
    {
        var sql = @"SELECT l.Id, u.UserNumber, u.Name, bc.AccessionNumber, bt.Title,
                    l.LoanDate, l.DueDate, l.ReturnDate, l.Status
                    FROM Loans l JOIN Users u ON u.Id=l.UserId
                    JOIN BookCopies bc ON bc.Id=l.CopyId
                    JOIN BookTitles bt ON bt.Id=bc.BookTitleId";
        if (activeOnly) sql += " WHERE l.Status='Active'";
        sql += " ORDER BY l.Id DESC";
        return Query(sql);
    }

    public void LoanBook(string userNumber, string accessionNumber)
    {
        using var c = Database.OpenConnection();
        using var tx = c.BeginTransaction();

        using var userCmd = c.CreateCommand();
        userCmd.Transaction = tx;
        userCmd.CommandText = "SELECT Id,UserType FROM Users WHERE UserNumber=$u";
        userCmd.Parameters.AddWithValue("$u", userNumber.Trim());
        using var ur = userCmd.ExecuteReader();
        if (!ur.Read()) throw new InvalidOperationException("User not found.");
        var userId = ur.GetInt32(0);
        var userType = ur.GetString(1);
        ur.Close();
        if (userType == "Visitor") throw new InvalidOperationException("Registered Visitors cannot borrow books.");

        var activeCount = ScalarInt(c, tx, "SELECT COUNT(*) FROM Loans WHERE UserId=$id AND Status='Active'", ("$id", userId));
        if (activeCount >= 5) throw new InvalidOperationException("A member can borrow a maximum of 5 books at a time.");

        var overdue = ScalarInt(c, tx, "SELECT COUNT(*) FROM Loans WHERE UserId=$id AND Status='Active' AND date(DueDate) < date('now')", ("$id", userId));
        if (overdue > 0) throw new InvalidOperationException("Member has overdue books. Return them before borrowing again.");

        using var copyCmd = c.CreateCommand();
        copyCmd.Transaction = tx;
        copyCmd.CommandText = "SELECT Id,CopyType,Status FROM BookCopies WHERE AccessionNumber=$a";
        copyCmd.Parameters.AddWithValue("$a", accessionNumber.Trim());
        using var cr = copyCmd.ExecuteReader();
        if (!cr.Read()) throw new InvalidOperationException("Book copy not found.");
        var copyId = cr.GetInt32(0);
        var type = cr.GetString(1);
        var status = cr.GetString(2);
        cr.Close();
        if (type == "Reference") throw new InvalidOperationException("Reference-only copies cannot be borrowed.");
        if (status != "Available") throw new InvalidOperationException($"This copy is currently {status}.");

        var now = DateTime.Today;
        var due = now.AddDays(14);
        using var loan = c.CreateCommand();
        loan.Transaction = tx;
        loan.CommandText = "INSERT INTO Loans(UserId,CopyId,LoanDate,DueDate,Status) VALUES($u,$c,$d,$due,'Active')";
        loan.Parameters.AddWithValue("$u", userId);
        loan.Parameters.AddWithValue("$c", copyId);
        loan.Parameters.AddWithValue("$d", now.ToString("yyyy-MM-dd"));
        loan.Parameters.AddWithValue("$due", due.ToString("yyyy-MM-dd"));
        loan.ExecuteNonQuery();

        Execute(c, tx, "UPDATE BookCopies SET Status='Loaned' WHERE Id=$id", ("$id", copyId));
        tx.Commit();
    }

    public string ReturnBook(string accessionNumber)
    {
        using var c = Database.OpenConnection();
        using var tx = c.BeginTransaction();
        using var cmd = c.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"SELECT l.Id, bc.Id, bc.BookTitleId FROM Loans l
                            JOIN BookCopies bc ON bc.Id=l.CopyId
                            WHERE bc.AccessionNumber=$a AND l.Status='Active'
                            ORDER BY l.Id DESC LIMIT 1";
        cmd.Parameters.AddWithValue("$a", accessionNumber.Trim());
        using var r = cmd.ExecuteReader();
        if (!r.Read()) throw new InvalidOperationException("No active loan exists for this copy.");
        var loanId = r.GetInt32(0);
        var copyId = r.GetInt32(1);
        var titleId = r.GetInt32(2);
        r.Close();

        Execute(c, tx, "UPDATE Loans SET ReturnDate=$d,Status='Returned' WHERE Id=$id", ("$d", DateTime.Today.ToString("yyyy-MM-dd")), ("$id", loanId));

        using var res = c.CreateCommand();
        res.Transaction = tx;
        res.CommandText = "SELECT Id,UserId FROM Reservations WHERE BookTitleId=$b AND Status='Active' ORDER BY datetime(ReservedAt) LIMIT 1";
        res.Parameters.AddWithValue("$b", titleId);
        using var rr = res.ExecuteReader();
        if (rr.Read())
        {
            var reservationId = rr.GetInt32(0);
            var reservedUserId = rr.GetInt32(1);
            rr.Close();
            Execute(c, tx, "UPDATE Reservations SET Status='Fulfilled' WHERE Id=$id", ("$id", reservationId));
            Execute(c, tx, "UPDATE BookCopies SET Status='Reserved' WHERE Id=$id", ("$id", copyId));
            Execute(c, tx, "INSERT INTO Notifications(UserId,Message,CreatedAt,IsRead) VALUES($u,$m,$d,0)",
                ("$u", reservedUserId), ("$m", $"Reserved book is ready for collection. Copy: {accessionNumber}"), ("$d", DateTime.Now.ToString("s")));
            tx.Commit();
            return "Book returned. An outstanding reservation was found; the copy is held and a notification was generated.";
        }
        rr.Close();
        Execute(c, tx, "UPDATE BookCopies SET Status='Available' WHERE Id=$id", ("$id", copyId));
        tx.Commit();
        return "Book returned successfully. The copy is now available.";
    }

    public DataTable GetReservations()
    {
        return Query(@"SELECT r.Id, u.UserNumber, u.Name, bt.BookNumber, bt.Title, r.ReservedAt, r.Status
                      FROM Reservations r JOIN Users u ON u.Id=r.UserId
                      JOIN BookTitles bt ON bt.Id=r.BookTitleId ORDER BY r.ReservedAt DESC");
    }

    public void ReserveBook(string userNumber, string bookNumber)
    {
        using var c = Database.OpenConnection();
        using var tx = c.BeginTransaction();
        using var u = c.CreateCommand();
        u.Transaction = tx;
        u.CommandText = "SELECT Id FROM Users WHERE UserNumber=$n";
        u.Parameters.AddWithValue("$n", userNumber.Trim());
        var userObj = u.ExecuteScalar();
        if (userObj is null) throw new InvalidOperationException("User not found.");
        var userId = Convert.ToInt32((long)userObj);
        using var b = c.CreateCommand();
        b.Transaction = tx;
        b.CommandText = "SELECT Id FROM BookTitles WHERE BookNumber=$n";
        b.Parameters.AddWithValue("$n", bookNumber.Trim().ToUpperInvariant());
        var bookObj = b.ExecuteScalar();
        if (bookObj is null) throw new InvalidOperationException("Book title not found.");
        var bookId = Convert.ToInt32((long)bookObj);

        var duplicate = ScalarInt(c, tx, "SELECT COUNT(*) FROM Reservations WHERE UserId=$u AND BookTitleId=$b AND Status='Active'", ("$u", userId), ("$b", bookId));
        if (duplicate > 0) throw new InvalidOperationException("This user already has an active reservation for the title.");

        Execute(c, tx, "INSERT INTO Reservations(UserId,BookTitleId,ReservedAt,Status) VALUES($u,$b,$d,'Active')",
            ("$u", userId), ("$b", bookId), ("$d", DateTime.Now.ToString("s")));
        tx.Commit();
    }

    public DataTable Inquiry(string term)
    {
        term = term.Trim();
        return Query(@"SELECT bt.BookNumber, bt.Title, bt.Author, bt.Publisher, bt.Isbn,
                      bc.AccessionNumber, bc.CopyType, bc.Status
                      FROM BookTitles bt JOIN BookCopies bc ON bc.BookTitleId=bt.Id
                      WHERE bt.BookNumber LIKE $q OR bc.AccessionNumber LIKE $q OR bt.Title LIKE $q OR bt.Author LIKE $q
                      ORDER BY bt.Title, bc.AccessionNumber", ("$q", $"%{term}%"));
    }

    public DataTable GetNotifications()
    {
        return Query(@"SELECT n.Id,u.UserNumber,u.Name,n.Message,n.CreatedAt,n.IsRead
                      FROM Notifications n JOIN Users u ON u.Id=n.UserId ORDER BY n.Id DESC");
    }

    public (int users, int titles, int copies, int activeLoans, int reservations) GetDashboardCounts()
    {
        return (
            Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Users")),
            Convert.ToInt32(Scalar("SELECT COUNT(*) FROM BookTitles")),
            Convert.ToInt32(Scalar("SELECT COUNT(*) FROM BookCopies")),
            Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Loans WHERE Status='Active'")),
            Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Reservations WHERE Status='Active'"))
        );
    }

    private static DataTable Query(string sql, params (string, object)[] parameters)
    {
        using var c = Database.OpenConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Item1, p.Item2);
        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    private static object Scalar(string sql, params (string, object)[] parameters)
    {
        using var c = Database.OpenConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Item1, p.Item2);
        return cmd.ExecuteScalar() ?? 0;
    }

    private static int ScalarInt(SqliteConnection c, SqliteTransaction tx, string sql, params (string, object)[] parameters)
    {
        using var cmd = c.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Item1, p.Item2);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static void Execute(string sql, params (string, object)[] parameters)
    {
        using var c = Database.OpenConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Item1, p.Item2);
        cmd.ExecuteNonQuery();
    }

    private static void Execute(SqliteConnection c, SqliteTransaction tx, string sql, params (string, object)[] parameters)
    {
        using var cmd = c.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Item1, p.Item2);
        cmd.ExecuteNonQuery();
    }
}
