using System.ComponentModel;

namespace MauiApp1.ViewModels;

public class BugReportVM : INotifyPropertyChanged
{
    Color backgroundColor = Colors.White;

    public Color BackgroundColor
    {
        get => backgroundColor;
        set
        {
            if (backgroundColor != value)
            {
                backgroundColor = value;
                OnPropertyChanged(nameof(BackgroundColor));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public BugReportVM()
    {
    }

    void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
