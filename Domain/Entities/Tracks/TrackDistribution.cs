using Domain.Entities.Dsps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Tracks
{
    public class TrackDistribution : BaseEntity
    {
        public Guid TrackId { get; set; }
        public Guid DspId { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DistributionStatus Status { get; set; } = DistributionStatus.Pending;

        public Track Track { get; set; } = null!;
        public Dsp Dsp { get; set; } = null!;
    }
}
