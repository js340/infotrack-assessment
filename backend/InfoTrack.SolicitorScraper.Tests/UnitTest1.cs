using InfoTrack.SolicitorScraper.Api.Models;
using InfoTrack.SolicitorScraper.Api.Scraping;
using InfoTrack.SolicitorScraper.Api.Services;

namespace InfoTrack.SolicitorScraper.Tests;

public class SolicitorsUrlBuilderTests
{
    [Fact]
    public void BuildConveyancingLocationUrl_BuildsExpectedUrlForLondon()
    {
        var builder = new SolicitorsUrlBuilder();

        var url = builder.BuildConveyancingLocationUrl("London");

        Assert.Equal("https://www.solicitors.com/conveyancing+london.html", url.ToString());
    }

    [Fact]
    public void BuildConveyancingLocationUrl_HandlesSpacesAndCasing()
    {
        var builder = new SolicitorsUrlBuilder();

        var url = builder.BuildConveyancingLocationUrl("  New Castle Upon Tyne  ");

        Assert.Equal("https://www.solicitors.com/conveyancing+new+castle+upon+tyne.html", url.ToString());
    }
}

public class SolicitorHtmlParserTests
{
    [Fact]
    public void Parse_ExtractsSolicitorListingsFromSampleHtml()
    {
        const string sampleHtml = """
            <div class="result-section">
                <div class="result-item">
                    <div class="top-holder">
                        <span class="h2">Alpha &amp; Co Solicitors<span class="rev-results"> (12)</span></span>
                        <div class="phone-block mobile-hidden">
                            <span>Phone:</span>
                            <a rel="noindex" href="tel:02070000000">020 7000 0000</a>
                        </div>
                    </div>
                    <a href="/alpha-and-co-solicitors.html" class="link-map">
                        <i class="fa fa-map-marker"></i>
                        <address>1 High Street, London, EC1 1AA</address>
                    </a>
                    <p>Conveyancing specialists for buying and selling homes.</p>
                    <ul class="list-item">
                        <li><a target="_blank" href="https://www.alpha.example/" rel="nofollow">Website</a></li>
                    </ul>
                </div>
                <div class="banner-block">Ignore me</div>
                <div class="result-item">
                    <div class="top-holder">
                        <span class="h2">Beta Legal<div class="greentick" title="Quality mark"></div></span>
                        <div class="phone-block mobile-hidden">
                            <span>Phone:</span>
                            <a rel="noindex" href="tel:01210000000">0121 000 0000</a>
                        </div>
                    </div>
                    <a href="/beta-legal.html" class="link-map">
                        <address>2 Market Road, Birmingham, B1 1BB</address>
                    </a>
                    <p>Residential conveyancing and property advice.</p>
                    <ul class="list-item">
                        <li><a target="_blank" href="http://beta.example" rel="nofollow">Website</a></li>
                    </ul>
                </div>
            </div>
            """;
        var parser = new SolicitorHtmlParser();

        var listings = parser.Parse(sampleHtml, "London").ToArray();

        Assert.Equal(2, listings.Length);

        Assert.Equal("Alpha & Co Solicitors", listings[0].FirmName);
        Assert.Equal("London", listings[0].Location);
        Assert.Equal("1 High Street, London, EC1 1AA", listings[0].Address);
        Assert.Equal("020 7000 0000", listings[0].PhoneNumber);
        Assert.Equal("https://www.alpha.example/", listings[0].WebsiteUrl);
        Assert.Equal("https://www.solicitors.com/alpha-and-co-solicitors.html", listings[0].ProfileUrl);
        Assert.Contains("Conveyancing", listings[0].AreasOfLaw);

        Assert.Equal("Beta Legal", listings[1].FirmName);
        Assert.Equal("2 Market Road, Birmingham, B1 1BB", listings[1].Address);
        Assert.Equal("0121 000 0000", listings[1].PhoneNumber);
        Assert.Equal("http://beta.example/", listings[1].WebsiteUrl);
        Assert.Equal("https://www.solicitors.com/beta-legal.html", listings[1].ProfileUrl);
    }

    [Fact]
    public void Parse_MergesDuplicateListingsAndPreservesUsefulMissingData()
    {
        const string sampleHtml = """
            <div class="result-section">
                <div class="result-item">
                    <div class="top-holder">
                        <span class="h2">Gamma Legal</span>
                    </div>
                    <a href="/gamma-legal.html" class="link-map">
                        <address>10 High Street, London, EC1 1AA</address>
                    </a>
                    <p>Conveyancing and Family Law advice.</p>
                </div>
                <div class="result-item">
                    <div class="top-holder">
                        <span class="h2"> gamma   legal </span>
                        <div class="phone-block mobile-hidden">
                            <span>Phone:</span>
                            <a rel="noindex" href="tel:02071112222">020 7111 2222</a>
                        </div>
                    </div>
                    <a href="/gamma-legal.html" class="link-map">
                        <address>10   High Street, LONDON, EC1 1AA</address>
                    </a>
                    <p>Conveyancing and Wills &amp; Probate support.</p>
                </div>
            </div>
            """;
        var parser = new SolicitorHtmlParser();

        var listing = Assert.Single(parser.Parse(sampleHtml, "London"));

        Assert.Equal("Gamma Legal", listing.FirmName);
        Assert.Equal("020 7111 2222", listing.PhoneNumber);
        Assert.Equal("10 High Street, London, EC1 1AA", listing.Address);
        Assert.Equal("https://www.solicitors.com/gamma-legal.html", listing.ProfileUrl);
        Assert.Contains("Conveyancing", listing.AreasOfLaw);
        Assert.Contains("Family Law", listing.AreasOfLaw);
        Assert.Contains("Wills and Probate", listing.AreasOfLaw);
        Assert.Equal(listing.AreasOfLaw.Count, listing.AreasOfLaw.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }
}

public class ReportBuilderTests
{
    [Fact]
    public void Build_CalculatesTotalsCorrectly()
    {
        var builder = new ReportBuilder();
        LocationSearchResult[] results =
        [
            new()
            {
                Location = "London",
                TotalResults = 2,
                Listings =
                [
                    new SolicitorListing { FirmName = "Alpha", Location = "London", Address = "1 High Street" },
                    new SolicitorListing { FirmName = "Beta", Location = "London", Address = "2 High Street" }
                ]
            },
            new()
            {
                Location = "Nowhere",
                TotalResults = 0,
                Listings = []
            }
        ];

        var summary = builder.Build(results);

        Assert.Equal(2, summary.LocationsSearched);
        Assert.Equal(2, summary.TotalListings);
        Assert.Equal(["London"], summary.LocationsWithResults);
        Assert.Equal(["Nowhere"], summary.LocationsWithoutResults);
    }
}
