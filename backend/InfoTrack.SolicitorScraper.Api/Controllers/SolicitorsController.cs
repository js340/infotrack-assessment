using InfoTrack.SolicitorScraper.Api.Models;
using InfoTrack.SolicitorScraper.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoTrack.SolicitorScraper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SolicitorsController : ControllerBase
{
    private readonly ISolicitorSearchService _solicitorSearchService;

    public SolicitorsController(ISolicitorSearchService solicitorSearchService)
    {
        _solicitorSearchService = solicitorSearchService;
    }

    [HttpPost("search")]
    [ProducesResponseType(typeof(SolicitorSearchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SolicitorSearchResponse>> SearchAsync(
        [FromBody]
        SolicitorSearchRequest request,
        CancellationToken cancellationToken)
    {
        if (!request.Locations.Any(location => !string.IsNullOrWhiteSpace(location)))
        {
            return BadRequest("At least one location is required.");
        }

        var response = await _solicitorSearchService.SearchAsync(request, cancellationToken);

        return Ok(response);
    }
}
