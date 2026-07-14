using Domain.Entities.Tracks;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Dsps
{
    public class Dsp : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<TrackDistribution> TrackDistributions { get; set; } = new List<TrackDistribution>();
    }
}
