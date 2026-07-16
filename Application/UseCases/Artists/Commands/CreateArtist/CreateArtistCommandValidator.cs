using Domain.Abstractions.Contracts;
using Domain.Entities.Artists;
using FluentValidation;

namespace Application.UseCases.Artists.Commands.CreateArtist;

public sealed class CreateArtistCommandValidator : AbstractValidator<CreateArtistCommand>
{
    private readonly IArtistRepository _artistRepository;

    public CreateArtistCommandValidator(IArtistRepository artistRepository)
    {
        _artistRepository = artistRepository;

        RuleFor(x => x.CreateArtistDto.Name)
            
            .NotEmpty().WithMessage(ArtistErrors.NameIsRequired.Description)
            .MaximumLength(100).WithMessage(ArtistErrors.NameMaxLength.Description);

        RuleFor(x => x.CreateArtistDto.Email)
            .NotEmpty().WithMessage(ArtistErrors.EmailIsRequired.Description)
            .EmailAddress().WithMessage(ArtistErrors.EmailIsInvalid.Description)
            .MaximumLength(1000).WithMessage(ArtistErrors.EmailMaxLength.Description)
            .MustAsync(async (data, cancellationToken) =>
                !await artistRepository.ExistsByEmailAsync(data, cancellationToken))
                .WithMessage(ArtistErrors.EmailConflict.Description)
                .WithErrorCode(ArtistErrors.EmailConflict.Code);


            RuleFor(x => x.CreateArtistDto.country)
            .NotEmpty().WithMessage(ArtistErrors.CountryIsRequired.Description)
            .MaximumLength(20).WithMessage(ArtistErrors.CountryMaxLength.Description);
    }

}
