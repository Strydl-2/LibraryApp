using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;

namespace LibraryApp.ViewModels;

public partial class ChooseMemberViewModel : ObservableObject, IQueryAttributable
{
    private readonly ILibraryRepository _repository;
    private Book? _book;

    public ObservableCollection<Member> Members { get; } = [];

    [ObservableProperty]
    private string _bookTitle = "";

    [ObservableProperty]
    private Member? _selectedMember;

    public ChooseMemberViewModel(ILibraryRepository repository)
    {
        _repository = repository;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _book = query["Book"] as Book;
        BookTitle = _book?.Title ?? "";
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var members = await _repository.GetMembersAsync();
        Members.Clear();
        foreach (var member in members)
            Members.Add(member);
    }

    async partial void OnSelectedMemberChanged(Member? value)
    {
        var book = _book;
        if (value is null || book is null)
            return;

        _book = null;
        book.BorrowerId = value.Id;
        book.BorrowerName = value.Name;
        book.IsAvailable = false;
        await _repository.SaveBookAsync(book);
        await Shell.Current.GoToAsync("..");
    }
}