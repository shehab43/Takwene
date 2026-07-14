using Domain.Entities.Tracks;
using Domain.Entities.Artists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.EntityTypeConfiguration;

public class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.ToTable("Tracks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(t => t.Isr)
               .IsRequired()
               .HasMaxLength(12);
        
        builder.HasIndex(t => t.Isr)
               .IsUnique();

        builder.Property(t => t.Genre)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(t => t.ReleaseDate)
               .IsRequired();

        builder.Property(t => t.Status)
               .IsRequired()
               .HasConversion<string>()  
               .HasMaxLength(20);

        // Relationship to Artist (many-to-one)
        builder.HasOne(t => t.Artist)
               .WithMany(a => a.Tracks)
               .HasForeignKey(t => t.ArtistId)
               .OnDelete(DeleteBehavior.Restrict);

        // One‑to‑many: Track -> TrackDistributions
        builder.HasMany(t => t.TrackDistributions)
               .WithOne(td => td.Track)
               .HasForeignKey(td => td.TrackId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
