namespace LibraryApp.Services;

public class DialogService : IDialogService
{
    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel) =>
        Shell.Current.DisplayAlertAsync(title, message, accept, cancel);

    public Task AlertAsync(string title, string message) =>
        Shell.Current.DisplayAlertAsync(title, message, "OK");
}