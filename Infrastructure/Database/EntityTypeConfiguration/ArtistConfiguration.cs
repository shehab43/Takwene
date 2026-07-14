using Domain.Entities.Artists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.EntityTypeConfiguration;

public class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public void Configure(EntityTypeBuilder<Artist> builder)
    {
        builder.ToTable("Artists");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(a => a.Email)
               .IsRequired()
               .HasMaxLength(1000);

        builder.HasIndex(a => a.Email)
               .IsUnique();
               
        builder.Property(a => a.country)
               .IsRequired()
               .HasMaxLength(20);

        // One‑to‑many relationship: Artist -> Tracks
        builder.HasMany(a => a.Tracks)
               .WithOne(t => t.Artist)
               .HasForeignKey(t => t.ArtistId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
