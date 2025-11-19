using MauiApp1.ViewModels;

namespace MauiApp1.Views;

public partial class ListPage : ContentPage
{
    private ListPageViewModel _viewModel;

    public ListPage()
    {
        InitializeComponent();
        _viewModel = new ListPageViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Regenerate items when the page comes to foreground
        _viewModel.OnPageAppearing();
    }

    private async void OnVisitSubPageClicked(object sender, EventArgs e)
    {
        await _viewModel.VisitSubPage();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
