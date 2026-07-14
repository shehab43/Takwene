using Domain.Abstractions.Contracts;
using Domain.Entities.Artists;
using Infrastructure.Database;

namespace Infrastructure.Repositorys;

public class ArtistRepository : GenericRepository<Artist>, IArtistRepository
{
    public ArtistRepository(ApplicationDbContext appDbContext) : base(appDbContext)
    {
    }
}
