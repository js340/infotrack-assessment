namespace InfoTrack.SolicitorScraper.Api.Models;

public class SolicitorListing
{
    public string FirmName { get; init; } = string.Empty;

    public string Location { get; init; } = string.Empty;

    public string Address { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public string? WebsiteUrl { get; init; }

    public string? ProfileUrl { get; init; }

    public IReadOnlyCollection<string> AreasOfLaw { get; init; } = [];
}
