using Domain.Abstractions.Contracts;
using Domain.Entities.Tracks;
using Infrastructure.Database;

namespace Infrastructure.Repositorys;

public class TrackRepository : GenericRepository<Track>, ITrackRepository
{
    public TrackRepository(ApplicationDbContext appDbContext) : base(appDbContext)
    {
    }
}
