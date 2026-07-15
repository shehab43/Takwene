using System.Threading;
using System.Threading.Tasks;
using Application.Extensions;
using Domain.Abstractions.Contracts;
using Domain.Common;
using Domain.Entities.Tracks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.UseCases.Tracks.Queries.GetTrackDetails;

public sealed class GetTrackDetailsQueryHandler : IRequestHandler<GetTrackDetailsQuery, Result<TrackDetailsResponse>>
{
    private readonly ITrackRepository _trackRepository;

    public GetTrackDetailsQueryHandler(ITrackRepository trackRepository)
    {
        _trackRepository = trackRepository;
    }

    public async Task<Result<TrackDetailsResponse>> Handle(GetTrackDetailsQuery request, CancellationToken cancellationToken)
    {
        var track = await _trackRepository.GetAll(t => t.Id == request.Id)
            .Include(t => t.Artist)
            .Include(t => t.TrackDistributions)
                .ThenInclude(td => td.Dsp)
            .FirstOrDefaultAsync(cancellationToken);

        if (track == null)
        {
            return Result.Failure<TrackDetailsResponse>(TrackErrors.NotFound);
        }

        var response = track.Map<TrackDetailsResponse>();

        return Result.Success(response);
    }
}
