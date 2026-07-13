using Domain.Entities;
using Infrastructure.Excetension;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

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

      
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

           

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