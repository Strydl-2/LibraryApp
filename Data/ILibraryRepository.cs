using LibraryApp.Models;
namespace LibraryApp.Data;

public interface ILibraryRepository
{
    Task<IReadOnlyList<Book>> GetBooksAsync();
    Task<int> SaveBookAsync(Book book);
    Task DeleteBookAsync(int id);
}