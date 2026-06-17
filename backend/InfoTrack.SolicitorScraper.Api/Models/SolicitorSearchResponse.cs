namespace InfoTrack.SolicitorScraper.Api.Models;

public class SolicitorSearchResponse
{
    public DateTimeOffset SearchedAtUtc { get; init; }

    public ReportSummary Summary { get; init; } = new();

    public IReadOnlyCollection<LocationSearchResult> ResultsByLocation { get; init; } = [];
}
