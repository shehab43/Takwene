using System;
using Domain.Common;
using MediatR;

namespace Application.UseCases.Tracks.Commands.CreateTrack;

public sealed record CreateTrackCommand(CreateTrackDto CreateTrackDto) : IRequest<Result<Guid>>;

public class CreateTrackDto
{
    public string Title { get; set; } = string.Empty;
    public string Isr { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public Guid ArtistId { get; set; }
}
