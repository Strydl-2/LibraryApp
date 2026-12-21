using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;
namespace LibraryApp.ViewModels;

public partial class BooksViewModel : ObservableObject
{
    private readonly ILibraryRepository _repository;

    public ObservableCollection<Book> Books { get; } = [];

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _bookTitle = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _bookAuthor = "";

    [ObservableProperty]
    private string _bookYear = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFormError))]
    private string _formError = "";

    public bool HasFormError => !string.IsNullOrEmpty(FormError);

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

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        FormError = "";

        int currentYear = DateTime.Now.Year;
        if (!int.TryParse(BookYear.Trim(), out int year) || year < 1 || year > currentYear)
        {
            FormError = $"Please enter a valid year (1–{currentYear}).";
            return;
        }

        var book = new Book
        {
            Title = BookTitle.Trim(),
            Author = BookAuthor.Trim(),
            Year = year
        };

        await _repository.SaveBookAsync(book);
        ClearForm();
        await LoadAsync();
    }

    private bool CanSave() =>
        !string.IsNullOrWhiteSpace(BookTitle) &&
        !string.IsNullOrWhiteSpace(BookAuthor);

    private void ClearForm()
    {
        BookTitle = "";
        BookAuthor = "";
        BookYear = "";
        FormError = "";
    }
}