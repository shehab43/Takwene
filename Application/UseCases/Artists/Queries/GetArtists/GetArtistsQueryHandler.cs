using Application.Abstractions.Pageination;
using Application.Extensions;
using Domain.Abstractions.Contracts;
using Domain.Common;
using MediatR;

namespace Application.UseCases.Artists.Queries.GetArtists;

public sealed class GetArtistsQueryHandler : IRequestHandler<GetArtistsQuery, Result<PageinatedList<ArtistResponse>>>
{
    private readonly IArtistRepository _artistRepository;

    public GetArtistsQueryHandler(IArtistRepository artistRepository)
    {
        _artistRepository = artistRepository;
    }

    public async Task<Result<PageinatedList<ArtistResponse>>> Handle(GetArtistsQuery request, CancellationToken cancellationToken)
    {
        var source = _artistRepository.GetAll()
            .OrderBy(a => a.Name)
            .Project<ArtistResponse>();

        var paginatedList = await PageinatedList<ArtistResponse>.CreateAsync(
            source,
            request.PageSize,
            request.PageNumber,
            cancellationToken);

        return Result.Success(paginatedList);
    }
}
