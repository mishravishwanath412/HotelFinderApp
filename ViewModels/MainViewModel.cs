using System.Collections.ObjectModel;
using HotelFinderApp.Models;
using HotelFinderApp.Services;
namespace HotelFinderApp.ViewModels;
public class MainViewModel : BindableObject
{
    readonly PlacesService service = new();

    string location;
    public string Location
    {
        get => location;
        set
        {
            location = value;
            OnPropertyChanged();
            HandleSearch();
        }

    }

    public ObservableCollection<Hotel> Hotels { get; } = new();

    CancellationTokenSource _cts;
    bool isBusy;
    string message;

    public bool IsBusy
    {
        get => isBusy;
        set { isBusy = value; OnPropertyChanged(); }
    }

    public string Message
    {
        get => message;
        set { message = value; OnPropertyChanged(); }
    }

    async void HandleSearch()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        try
        {
            await Task.Delay(400, _cts.Token);   // 🧘 Debounce (wait for typing to stop)
        }
        catch
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Location) || Location.Length < 3)
        {
            Hotels.Clear();
            Message = "";
            return;
        }

        IsBusy = true;
        Message = "";

        var results = await service.SearchHotelsAsync(Location);

        Hotels.Clear();

        if (results.Count == 0)
        {
            Message = "No results found";
        }

        foreach (var hotel in results)
            Hotels.Add(hotel);

        IsBusy = false;
    }


}
