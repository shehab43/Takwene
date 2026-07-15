using System;
using Domain.Common;
using MediatR;

namespace Application.UseCases.Tracks.Queries.GetTrackDetails;

public sealed record GetTrackDetailsQuery(Guid Id) : IRequest<Result<TrackDetailsResponse>>;
