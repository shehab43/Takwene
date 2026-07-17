using Application.Abstractions.Pageination;
using Application.UseCases.Artists.Commands.CreateArtist;
using Application.UseCases.Artists.Queries.GetArtists;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Infrastructure;

namespace Web.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ArtistsController : ControllerBase
{
    private readonly ISender _sender;

    public ArtistsController(ISender sender)
    {
        _sender = sender;
    }

    // GET: api/artists
    [HttpGet]
    public async Task<IActionResult> GetArtists([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new GetArtistsQuery(pageNumber, pageSize);
        var result = await _sender.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.Problem();
    }

    // POST: api/artists
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateArtist([FromBody] CreateArtistCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        // Ideally, we'd use CreatedAtAction to return the URI to get the created resource.
        // For simplicity, we just return Ok with the new ID if successful.
        return result.IsSuccess ? Ok(result.Value) : result.Problem();
    }
}
