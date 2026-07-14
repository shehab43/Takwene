namespace Application.UseCases.Artists.Queries.GetArtists;

public sealed record ArtistResponse(
    Guid Id,
    string Name,
    string Email,
    string Country);
