using System.Diagnostics;
using LibraryApp.Models;
using SQLite;

namespace LibraryApp.Data;

public class SqliteLibraryRepository : ILibraryRepository
{
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly string _databasePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public SqliteLibraryRepository(string databasePath)
    {
        _databasePath = databasePath;
        Debug.WriteLine($"Database: {_databasePath}");
    }

    private async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        if (_connection is not null) return _connection;
        await _gate.WaitAsync();
        try
        {
            if (_connection is not null) return _connection;
            var connection = new SQLiteAsyncConnection(_databasePath, Flags);
            await connection.CreateTableAsync<Book>();
            await connection.CreateTableAsync<Member>();

            await SeedBooksIfEmptyAsync(connection);
            await SeedMembersIfEmptyAsync(connection);

            _connection = connection;
            return _connection;
        }
        finally { _gate.Release(); }
    }

    public async Task<IReadOnlyList<Book>> GetBooksAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Book>()
                       .OrderBy(b => b.IsOutOfService)
                       .ThenByDescending(b => b.IsAvailable)
                       .ThenBy(b => b.Title)
                       .ToListAsync();
    }

    public async Task<int> SaveBookAsync(Book book)
    {
        var db = await ConnectAsync();
        if (book.Id == 0) await db.InsertAsync(book);
        else await db.UpdateAsync(book);
        return book.Id;
    }

    public async Task DeleteBookAsync(int id)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync<Book>(id);
    }

    public async Task DeleteMemberAsync(int memberId)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync<Member>(memberId);
    }

    public async Task<IReadOnlyList<Member>> GetMembersAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Member>()
                       .OrderBy(m => m.Name)
                       .ToListAsync();
    }

    public async Task<int> SaveMemberAsync(Member member)
    {
        var db = await ConnectAsync();
        if (member.Id == 0) await db.InsertAsync(member);
        else await db.UpdateAsync(member);
        return member.Id;
    }

    private static async Task SeedBooksIfEmptyAsync(SQLiteAsyncConnection db)
    {
        int existing = await db.Table<Book>().CountAsync();
        if (existing > 0) return;

        await db.InsertAllAsync(new[]
        {
            new Book { Title = "Harry Potter ve Felsefe Taşı", Author = "J. K. Rowling", Year = 1997 },
            new Book { Title = "Athena'nın İzi", Author = "Rick Riordan", Year = 2012 },
            new Book { Title = "Hayvan Çiftliği", Author = "George Orwell", Year = 1945 },
            new Book { Title = "Kürk Mantolu Madonna", Author = "Sabahattin Ali", Year = 1943 },
            new Book { Title = "Açlık Oyunları", Author = "Suzanne Collins", Year = 2008 },
            new Book { Title = "Çanlar Kimin İçin Çalıyor", Author = "Ernest Hemingway", Year = 1940 },
            new Book { Title = "Saatleri Ayarlama Enstitüsü", Author = "Ahmet Hamdi Tanpınar", Year = 1961 }
        });
    }
    private static async Task SeedMembersIfEmptyAsync(SQLiteAsyncConnection db)
    {
        int existing = await db.Table<Member>().CountAsync();
        if (existing > 0) return;

        await db.InsertAllAsync(new[]
        {
            new Member { Name = "Ayşe Yılmaz", Email = "ayse.yilmaz@example.com" },
            new Member { Name = "Mehmet Demir", Email = "mehmet.demir@example.com" },
            new Member { Name = "Zeynep Kaya", Email = "zeynep.kaya@example.com" },
            new Member { Name = "Can Öztürk", Email = "can.ozturk@example.com" }
        });
    }
}