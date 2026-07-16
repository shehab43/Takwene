using Domain.Abstractions.Contracts;
using Domain.Entities.Artists;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace Infrastructure.Repositorys;

public class ArtistRepository(ApplicationDbContext applicationDb) : GenericRepository<Artist>(applicationDb), IArtistRepository
{

    private readonly ApplicationDbContext _context = applicationDb;

    public async Task<bool> ArtistExists(Guid artistId, CancellationToken cancellationToken)
    {
        return await DoesEntityExistAsync(artistId, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default) =>
               await _context.Artists
                   .IgnoreQueryFilters()
                   .AnyAsync(c => c.Email.ToLower() == email.ToLower() && !c.IsDeleted, cancellationToken);


}
