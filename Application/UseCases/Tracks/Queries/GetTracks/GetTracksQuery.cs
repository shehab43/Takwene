using System;
using Application.Abstractions.Pageination;
using Domain.Common;
using Domain.Entities.Tracks;
using MediatR;

namespace Application.UseCases.Tracks.Queries.GetTracks;

public sealed record GetTracksQuery(
    Guid? ArtistId = null,
    string? Genre = null,
    TrackStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 10) : IRequest<Result<PageinatedList<TrackResponse>>>;
