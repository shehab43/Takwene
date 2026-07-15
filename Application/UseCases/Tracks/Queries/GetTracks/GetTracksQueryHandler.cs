using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Pageination;
using Application.Extensions;
using Domain.Abstractions.Contracts;
using Domain.Common;
using Domain.Entities.Tracks;
using MediatR;

namespace Application.UseCases.Tracks.Queries.GetTracks;

public sealed class GetTracksQueryHandler : IRequestHandler<GetTracksQuery, Result<PageinatedList<TrackResponse>>>
{
    private readonly ITrackRepository _trackRepository;

    public GetTracksQueryHandler(ITrackRepository trackRepository)
    {
        _trackRepository = trackRepository;
    }

    public async Task<Result<PageinatedList<TrackResponse>>> Handle(GetTracksQuery request, CancellationToken cancellationToken)
    {
        var query = _trackRepository.GetAll();

        query = Filter(query, request);

        var source = query
            .OrderBy(t => t.Title)
            .Project<TrackResponse>();

        var paginatedList = await PageinatedList<TrackResponse>.CreateAsync(
            source,
            request.PageSize,
            request.PageNumber,
            cancellationToken);

        return Result.Success(paginatedList);
    }

    private static IQueryable<Track> Filter(IQueryable<Track> query, GetTracksQuery request)
    {
        if (request.ArtistId.HasValue)
        {
            query = query.Where(t => t.ArtistId == request.ArtistId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Genre))
        {
            query = query.Where(t => t.Genre == request.Genre);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(t => t.Status == request.Status.Value);
        }

        return query;
    }
}
