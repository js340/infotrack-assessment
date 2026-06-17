using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Scraping;

public class SolicitorsComScraper : ISolicitorScraper
{
    private readonly HttpClient _httpClient;
    private readonly ISolicitorHtmlParser _htmlParser;
    private readonly SolicitorsUrlBuilder _urlBuilder;
    private readonly ILogger<SolicitorsComScraper> _logger;

    public SolicitorsComScraper(
        HttpClient httpClient,
        ISolicitorHtmlParser htmlParser,
        SolicitorsUrlBuilder urlBuilder,
        ILogger<SolicitorsComScraper> logger)
    {
        _httpClient = httpClient;
        _htmlParser = htmlParser;
        _urlBuilder = urlBuilder;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<SolicitorListing>> SearchAsync(
        string location,
        CancellationToken cancellationToken = default)
    {
        var searchUrl = _urlBuilder.BuildConveyancingLocationUrl(location);

        _logger.LogInformation(
            "Starting solicitors.com scrape for location {Location} at {SearchUrl}",
            location,
            searchUrl);

        try
        {
            using var response = await _httpClient.GetAsync(searchUrl, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Solicitors.com scrape failed for location {Location}. Status code: {StatusCode}",
                    location,
                    response.StatusCode);

                return [];
            }

            var html = await response.Content.ReadAsStringAsync(cancellationToken);
            var listings = _htmlParser.Parse(html, location);

            _logger.LogInformation(
                "Parsed {ListingCount} solicitor listings for location {Location}",
                listings.Count,
                location);

            return listings;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Solicitors.com scrape timed out for location {Location}", location);

            return [];
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(
                exception,
                "Solicitors.com scrape failed for location {Location}",
                location);

            return [];
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "Solicitors.com scrape could not be completed for location {Location}",
                location);

            return [];
        }
    }
}
