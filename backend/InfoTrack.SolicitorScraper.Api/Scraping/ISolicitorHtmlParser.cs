using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Scraping;

public interface ISolicitorHtmlParser
{
    IReadOnlyCollection<SolicitorListing> Parse(string html, string location);
}
