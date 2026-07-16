using Domain.Abstractions.Contracts;
using Domain.Entities.Artists;
using Domain.Entities.Tracks;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositorys;

public class TrackRepository(ApplicationDbContext applicationDb) : GenericRepository<Track>(applicationDb), ITrackRepository
{
    private readonly ApplicationDbContext _context = applicationDb;

    public async Task<bool> BeUniqueIsr(string isr, CancellationToken cancellationToken)
    {
        var isrExists = await _context.Tracks.AnyAsync(t => t.Isr == isr, cancellationToken);
        return !isrExists;
    }

    public async Task<bool> TrackExists(Guid trackId, CancellationToken cancellationToken) =>
            await DoesEntityExistAsync(trackId, cancellationToken);
    
}
