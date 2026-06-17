using InfoTrack.SolicitorScraper.Api.Models;
using InfoTrack.SolicitorScraper.Api.Scraping;

namespace InfoTrack.SolicitorScraper.Api.Services;

public class SolicitorSearchService : ISolicitorSearchService
{
    private readonly ISolicitorScraper _solicitorScraper;
    private readonly IReportBuilder _reportBuilder;
    private readonly TimeProvider _timeProvider;

    public SolicitorSearchService(
        ISolicitorScraper solicitorScraper,
        IReportBuilder reportBuilder,
        TimeProvider timeProvider)
    {
        _solicitorScraper = solicitorScraper;
        _reportBuilder = reportBuilder;
        _timeProvider = timeProvider;
    }

    public async Task<SolicitorSearchResponse> SearchAsync(
        SolicitorSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var locations = request.Locations
            .Select(location => location.Trim())
            .Where(location => !string.IsNullOrWhiteSpace(location))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var resultsByLocation = new List<LocationSearchResult>();

        foreach (var location in locations)
        {
            var listings = await _solicitorScraper.SearchAsync(location, cancellationToken);
            var listingArray = listings.ToArray();

            resultsByLocation.Add(new LocationSearchResult
            {
                Location = location,
                TotalResults = listingArray.Length,
                Listings = listingArray
            });
        }

        return new SolicitorSearchResponse
        {
            SearchedAtUtc = _timeProvider.GetUtcNow(),
            Summary = _reportBuilder.Build(resultsByLocation),
            ResultsByLocation = resultsByLocation
        };
    }
}
