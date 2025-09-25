using CandleShop.Catalog.Domain.Product;
using CandleShop.Catalog.Infrastructure.Products;
using Microsoft.EntityFrameworkCore;

namespace CandleShop.Catalog.Infrastructure.Data
{
    //For Use Sql Server
    public class CatalogContext : DbContext
    {
        public CatalogContext(DbContextOptions<CatalogContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
        }

        public DbSet<Product> Products=>Set<Product>();
    }
}
