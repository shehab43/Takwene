using System;
using System.Collections.Generic;
using Domain.Common;
using MediatR;

namespace Application.UseCases.Tracks.Commands.DistributeTrack;

public sealed record DistributeTrackCommand(Guid TrackId, DistributeTrackDto DistributeTrackDto) : IRequest<Result>;

public class DistributeTrackDto
{
    public List<Guid> DspIds { get; set; } = new();
}
