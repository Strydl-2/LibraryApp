using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Data;
using LibraryApp.Models;
namespace LibraryApp.ViewModels;

public partial class BooksViewModel : ObservableObject
{
    private readonly ILibraryRepository _repository;
    public ObservableCollection<Book> Books { get; } = [];

    [ObservableProperty]
    private bool _isBusy;
    public BooksViewModel(ILibraryRepository repository) => _repository = repository;

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var books = await _repository.GetBooksAsync();
            Books.Clear();
            foreach (var book in books)
                Books.Add(book);
        }
        finally
        {
            IsBusy = false;
        }
    }
}