using Domain.Abstractions.Contracts;
using Domain.Entities;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositorys
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ApplicationDbContext _appDbContext;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _dbSet = appDbContext.Set<TEntity>();
        }

        public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
         
            await _dbSet.AddRangeAsync(entities);
        }



        public void Delete(TEntity entity)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
        }

        public async Task<bool> DoesEntityExistAsync(Guid id, CancellationToken cancellationToken) => 
            await _dbSet.AnyAsync(e => e.Id == id && !e.IsDeleted, cancellationToken);

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken)
        {
            return await _dbSet.AsNoTracking().AnyAsync(expression,cancellationToken);
        }
        public IQueryable<TEntity> GetAll() => _dbSet.AsNoTracking().Where(e => !e.IsDeleted);

        public IQueryable<TEntity> GetAll(Expression<Func<TEntity, bool>> expression) => GetAll().Where(expression);
        public async Task<TEntity?> GetByIdAsync(Guid id) => await GetAll().FirstOrDefaultAsync(x => x.Id == id);

        public async Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken) =>
            await GetAll(expression).FirstOrDefaultAsync(cancellationToken);

        public void UpdateInclude(TEntity entity, params string[] modifiedProperties)
        {
            if (!_dbSet.Any(x => x.Id == entity.Id && !x.IsDeleted))
                return;

            var local = _dbSet.Local.FirstOrDefault(x => x.Id == entity.Id);
            EntityEntry entityEntry;

            if (local is null)
                entityEntry = _appDbContext.Entry(entity);
            else
                entityEntry = _appDbContext.ChangeTracker.Entries<TEntity>().FirstOrDefault(x => x.Entity.Id == entity.Id)!;


            foreach (var prop in entityEntry.Properties)
            {
                if (modifiedProperties.Contains(prop.Metadata.Name))
                {
                    prop.CurrentValue = entity.GetType().GetProperty(prop.Metadata.Name)?.GetValue(entity);
                    prop.IsModified = true;
                }
            }

        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            var count = await _appDbContext.SaveChangesAsync(cancellationToken);
            return count;
        }
    }
}
