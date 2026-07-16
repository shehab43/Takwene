using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Contracts;
using Domain.Entities.Tracks;
using FluentValidation;

namespace Application.UseCases.Tracks.Commands.DistributeTrack;

public sealed class DistributeTrackCommandValidator : AbstractValidator<DistributeTrackCommand>
{
    private readonly ITrackRepository _trackRepository;
    private readonly IDspRepository _dspRepository;
    private readonly IGenericRepository<TrackDistribution> _distributionRepository;

    public DistributeTrackCommandValidator(
        ITrackRepository trackRepository,
        IDspRepository dspRepository,
        IGenericRepository<TrackDistribution> distributionRepository)
    {
        _trackRepository = trackRepository;
        _dspRepository = dspRepository;
        _distributionRepository = distributionRepository;

        RuleFor(x => x.TrackId)
            .NotEmpty().WithMessage("TrackId is required.")
            .MustAsync(async (trackId, ct) => await _trackRepository.DoesEntityExistAsync(trackId, ct))
                      .WithMessage(TrackErrors.NotFound.Description)
                      .WithErrorCode(TrackErrors.NotFound.Code)
            .MustAsync(async (trackId, ct) => await TrackIsDistributable(trackId, ct)).WithMessage(TrackErrors.TrackNotDistributable.Description).WithErrorCode(TrackErrors.TrackNotDistributable.Code);

        RuleFor(x => x.DistributeTrackDto.DspIds)
            .NotEmpty().WithMessage(TrackErrors.DspIdsRequired.Description).WithErrorCode(TrackErrors.DspIdsRequired.Code)
            .MustAsync(async (dspIds, ct) => await AllDspsExist(dspIds, ct)).WithMessage(TrackErrors.DspNotFound.Description).WithErrorCode(TrackErrors.DspNotFound.Code);

        RuleFor(x => x)
            .MustAsync(async (command, ct) => await NoDuplicateDistributions(command, ct)).WithMessage(TrackErrors.DspAlreadyDistributed.Description).WithErrorCode(TrackErrors.DspAlreadyDistributed.Code);
    }

  

    private async Task<bool> TrackIsDistributable(Guid trackId, CancellationToken cancellationToken)
    {
        var track = await _trackRepository.GetByIdAsync(trackId);
        if (track == null) return true; // Already handled by TrackExists rule

        return track.Status == TrackStatus.Draft || track.Status == TrackStatus.Submitted;
    }

    private async Task<bool> AllDspsExist(List<Guid> dspIds, CancellationToken cancellationToken)
    {
        foreach (var dspId in dspIds)
        {
            var exists = await _dspRepository.DoesEntityExistAsync(dspId, cancellationToken);
            if (!exists) return false;
        }
        return true;
    }

    private async Task<bool> NoDuplicateDistributions(DistributeTrackCommand command, CancellationToken cancellationToken)
    {
        foreach (var dspId in command.DistributeTrackDto.DspIds)
        {
            var alreadyDistributed = await _distributionRepository.AnyAsync(
                td => td.TrackId == command.TrackId && td.DspId == dspId,
                cancellationToken);
            if (alreadyDistributed) return false;
        }
        return true;
    }
}
