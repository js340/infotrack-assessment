using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Services;

public class ReportBuilder : IReportBuilder
{
    public ReportSummary Build(IReadOnlyCollection<LocationSearchResult> resultsByLocation)
    {
        return new ReportSummary
        {
            LocationsSearched = resultsByLocation.Count,
            TotalListings = resultsByLocation.Sum(result => result.TotalResults),
            LocationsWithResults = resultsByLocation
                .Where(result => result.TotalResults > 0)
                .Select(result => result.Location)
                .ToArray(),
            LocationsWithoutResults = resultsByLocation
                .Where(result => result.TotalResults == 0)
                .Select(result => result.Location)
                .ToArray()
        };
    }
}
