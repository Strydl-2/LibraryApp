using SQLite;

namespace LibraryApp.Models;

[Table("books")]
public class Book
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }

    [NotNull, MaxLength(120)] public string Title { get; set; } = "";

    [MaxLength(80)] public string Author { get; set; } = "";
    public int Year { get; set; }

    public bool IsAvailable { get; set; } = true;
    public bool IsOutOfService { get; set; }

    public int? BorrowerId { get; set; }
    [MaxLength(80)] public string BorrowerName { get; set; } = "";

    [Ignore]
    public string Details => $"{Author} · {Year}";

    [Ignore]
    public string StatusText =>
        IsOutOfService ? "Out of service" :
        IsAvailable ? "Available" : $"On Loan to {BorrowerName}";
}