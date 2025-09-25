using CandleShop.Framework.Domain;
using CandleShop.Framework.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace CandleShop.Framework.Presentation.Data
{
    public class SqlRepository<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : Entity<TId>
    where TId : notnull
    {
        private readonly DbContext _dbContext;
        public readonly DbSet<TEntity> entities;
        public SqlRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
            entities = dbContext.Set<TEntity>();
        }
        public async Task DeleteAsync(TEntity entity)
        {
            entities.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TId Id)
        {
            var entity = await entities.FindAsync(Id);
            return entity;
        }

        public async Task InsertAsync(TEntity entity)
        {
            await entities.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity entity)
        {
            entities.Update(entity);
            await _dbContext.SaveChangesAsync();
        }
    }
}
