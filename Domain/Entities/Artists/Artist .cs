using Domain.Entities.Tracks;

namespace Domain.Entities.Artists
{
    public class Artist : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;

        public string country { get; set; } = string.Empty;

        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}
