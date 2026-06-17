namespace InfoTrack.SolicitorScraper.Api.Models;

public class ReportSummary
{
    public int LocationsSearched { get; init; }

    public int TotalListings { get; init; }

    public IReadOnlyCollection<string> LocationsWithResults { get; init; } = [];

    public IReadOnlyCollection<string> LocationsWithoutResults { get; init; } = [];
}
