using Domain.Entities.Artists;

namespace Domain.Abstractions.Contracts;

public interface IArtistRepository : IGenericRepository<Artist>
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ArtistExists(Guid artistId, CancellationToken cancellationToken);
}
