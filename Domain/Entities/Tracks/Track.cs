using Domain.Entities.Artists;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Tracks
{
    public class Track : BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public string Isr { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }
        public TrackStatus Status { get; set; } = TrackStatus.Draft;
        public Guid ArtistId { get; set; }
        public  Artist Artist { get; set; } = null!;
        public ICollection<TrackDistribution> TrackDistributions { get; set; } = new List<TrackDistribution>();
    }
}
