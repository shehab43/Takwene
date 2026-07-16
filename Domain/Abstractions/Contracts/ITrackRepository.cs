using Domain.Entities.Tracks;

namespace Domain.Abstractions.Contracts;

public interface ITrackRepository : IGenericRepository<Track>
{
    Task<bool> BeUniqueIsr(string isr, CancellationToken cancellationToken);

    Task<bool> TrackExists(Guid trackId, CancellationToken cancellationToken);
}
