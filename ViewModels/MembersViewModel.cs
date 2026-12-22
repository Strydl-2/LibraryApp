using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;

namespace LibraryApp.ViewModels;

public partial class MembersViewModel : ObservableObject
{
    private readonly ILibraryRepository _repository;

    public ObservableCollection<Member> Members { get; } = [];

    [ObservableProperty]
    private bool _isBusy;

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

    public MembersViewModel(ILibraryRepository repository)
    {
        _repository = repository;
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

        var member = new Member { Name = MemberName.Trim(), Email = email };
        await _repository.SaveMemberAsync(member);

        MemberName = "";
        MemberEmail = "";
        FormError = "";
        await LoadAsync();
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