using SQLite;

namespace LibraryApp.Models;

    [Table("Members")]
    public class Member
    {
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [NotNull, MaxLength(80)] public string Name { get; set; } = "";
    [MaxLength(120)] public string Email { get; set; } = "";
}

