using Domain.Entities.Artists;

namespace Domain.Abstractions.Contracts;

public interface IArtistRepository : IGenericRepository<Artist>
{
    // You can add specific methods for Artist here if needed in the future
}
