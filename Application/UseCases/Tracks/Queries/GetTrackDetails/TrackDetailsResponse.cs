using System;
using System.Collections.Generic;
using Domain.Entities.Tracks;

namespace Application.UseCases.Tracks.Queries.GetTrackDetails;

public sealed record TrackDetailsResponse(
    Guid Id,
    string Title,
    string Isr,
    string Genre,
    DateTime ReleaseDate,
    TrackStatus Status,
    Guid ArtistId,
    string ArtistName,
    List<TrackDistributionResponse> TrackDistributions);

public sealed record TrackDistributionResponse(
    Guid DspId,
    string DspName,
    DateTime SubmittedAt,
    DistributionStatus Status);
