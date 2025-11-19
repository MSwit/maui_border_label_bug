namespace MauiApp1.Views;

public partial class SubPage : ContentPage
{
    public SubPage()
    {
        InitializeComponent();
    }

    private async void OnGoBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
