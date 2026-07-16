using Domain.Entities.Artists;
using Domain.Entities.Dsps;
using Domain.Entities.Tracks;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // 1. Seed Artists
        if (!await context.Artists.AnyAsync())
        {
            var artists = new List<Artist>
            {
                new Artist { Name = "Ahmed Saad", Email = "ahmed.saad@example.com", country = "Egypt" },
                new Artist { Name = "Amr Diab", Email = "amr.diab@example.com", country = "Egypt" },
                new Artist { Name = "Sherine", Email = "sherine@example.com", country = "Egypt" }
            };

            await context.Artists.AddRangeAsync(artists);
            await context.SaveChangesAsync();
        }

        // 2. Seed DSPs
        if (!await context.Dsps.AnyAsync())
        {
            var dsps = new List<Dsp>
            {
                new Dsp { Name = "Spotify" },
                new Dsp { Name = "Apple Music" },
                new Dsp { Name = "Anghami" }
            };

            await context.Dsps.AddRangeAsync(dsps);
            await context.SaveChangesAsync();
        }

        // 3. Seed Tracks
        if (!await context.Tracks.AnyAsync())
        {
            var artists = await context.Artists.ToListAsync();
            var dsps = await context.Dsps.ToListAsync();

            if (artists.Count >= 3 && dsps.Count >= 3)
            {
                var tracks = new List<Track>
                {
                    new Track { Title = "El Youm El Helw Dah", Isr = "ISR001", Genre = "Pop", ReleaseDate = DateTime.UtcNow.AddMonths(-5), Status = TrackStatus.Distributed, ArtistId = artists[0].Id },
                    new Track { Title = "Wasa3 Wasa3", Isr = "ISR002", Genre = "Shaabi", ReleaseDate = DateTime.UtcNow.AddMonths(-3), Status = TrackStatus.Submitted, ArtistId = artists[0].Id },
                    
                    new Track { Title = "Ya Ana Ya La", Isr = "ISR003", Genre = "Pop", ReleaseDate = DateTime.UtcNow.AddYears(-2), Status = TrackStatus.Distributed, ArtistId = artists[1].Id },
                    new Track { Title = "Tamally Maak", Isr = "ISR004", Genre = "Classic", ReleaseDate = DateTime.UtcNow.AddYears(-20), Status = TrackStatus.Distributed, ArtistId = artists[1].Id },
                    new Track { Title = "Shokran", Isr = "ISR005", Genre = "Pop", ReleaseDate = DateTime.UtcNow.AddMonths(-1), Status = TrackStatus.Draft, ArtistId = artists[1].Id },
                    
                    new Track { Title = "Hobbo Ganna", Isr = "ISR006", Genre = "Pop", ReleaseDate = DateTime.UtcNow.AddYears(-4), Status = TrackStatus.Distributed, ArtistId = artists[2].Id },
                    new Track { Title = "Kadabeen", Isr = "ISR007", Genre = "Drama", ReleaseDate = DateTime.UtcNow.AddYears(-3), Status = TrackStatus.Distributed, ArtistId = artists[2].Id },
                    new Track { Title = "Sabry Aleel", Isr = "ISR008", Genre = "Classic", ReleaseDate = DateTime.UtcNow.AddYears(-15), Status = TrackStatus.Draft, ArtistId = artists[2].Id }
                };

                await context.Tracks.AddRangeAsync(tracks);
                await context.SaveChangesAsync();

                // 4. Seed Track Distributions
                var distributions = new List<TrackDistribution>
                {
                    new TrackDistribution { TrackId = tracks[0].Id, DspId = dsps[0].Id, SubmittedAt = DateTime.UtcNow.AddDays(-10), Status = DistributionStatus.Live },
                    new TrackDistribution { TrackId = tracks[0].Id, DspId = dsps[1].Id, SubmittedAt = DateTime.UtcNow.AddDays(-10), Status = DistributionStatus.Live },
                    new TrackDistribution { TrackId = tracks[0].Id, DspId = dsps[2].Id, SubmittedAt = DateTime.UtcNow.AddDays(-10), Status = DistributionStatus.Live },
                    
                    new TrackDistribution { TrackId = tracks[1].Id, DspId = dsps[2].Id, SubmittedAt = DateTime.UtcNow.AddDays(-1), Status = DistributionStatus.Pending },
                    
                    new TrackDistribution { TrackId = tracks[2].Id, DspId = dsps[0].Id, SubmittedAt = DateTime.UtcNow.AddYears(-1), Status = DistributionStatus.Live },
                    new TrackDistribution { TrackId = tracks[3].Id, DspId = dsps[1].Id, SubmittedAt = DateTime.UtcNow.AddYears(-1), Status = DistributionStatus.Live },
                    new TrackDistribution { TrackId = tracks[5].Id, DspId = dsps[2].Id, SubmittedAt = DateTime.UtcNow.AddYears(-1), Status = DistributionStatus.Live },
                    new TrackDistribution { TrackId = tracks[6].Id, DspId = dsps[0].Id, SubmittedAt = DateTime.UtcNow.AddYears(-1), Status = DistributionStatus.Live },
                };

                await context.TrackDistributions.AddRangeAsync(distributions);
                await context.SaveChangesAsync();
            }
        }
    }
}
