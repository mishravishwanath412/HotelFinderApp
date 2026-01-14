using System.Net.Http.Json;
using HotelFinderApp.Models;

namespace HotelFinderApp.Services;

public class PlacesService
{
    const string ApiKey = "AIzaSyCNCmjU0Vc-cACCovFxgdmaKrl2cb_w5Zo";

    public async Task<List<Hotel>> SearchHotelsAsync(string location)
    {
        string url =
            $"https://maps.googleapis.com/maps/api/place/textsearch/json" +
            $"?query=hotels+in+{Uri.EscapeDataString(location)}&key={ApiKey}";

        using var client = new HttpClient();
        var response = await client.GetFromJsonAsync<PlacesResponse>(url);

        return response?.Results?.Select(p => new Hotel
        {
            Name = p.Name,
            Address = p.Vicinity
        }).ToList() ?? new();
    }
}
