using System.Net;
using System.Text.RegularExpressions;
using InfoTrack.SolicitorScraper.Api.Models;

namespace InfoTrack.SolicitorScraper.Api.Scraping;

public class SolicitorHtmlParser : ISolicitorHtmlParser
{
    private static readonly Uri SolicitorsBaseUri = new("https://www.solicitors.com");

    private static readonly Regex ResultItemOpeningTagRegex = new(
        @"<div\b(?=[^>]*\bclass\s*=\s*[""'][^""']*\bresult-item\b)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex DivTagRegex = new(
        @"</?div\b[^>]*>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex FirmNameRegex = new(
        @"<span\b(?=[^>]*\bclass\s*=\s*[""'][^""']*\bh2\b)[^>]*>(?<value>.*?)</span>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex ReviewResultsRegex = new(
        @"<span\b(?=[^>]*\bclass\s*=\s*[""'][^""']*\brev-results\b)[^>]*>.*?</span>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex GreenTickRegex = new(
        @"<div\b(?=[^>]*\bclass\s*=\s*[""'][^""']*\bgreentick\b)[^>]*>.*?</div>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex PhoneRegex = new(
        @"<div\b(?=[^>]*\bclass\s*=\s*[""'][^""']*\bphone-block\b)[^>]*>.*?<a\b[^>]*>(?<value>.*?)</a>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex LinkMapRegex = new(
        @"<a\b(?=[^>]*\bclass\s*=\s*[""'][^""']*\blink-map\b)[^>]*\bhref\s*=\s*[""'](?<href>[^""']+)[""']",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex AddressRegex = new(
        @"<address\b[^>]*>(?<value>.*?)</address>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex AnchorRegex = new(
        @"<a\b[^>]*\bhref\s*=\s*[""'](?<href>[^""']+)[""'][^>]*>(?<text>.*?)</a>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex ScriptAndStyleRegex = new(
        @"<(script|style)\b.*?</\1>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex HtmlTagRegex = new(
        @"<[^>]+>",
        RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex WhitespaceRegex = new(
        @"\s+",
        RegexOptions.Compiled);

    private static readonly Regex TrailingRatingRegex = new(
        @"\s*\(\d+\)\s*$",
        RegexOptions.Compiled);

    private static readonly string[] KnownAreasOfLaw =
    [
        "Conveyancing",
        "Family Law",
        "Wills and Probate",
        "Commercial Property"
    ];

    public IReadOnlyCollection<SolicitorListing> Parse(string html, string location)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return [];
        }

        var listings = new List<SolicitorListing>();

        foreach (var block in GetListingBlocks(html))
        {
            try
            {
                var firmName = ExtractFirmName(block);

                if (string.IsNullOrWhiteSpace(firmName))
                {
                    continue;
                }

                listings.Add(new SolicitorListing
                {
                    FirmName = firmName,
                    Location = location,
                    Address = ExtractAddress(block),
                    PhoneNumber = NullIfWhiteSpace(ExtractPhoneNumber(block)),
                    WebsiteUrl = NullIfWhiteSpace(ExtractWebsiteUrl(block)),
                    ProfileUrl = NullIfWhiteSpace(ExtractProfileUrl(block)),
                    AreasOfLaw = ExtractAreasOfLaw(block)
                });
            }
            catch
            {
                // Skip malformed individual listings while preserving the rest of the page.
            }
        }

        return MergeDuplicateListings(listings);
    }

    private static IReadOnlyCollection<SolicitorListing> MergeDuplicateListings(
        IReadOnlyCollection<SolicitorListing> listings)
    {
        var mergedListings = new List<SolicitorListing>();
        var listingIndexesByKey = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var listing in listings)
        {
            var key = BuildDedupeKey(listing);

            if (listingIndexesByKey.TryGetValue(key, out var existingIndex))
            {
                mergedListings[existingIndex] = MergeListing(mergedListings[existingIndex], listing);
                continue;
            }

            listingIndexesByKey[key] = mergedListings.Count;
            mergedListings.Add(listing);
        }

        return mergedListings;
    }

    private static SolicitorListing MergeListing(SolicitorListing baseListing, SolicitorListing duplicateListing)
    {
        return new SolicitorListing
        {
            FirmName = baseListing.FirmName,
            Location = baseListing.Location,
            Address = string.IsNullOrWhiteSpace(baseListing.Address)
                ? duplicateListing.Address
                : baseListing.Address,
            PhoneNumber = string.IsNullOrWhiteSpace(baseListing.PhoneNumber)
                ? duplicateListing.PhoneNumber
                : baseListing.PhoneNumber,
            WebsiteUrl = string.IsNullOrWhiteSpace(baseListing.WebsiteUrl)
                ? duplicateListing.WebsiteUrl
                : baseListing.WebsiteUrl,
            ProfileUrl = string.IsNullOrWhiteSpace(baseListing.ProfileUrl)
                ? duplicateListing.ProfileUrl
                : baseListing.ProfileUrl,
            AreasOfLaw = baseListing.AreasOfLaw
                .Concat(duplicateListing.AreasOfLaw)
                .Where(areaOfLaw => !string.IsNullOrWhiteSpace(areaOfLaw))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray()
        };
    }

    private static string BuildDedupeKey(SolicitorListing listing)
    {
        return string.Join(
            '|',
            NormalizeDedupePart(listing.FirmName),
            NormalizeDedupePart(listing.Address),
            NormalizeDedupePart(listing.ProfileUrl));
    }

    private static string NormalizeDedupePart(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : WhitespaceRegex.Replace(value, " ").Trim().ToLowerInvariant();
    }

    private static IEnumerable<string> GetListingBlocks(string html)
    {
        var searchIndex = 0;

        while (searchIndex < html.Length)
        {
            var startMatch = ResultItemOpeningTagRegex.Match(html, searchIndex);

            if (!startMatch.Success)
            {
                yield break;
            }

            var openingTagEnd = html.IndexOf('>', startMatch.Index);

            if (openingTagEnd < 0)
            {
                yield break;
            }

            var depth = 1;
            var scanIndex = openingTagEnd + 1;
            var foundBlockEnd = false;

            while (scanIndex < html.Length)
            {
                var divMatch = DivTagRegex.Match(html, scanIndex);

                if (!divMatch.Success)
                {
                    yield return html[startMatch.Index..];
                    yield break;
                }

                if (divMatch.Value.StartsWith("</", StringComparison.Ordinal))
                {
                    depth--;
                }
                else
                {
                    depth++;
                }

                var blockEnd = divMatch.Index + divMatch.Length;

                if (depth == 0)
                {
                    yield return html[startMatch.Index..blockEnd];
                    searchIndex = blockEnd;
                    foundBlockEnd = true;
                    break;
                }

                scanIndex = blockEnd;
            }

            if (!foundBlockEnd)
            {
                yield break;
            }
        }
    }

    private static string ExtractFirmName(string block)
    {
        var match = FirmNameRegex.Match(block);

        if (!match.Success)
        {
            return string.Empty;
        }

        var value = ReviewResultsRegex.Replace(match.Groups["value"].Value, " ");
        value = GreenTickRegex.Replace(value, " ");
        value = CleanText(value);

        return TrailingRatingRegex.Replace(value, string.Empty);
    }

    private static string ExtractAddress(string block)
    {
        return ExtractCleanGroupValue(AddressRegex, block);
    }

    private static string ExtractPhoneNumber(string block)
    {
        return ExtractCleanGroupValue(PhoneRegex, block);
    }

    private static string? ExtractProfileUrl(string block)
    {
        var match = LinkMapRegex.Match(block);

        return match.Success
            ? ToAbsoluteUrl(match.Groups["href"].Value)
            : null;
    }

    private static string? ExtractWebsiteUrl(string block)
    {
        foreach (Match match in AnchorRegex.Matches(block))
        {
            var text = CleanText(match.Groups["text"].Value);

            if (text.Contains("Website", StringComparison.OrdinalIgnoreCase))
            {
                return ToAbsoluteUrl(match.Groups["href"].Value);
            }
        }

        return null;
    }

    private static IReadOnlyCollection<string> ExtractAreasOfLaw(string block)
    {
        var text = CleanText(block);
        var normalisedText = text.Replace("&", "and", StringComparison.Ordinal);

        return KnownAreasOfLaw
            .Where(areaOfLaw => normalisedText.Contains(areaOfLaw, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    private static string ExtractCleanGroupValue(Regex regex, string input)
    {
        var match = regex.Match(input);

        return match.Success
            ? CleanText(match.Groups["value"].Value)
            : string.Empty;
    }

    private static string CleanText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var withoutScripts = ScriptAndStyleRegex.Replace(value, " ");
        var withLineBreaks = Regex.Replace(withoutScripts, @"<br\s*/?>", " ", RegexOptions.IgnoreCase);
        var withoutTags = HtmlTagRegex.Replace(withLineBreaks, " ");
        var decoded = WebUtility.HtmlDecode(withoutTags).Replace('\u00A0', ' ');

        return WhitespaceRegex.Replace(decoded, " ").Trim();
    }

    private static string? ToAbsoluteUrl(string value)
    {
        var trimmedValue = WebUtility.HtmlDecode(value).Trim();

        if (string.IsNullOrWhiteSpace(trimmedValue))
        {
            return null;
        }

        if (trimmedValue.StartsWith("//", StringComparison.Ordinal))
        {
            return $"https:{trimmedValue}";
        }

        if (trimmedValue.StartsWith("/", StringComparison.Ordinal))
        {
            return new Uri(SolicitorsBaseUri, trimmedValue).ToString();
        }

        return Uri.TryCreate(trimmedValue, UriKind.Absolute, out var absoluteUri)
            ? absoluteUri.ToString()
            : new Uri(SolicitorsBaseUri, trimmedValue).ToString();
    }

    private static string? NullIfWhiteSpace(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
