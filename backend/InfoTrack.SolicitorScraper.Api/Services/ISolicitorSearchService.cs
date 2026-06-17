using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Services;

public interface ISolicitorSearchService
{
    Task<SolicitorSearchResponse> SearchAsync(
        SolicitorSearchRequest request,
        CancellationToken cancellationToken = default);
}
