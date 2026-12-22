using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;
using System.Collections.ObjectModel;

namespace LibraryApp.ViewModels;

public partial class MembersViewModel : ObservableObject
{
    private readonly ILibraryRepository _repository;
    private readonly IDialogService _dialogs;
    private int _selectedMemberId;

    public ObservableCollection<Member> Members { get; } = [];

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private Member? _selectedMember;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormTitle))]
    private bool _isEditing;

    public string FormTitle => IsEditing ? "Edit member" : "Add a member";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _memberName = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _memberEmail = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFormError))]
    private string _formError = "";

    public bool HasFormError => FormError.Length > 0;

    public MembersViewModel(ILibraryRepository repository, IDialogService dialogs)
    {
        _repository = repository;
        _dialogs = dialogs;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            var members = await _repository.GetMembersAsync();
            Members.Clear();
            foreach (var member in members)
                Members.Add(member);
        }
        finally
        {
            IsBusy = false;
        }
    }

    partial void OnSelectedMemberChanged(Member? value)
    {
        if (value is null)
            return;

        _selectedMemberId = value.Id;
        MemberName = value.Name;
        MemberEmail = value.Email;
        FormError = "";
        IsEditing = true;
    }

    private bool CanSave() =>
        !string.IsNullOrWhiteSpace(MemberName) && !string.IsNullOrWhiteSpace(MemberEmail);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        string email = MemberEmail.Trim();
        if (!IsValidEmail(email))
        {
            FormError = "Enter a valid email address.";
            return;
        }

        string name = MemberName.Trim();
        var member = new Member { Id = _selectedMemberId, Name = name, Email = email };
        await _repository.SaveMemberAsync(member);

        if (_selectedMemberId != 0)
            await UpdateBorrowerNamesAsync(_selectedMemberId, name);

        ClearForm();
        await LoadAsync();
    }

    private async Task UpdateBorrowerNamesAsync(int memberId, string name)
    {
        var books = await _repository.GetBooksAsync();
        foreach (var book in books.Where(b => b.BorrowerId == memberId))
        {
            book.BorrowerName = name;
            await _repository.SaveBookAsync(book);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (_selectedMemberId == 0)
            return;

        var books = await _repository.GetBooksAsync();
        if (books.Any(b => b.BorrowerId == _selectedMemberId))
        {
            await _dialogs.AlertAsync("Cannot delete", $"{MemberName} has a book on loan and cannot be deleted.");
            return;
        }

        bool confirmed = await _dialogs.ConfirmAsync(
            "Delete member",
            $"Are you sure you want to delete {MemberName}?",
            "Delete",
            "Cancel");
        if (!confirmed)
            return;

        await _repository.DeleteMemberAsync(_selectedMemberId);
        ClearForm();
        await LoadAsync();
    }

    [RelayCommand]
    private void Cancel() => ClearForm();

    private void ClearForm()
    {
        _selectedMemberId = 0;
        MemberName = "";
        MemberEmail = "";
        FormError = "";
        IsEditing = false;
        SelectedMember = null;
    }

    private static bool IsValidEmail(string email)
    {
        if (email.Contains(' '))
            return false;

        string[] parts = email.Split('@');
        if (parts.Length != 2)
            return false;

        string local = parts[0];
        string domain = parts[1];
        int dot = domain.LastIndexOf('.');
        return local.Length > 0 && dot > 0 && dot < domain.Length - 1;
    }
}