namespace CandleShop.Framework.Domain.Contracts
{
    public interface IRepository<TEntity,TId>
    where TEntity:Entity<TId>
    where TId: notnull
    {
        Task InsertAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(TEntity entity);
        Task<TEntity?> GetByIdAsync(TId Id);
    }
}