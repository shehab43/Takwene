using Application.Extensions;
using Domain.Abstractions.Contracts;
using Domain.Common;
using Domain.Entities.Artists;
using MediatR;

namespace Application.UseCases.Artists.Commands.CreateArtist;

public sealed class CreateArtistCommandHandler : IRequestHandler<CreateArtistCommand, Result<Guid>>
{
    private readonly IArtistRepository _artistRepository;

    public CreateArtistCommandHandler(IArtistRepository artistRepository)
    {
        _artistRepository = artistRepository;
    }

    public async Task<Result<Guid>> Handle(CreateArtistCommand request, CancellationToken cancellationToken)
    {

        var artist = request.CreateArtistDto.Map<Artist>();

        await _artistRepository.AddAsync(artist, cancellationToken);

        return Result.Success(artist.Id);
    }
}
