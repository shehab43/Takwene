using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Contracts;
using Domain.Common;
using Domain.Entities.Tracks;
using MediatR;

namespace Application.UseCases.Tracks.Commands.UpdateTrackStatus;

public sealed class UpdateTrackStatusCommandHandler : IRequestHandler<UpdateTrackStatusCommand, Result>
{
    private readonly ITrackRepository _trackRepository;

    public UpdateTrackStatusCommandHandler(ITrackRepository trackRepository)
    {
        _trackRepository = trackRepository;
    }

    public async Task<Result> Handle(UpdateTrackStatusCommand request, CancellationToken cancellationToken)
    {
        var track = new Track { Id = request.TrackId, Status = request.UpdateTrackStatusDto.Status };
        _trackRepository.UpdateInclude(track, nameof(Track.Status));

        return Result.Success();
    }
}
