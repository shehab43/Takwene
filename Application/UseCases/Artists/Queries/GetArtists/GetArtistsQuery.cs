using Application.Abstractions.Pageination;
using Domain.Common;
using MediatR;

namespace Application.UseCases.Artists.Queries.GetArtists;

public sealed record GetArtistsQuery(
    int PageNumber = 1,
    int PageSize = 10) : IRequest<Result<PageinatedList<ArtistResponse>>>;
