using LibraryApp.Models;
namespace LibraryApp.Data;

public interface ILibraryRepository
{
    Task<IReadOnlyList<Book>> GetBooksAsync();
}