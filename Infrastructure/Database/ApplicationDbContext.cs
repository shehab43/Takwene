using Domain.Entities;
using Domain.Entities.Artists;
using Domain.Entities.Dsps;
using Domain.Entities.Tracks;
using Domain.Entities.Users;
using Infrastructure.Excetension;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Infrastructure.Database
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<TrackDistribution> TrackDistributions { get; set; }
        public DbSet<Dsp> Dsps { get; set; } 
        
        public DbSet<Artist> Artists { get; set; }

        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            modelBuilder.Entity<Track>()
              .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Artist>().
                HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<User>().
                HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Dsp>().
                HasQueryFilter(x => !x.IsDeleted);

            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var currentUserId = _httpContextAccessor.HttpContext?.User.GetUserId();
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entityentry in entries)
            {
                if (entityentry.State == EntityState.Added)
                {
                    entityentry.Entity.CreatedById = currentUserId ?? string.Empty;
                    entityentry.Entity.CreatedOn = DateTime.UtcNow;
                }
                else if (entityentry.State == EntityState.Modified)
                {
                    if (currentUserId != null)
                    {
                        entityentry.Entity.UpdatedById = currentUserId;
                        entityentry.Entity.UpdatedOn = DateTime.UtcNow;
                    }
                }
                else if (entityentry.State == EntityState.Deleted)
                {
                    entityentry.Entity.IsDeleted = true;
                    entityentry.Entity.DeletedAt = DateTime.UtcNow;
                    entityentry.Entity.DeletedBy = Guid.TryParse(currentUserId, out var deletedById)
                        ? deletedById
                        : null;
                    entityentry.State = EntityState.Modified;
                }
            }

            var result = await base.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}