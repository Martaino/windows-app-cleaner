using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Policy;
using System.Windows.Input;

public class MainViewModel: INotifyPropertyChanged
{
    public ICommand ScanCommand { get; }
     public MainViewModel()
    {
        ScanCommand = new RelayCommand(AddItem);
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    private string _statusMessage = "Status Message: Initial Status Message";
    public string StatusMessage
    {
        get
        {
            return _statusMessage;
        }

        set
        {
            if (_statusMessage == value)
            {
                return;
            }

            _statusMessage = value;

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusMessage)));
        }
    }

    public ObservableCollection<AppItem> AppList { get; init; } = [new AppItem() { AppName = "File Explorer", Publisher = "Windows"}, new AppItem() { AppName = "Copilot", Publisher = "Windows" }, new AppItem() { AppName = "Solitaire", Publisher = "Windows" }];

    private AppItem sample = new AppItem { AppName = "File Explorer", Publisher = "Windows" };
    public void AddItem()
    {
        AppList.Add(sample);

        StatusMessage = $"{AppList.Count} apps found";
    }

}

