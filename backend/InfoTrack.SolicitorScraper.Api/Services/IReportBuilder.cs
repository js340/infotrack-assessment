using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Services;

public interface IReportBuilder
{
    ReportSummary Build(IReadOnlyCollection<LocationSearchResult> resultsByLocation);
}
