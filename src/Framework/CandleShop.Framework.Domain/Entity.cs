using CandleShop.Framework.Domain.Contracts;

namespace CandleShop.Framework.Domain
{
    public abstract class Entity<TId> : IEntity<TId>
    where TId : notnull
    {
        protected Entity(TId id)
        {
            Id = id;
        }
        public TId Id { get; init; }
    }
}