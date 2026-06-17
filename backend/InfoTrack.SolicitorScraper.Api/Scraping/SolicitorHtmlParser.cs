using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Scraping;

public class SolicitorHtmlParser : ISolicitorHtmlParser
{
    public IReadOnlyCollection<SolicitorListing> Parse(string html, string location)
    {
        return [];
    }
}
