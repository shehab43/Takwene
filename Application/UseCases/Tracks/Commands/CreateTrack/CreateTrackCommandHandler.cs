using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Extensions;
using Domain.Abstractions.Contracts;
using Domain.Common;
using Domain.Entities.Tracks;
using MediatR;

namespace Application.UseCases.Tracks.Commands.CreateTrack;

public sealed class CreateTrackCommandHandler : IRequestHandler<CreateTrackCommand, Result<Guid>>
{
    private readonly ITrackRepository _trackRepository;

    public CreateTrackCommandHandler(ITrackRepository trackRepository)
    {
        _trackRepository = trackRepository;
    }

    public async Task<Result<Guid>> Handle(CreateTrackCommand request, CancellationToken cancellationToken)
    {
        var track = request.CreateTrackDto.Map<Track>();
        track.Status = TrackStatus.Draft; // default status on creation

        await _trackRepository.AddAsync(track, cancellationToken);

        return Result.Success(track.Id);
    }
}
