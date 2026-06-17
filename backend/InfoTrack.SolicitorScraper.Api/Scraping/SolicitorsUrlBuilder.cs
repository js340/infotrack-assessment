namespace InfoTrack.SolicitorScraper.Api.Scraping;

public class SolicitorsUrlBuilder
{
    private const string BaseUrl = "https://www.solicitors.com";

    public Uri BuildSearchUrl(string location)
    {
        return BuildConveyancingLocationUrl(location);
    }

    public Uri BuildConveyancingLocationUrl(string location)
    {
        var normalisedLocation = location
            .Trim()
            .ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(normalisedLocation))
        {
            return new Uri($"{BaseUrl}/conveyancing.html");
        }

        var locationSlug = string.Join(
            '+',
            normalisedLocation
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(Uri.EscapeDataString));

        return new Uri($"{BaseUrl}/conveyancing+{locationSlug}.html");
    }
}
