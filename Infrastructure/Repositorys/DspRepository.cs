using Domain.Abstractions.Contracts;
using Domain.Entities.Dsps;
using Infrastructure.Database;

namespace Infrastructure.Repositorys;

public class DspRepository : GenericRepository<Dsp>, IDspRepository
{
    public DspRepository(ApplicationDbContext appDbContext) : base(appDbContext)
    {
    }
}
