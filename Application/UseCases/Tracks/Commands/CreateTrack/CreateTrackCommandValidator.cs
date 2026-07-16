using Domain.Abstractions.Contracts;
using Domain.Entities.Tracks;
using FluentValidation;

namespace Application.UseCases.Tracks.Commands.CreateTrack;

public sealed class CreateTrackCommandValidator : AbstractValidator<CreateTrackCommand>
{
    private readonly ITrackRepository _trackRepository;
    private readonly IArtistRepository _artistRepository;

    public CreateTrackCommandValidator(ITrackRepository trackRepository, IArtistRepository artistRepository)
    {
        _trackRepository = trackRepository;
        _artistRepository = artistRepository;

        RuleFor(x => x.CreateTrackDto.Title)
            .NotEmpty().WithMessage(TrackErrors.TitleRequired.Description).WithErrorCode(TrackErrors.TitleRequired.Code)
            .MaximumLength(200).WithMessage(TrackErrors.TitleMaxLength.Description).WithErrorCode(TrackErrors.TitleMaxLength.Code);

        RuleFor(x => x.CreateTrackDto.Isr)
            .NotEmpty().WithMessage(TrackErrors.IsrRequired.Description).WithErrorCode(TrackErrors.IsrRequired.Code)
            .Length(12).WithMessage(TrackErrors.IsrMaxLength.Description).WithErrorCode(TrackErrors.IsrMaxLength.Code)
            .MustAsync(async (isr, cancellationToken) =>
                      await _trackRepository.BeUniqueIsr(isr, cancellationToken)).
                      WithMessage(TrackErrors.IsrConflict.Description)
                      .WithErrorCode(TrackErrors.IsrConflict.Code);

        RuleFor(x => x.CreateTrackDto.Genre)
            .NotEmpty().WithMessage(TrackErrors.GenreRequired.Description).WithErrorCode(TrackErrors.GenreRequired.Code)
            .MaximumLength(50).WithMessage(TrackErrors.GenreMaxLength.Description).WithErrorCode(TrackErrors.GenreMaxLength.Code);

        RuleFor(x => x.CreateTrackDto.ArtistId)
            .NotEmpty().WithMessage("ArtistId is required.")
            .MustAsync(async (artistId, cancellationToken) => await _artistRepository.ArtistExists(artistId, cancellationToken)).WithMessage(TrackErrors.ArtistNotFound.Description).WithErrorCode(TrackErrors.ArtistNotFound.Code);
    }
}
