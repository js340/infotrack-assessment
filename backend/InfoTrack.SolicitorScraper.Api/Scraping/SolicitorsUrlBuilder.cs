namespace InfoTrack.SolicitorScraper.Api.Scraping;

public class SolicitorsUrlBuilder
{
    private const string BaseUrl = "https://www.solicitors.com/search";

    public Uri BuildSearchUrl(string location)
    {
        var escapedLocation = Uri.EscapeDataString(location);

        return new Uri($"{BaseUrl}?location={escapedLocation}");
    }
}
