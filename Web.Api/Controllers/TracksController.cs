using System;
using System.Threading;
using System.Threading.Tasks;
using Application.UseCases.Tracks.Commands.CreateTrack;
using Application.UseCases.Tracks.Commands.DistributeTrack;
using Application.UseCases.Tracks.Commands.UpdateTrackStatus;
using Application.UseCases.Tracks.Queries.GetTrackDetails;
using Application.UseCases.Tracks.Queries.GetTracks;
using Domain.Entities.Tracks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Infrastructure;

namespace Web.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TracksController : ControllerBase
{
    private readonly ISender _sender;

    public TracksController(ISender sender)
    {
        _sender = sender;
    }

    // POST: api/tracks
    [HttpPost]
    public async Task<IActionResult> CreateTrack([FromBody] CreateTrackCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.Problem();
    }

    // GET: api/tracks
    [HttpGet]
    public async Task<IActionResult> GetTracks(
        [FromQuery] Guid? artistId,
        [FromQuery] string? genre,
        [FromQuery] TrackStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTracksQuery(artistId, genre, status, pageNumber, pageSize);
        var result = await _sender.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.Problem();
    }

    // GET: api/tracks/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTrackDetails([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetTrackDetailsQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.Problem();
    }

    // POST: api/tracks/{id}/distribute
    [HttpPost("{id:guid}/distribute")]
    public async Task<IActionResult> DistributeTrack(
        [FromRoute] Guid id,
        [FromBody] DistributeTrackDto dto,
        CancellationToken cancellationToken)
    {
        var command = new DistributeTrackCommand(id, dto);
        var result = await _sender.Send(command, cancellationToken);

        return result.IsSuccess ? NoContent() : result.Problem();
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateTrackStatus(
        [FromRoute] Guid id,
        [FromBody] UpdateTrackStatusDto dto,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTrackStatusCommand(id, dto);
        var result = await _sender.Send(command, cancellationToken);

        return result.IsSuccess ? NoContent() : result.Problem();
    }       
}

