namespace CandleShop.Framework.Domain.Contracts
{
    public interface IEntity<TId>
    {
         TId Id{ get; }
    }
}