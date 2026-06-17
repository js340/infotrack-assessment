using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Scraping;

public interface ISolicitorScraper
{
    Task<IReadOnlyCollection<SolicitorListing>> SearchAsync(
        string location,
        CancellationToken cancellationToken = default);
}
