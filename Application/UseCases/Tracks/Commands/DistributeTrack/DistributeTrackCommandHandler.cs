using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Contracts;
using Domain.Common;
using Domain.Entities.Tracks;
using MediatR;

namespace Application.UseCases.Tracks.Commands.DistributeTrack;

public sealed class DistributeTrackCommandHandler : IRequestHandler<DistributeTrackCommand, Result>
{
    private readonly ITrackRepository _trackRepository;
    private readonly IGenericRepository<TrackDistribution> _distributionRepository;

    public DistributeTrackCommandHandler(
        ITrackRepository trackRepository,
        IGenericRepository<TrackDistribution> distributionRepository)
    {
        _trackRepository = trackRepository;
        _distributionRepository = distributionRepository;
    }

    public async Task<Result> Handle(DistributeTrackCommand request, CancellationToken cancellationToken)
    {
        var distributions = request.DistributeTrackDto.DspIds.Select(dspId => new TrackDistribution
        {
            TrackId = request.TrackId,
            DspId = dspId,
            SubmittedAt = DateTime.UtcNow,
            Status = DistributionStatus.Pending
        });

        await _distributionRepository.AddRangeAsync(distributions);

        // Update track status to Submitted
        var track = new Track { Id = request.TrackId, Status = TrackStatus.Submitted };
        _trackRepository.UpdateInclude(track, nameof(Track.Status));

        return Result.Success();
    }
}
