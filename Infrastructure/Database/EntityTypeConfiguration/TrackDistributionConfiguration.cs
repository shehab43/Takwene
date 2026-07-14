using Domain.Entities.Tracks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Database.EntityTypeConfiguration
{
    public class TrackDistributionConfiguration : BaseEntityConfiguration<TrackDistribution>
    {
        public override void Configure(EntityTypeBuilder<TrackDistribution> builder)
        {
            base.Configure(builder);

            builder.ToTable("TrackDistributions");

            builder.Property(d => d.SubmittedAt)
                   .IsRequired();

            builder.Property(d => d.Status)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasOne(d => d.Track)
                   .WithMany(t => t.TrackDistributions)
                   .HasForeignKey(d => d.TrackId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.Dsp)
                   .WithMany(dsp => dsp.TrackDistributions)
                   .HasForeignKey(d => d.DspId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(d => new { d.TrackId, d.DspId })
                   .IsUnique();
        }
    }
}
