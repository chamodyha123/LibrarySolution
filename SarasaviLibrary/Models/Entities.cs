namespace SarasaviLibrary.Models;

public enum UserType { Member, Visitor }
public enum CopyType { Borrowable, Reference }
public enum CopyStatus { Available, Loaned, Reserved }

public class LibraryUser
{
    public int Id { get; set; }
    public string UserNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public string Sex { get; set; } = "";
    public string Nic { get; set; } = "";
    public string Address { get; set; } = "";
    public UserType UserType { get; set; }
}

public class BookTitle
{
    public int Id { get; set; }
    public string BookNumber { get; set; } = "";
    public string Classification { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string Isbn { get; set; } = "";
}

public class BookCopy
{
    public int Id { get; set; }
    public int BookTitleId { get; set; }
    public string AccessionNumber { get; set; } = "";
    public CopyType CopyType { get; set; }
    public CopyStatus Status { get; set; }
}
