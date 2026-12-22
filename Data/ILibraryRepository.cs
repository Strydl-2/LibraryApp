using LibraryApp.Models;
namespace LibraryApp.Data;

public interface ILibraryRepository
{
    Task<IReadOnlyList<Book>> GetBooksAsync();
    Task<int> SaveBookAsync(Book book);
    Task DeleteBookAsync(int id);
    Task<IReadOnlyList<Member>> GetMembersAsync();
    Task<int> SaveMemberAsync(Member member);
    Task DeleteMemberAsync(int memberId);
}