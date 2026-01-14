namespace HotelFinderApp.Models;

public class PlacesResponse
{
    public List<PlaceResult> Results { get; set; }
}

public class PlaceResult
{
    public string Name { get; set; }
    public string Vicinity { get; set; }
}
