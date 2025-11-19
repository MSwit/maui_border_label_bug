using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MauiApp1.ViewModels;

public class ListPageViewModel : INotifyPropertyChanged
{
    private ObservableCollection<BugReportVM> items;

    public ObservableCollection<BugReportVM> Items
    {
        get => items;
        set
        {
            if (items != value)
            {
                items = value;
                OnPropertyChanged(nameof(Items));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public ListPageViewModel()
    {
        Items = new ObservableCollection<BugReportVM>();
        GenerateItems();
    }

    public void OnPageAppearing()
    {
        // Regenerate items when the page appears (comes to foreground)
        GenerateItems();
    }

    private void GenerateItems()
    {
        Items.Clear();
        for (int i = 1; i <= 20; i++)
        {
            Items.Add(new BugReportVM());
        }
    }

    public async Task VisitSubPage()
    {
        await Shell.Current.GoToAsync("subpage");
    }

    void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
