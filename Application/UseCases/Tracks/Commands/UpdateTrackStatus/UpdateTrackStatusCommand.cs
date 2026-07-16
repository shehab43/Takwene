using System;
using Domain.Common;
using Domain.Entities.Tracks;
using MediatR;

namespace Application.UseCases.Tracks.Commands.UpdateTrackStatus;

public sealed record UpdateTrackStatusCommand(Guid TrackId, UpdateTrackStatusDto UpdateTrackStatusDto) : IRequest<Result>;

public class UpdateTrackStatusDto
{
    public TrackStatus Status { get; set; }
}
