using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Scraping;

public class SolicitorsComScraper : ISolicitorScraper
{
    private readonly ISolicitorHtmlParser _htmlParser;
    private readonly SolicitorsUrlBuilder _urlBuilder;

    public SolicitorsComScraper(ISolicitorHtmlParser htmlParser, SolicitorsUrlBuilder urlBuilder)
    {
        _htmlParser = htmlParser;
        _urlBuilder = urlBuilder;
    }

    public Task<IReadOnlyCollection<SolicitorListing>> SearchAsync(
        string location,
        CancellationToken cancellationToken = default)
    {
        _ = _urlBuilder.BuildSearchUrl(location);
        _ = _htmlParser.Parse(string.Empty, location);

        IReadOnlyCollection<SolicitorListing> placeholderListings =
        [
            new SolicitorListing
            {
                FirmName = $"{location} Legal Partners",
                Location = location,
                Address = $"1 High Street, {location}",
                PhoneNumber = "020 0000 0000",
                WebsiteUrl = "https://example.com",
                ProfileUrl = "https://www.solicitors.com/example-profile",
                AreasOfLaw = ["Conveyancing", "Family Law"]
            },
            new SolicitorListing
            {
                FirmName = $"{location} Solicitors LLP",
                Location = location,
                Address = $"25 Market Road, {location}",
                PhoneNumber = "0121 000 0000",
                WebsiteUrl = "https://example.org",
                ProfileUrl = "https://www.solicitors.com/example-profile-2",
                AreasOfLaw = ["Commercial Property", "Wills and Probate"]
            }
        ];

        return Task.FromResult(placeholderListings);
    }
}
