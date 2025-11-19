namespace MauiApp1;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute("listpage", typeof(Views.ListPage));
        Routing.RegisterRoute("subpage", typeof(Views.SubPage));
    }
}