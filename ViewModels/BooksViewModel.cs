using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;
using LibraryApp.Services;
using System.Globalization;

namespace LibraryApp.ViewModels;

public partial class BooksViewModel : ObservableObject
{
    private readonly ILibraryRepository _repository;
    private readonly IDialogService _dialogs;
    private int _editingId;
    private bool __selectedBookIsAvailable = true;
    private List<Book> _allBooks = [];

    public ObservableCollection<Book> Books { get; } = [];

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private Book? _selectedBook;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormTitle))]
    [NotifyPropertyChangedFor(nameof(CanLend))]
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
    [NotifyPropertyChangedFor(nameof(CanLend))]
    private bool _bookOutOfService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFormError))]
    private string _formError = "";

    public bool HasFormError => !string.IsNullOrEmpty(FormError);

    public bool CanLend => IsEditing && __selectedBookIsAvailable && !BookOutOfService;

    [ObservableProperty]
    private string _searchText = "";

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
            _allBooks = (await _repository.GetBooksAsync()).ToList();
            ApplyFilter();
        }
        finally
        {
            IsBusy = false;
        }
    }


    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        string query = SearchText.Trim();
        var shown = query.Length == 0
            ? _allBooks
            : _allBooks.Where(b => Matches(b.Title, query) || Matches(b.Author, query)).ToList();

        Books.Clear();
        foreach (var book in shown)
            Books.Add(book);
    }

    private static bool Matches(string text, string query) =>
        CultureInfo.InvariantCulture.CompareInfo.IndexOf(
            text, query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    partial void OnSelectedBookChanged(Book? value)
    {
        if (value is null) return;

        _editingId = value.Id;
        __selectedBookIsAvailable = value.IsAvailable;
        BookTitle = value.Title;
        BookAuthor = value.Author;
        BookYear = value.Year.ToString();
        BookOutOfService = value.IsOutOfService;
        FormError = "";
        IsEditing = true;

        OnPropertyChanged(nameof(CanLend));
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
            IsAvailable = __selectedBookIsAvailable,
            IsOutOfService = BookOutOfService,

            BorrowerId = SelectedBook?.BorrowerId,
            BorrowerName = SelectedBook?.BorrowerName ?? "",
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


    [RelayCommand]
    private async Task LendAsync()
    {
        if (SelectedBook is null)
            return;

        var book = SelectedBook;
        ClearForm();
        await Shell.Current.GoToAsync("ChooseMemberPage", new Dictionary<string, object> { ["Book"] = book });
    }

    private void ClearForm()
    {
        _editingId = 0;
        __selectedBookIsAvailable = true;
        BookTitle = "";
        BookAuthor = "";
        BookYear = "";
        BookOutOfService = false;
        FormError = "";
        IsEditing = false;
        SelectedBook = null;
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (_editingId == 0) return;

        if (!__selectedBookIsAvailable)
        {
            await _dialogs.AlertAsync("Cannot delete", $"\"{BookTitle}\" is on loan and cannot be deleted.");
            return;
        }

        bool confirmed = await _dialogs.ConfirmAsync(
            "Delete book",
            $"Are you sure you want to delete \"{BookTitle}\"?",
            "Delete",
            "Cancel");
        if (!confirmed) return;

        await _repository.DeleteBookAsync(_editingId);
        ClearForm();
        await LoadAsync();
    }
}