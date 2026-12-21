using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;
using LibraryApp.Services;

namespace LibraryApp.ViewModels;

public partial class BooksViewModel : ObservableObject
{
    private readonly ILibraryRepository _repository;
    private readonly IDialogService _dialogs;
    private int _editingId;
    private bool _editingIsAvailable = true;

    public ObservableCollection<Book> Books { get; } = [];

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private Book? _selectedBook;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormTitle))]
    private bool _isEditing;

    public string FormTitle => IsEditing ? "Edit book" : "Add a book";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _bookTitle = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _bookAuthor = "";

    [ObservableProperty]
    private string _bookYear = "";

    [ObservableProperty]
    private bool _bookOutOfService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFormError))]
    private string _formError = "";

    public bool HasFormError => !string.IsNullOrEmpty(FormError);

    public BooksViewModel(ILibraryRepository repository, IDialogService dialogs)
    {
        _repository = repository;
        _dialogs = dialogs;
    }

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

    partial void OnSelectedBookChanged(Book? value)
    {
        if (value is null) return;

        _editingId = value.Id;
        _editingIsAvailable = value.IsAvailable;
        BookTitle = value.Title;
        BookAuthor = value.Author;
        BookYear = value.Year.ToString();
        BookOutOfService = value.IsOutOfService;
        FormError = "";
        IsEditing = true;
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
            Id = _editingId,
            Title = BookTitle.Trim(),
            Author = BookAuthor.Trim(),
            Year = year,
            IsAvailable = _editingIsAvailable,
            IsOutOfService = BookOutOfService
        };

        await _repository.SaveBookAsync(book);
        ClearForm();
        await LoadAsync();
    }

    private bool CanSave() =>
        !string.IsNullOrWhiteSpace(BookTitle) &&
        !string.IsNullOrWhiteSpace(BookAuthor);

    [RelayCommand]
    private void Cancel() => ClearForm();

    private void ClearForm()
    {
        _editingId = 0;
        _editingIsAvailable = true;
        BookTitle = "";
        BookAuthor = "";
        BookYear = "";
        BookOutOfService = false;
        FormError = "";
        IsEditing = false;
        SelectedBook = null;
    }

    [RelayCommand]
    private async Task DeleteAsync(Book? book)
    {
        if (book is null) return;

        if (!book.IsAvailable)
        {
            await _dialogs.AlertAsync("Cannot delete", $"\"{book.Title}\" is on loan and cannot be deleted.");
            return;
        }

        bool confirmed = await _dialogs.ConfirmAsync(
            "Delete book",
            $"Are you sure you want to delete \"{book.Title}\"?",
            "Delete",
            "Cancel");
        if (!confirmed) return;

        await _repository.DeleteBookAsync(book.Id);
        if (_editingId == book.Id) ClearForm();
        await LoadAsync();
    }
}