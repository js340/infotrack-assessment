namespace InfoTrack.SolicitorScraper.Api.Models;

public class LocationSearchResult
{
    public string Location { get; init; } = string.Empty;

    public int TotalResults { get; init; }

    public IReadOnlyCollection<SolicitorListing> Listings { get; init; } = [];
}
