using LibraryApp.ViewModels;

namespace LibraryApp.Views;

public partial class ChooseMemberPage : ContentPage
{
    private readonly ChooseMemberViewModel _viewModel;

    public ChooseMemberPage(ChooseMemberViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}