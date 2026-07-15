using System;
using Domain.Entities.Tracks;

namespace Application.UseCases.Tracks.Queries.GetTracks;

public sealed record TrackResponse(
    Guid Id,
    string Title,
    string Isr,
    string Genre,
    DateTime ReleaseDate,
    TrackStatus Status,
    Guid ArtistId,
    string ArtistName);
