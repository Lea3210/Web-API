using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly ShopContext context;

        public ProductsRepository(ShopContext context)
        {
            this.context = context;
        }

        // position is the page number (from 1), skip is the page size. Filters that are null or empty are not applied.
        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice)
        {
            IQueryable<Product> query = context.Products;
            if (desc != null)
                query = query.Where(product => product.Description.Contains(desc));
            if (minprice.HasValue)
                query = query.Where(product => product.Price >= minprice);
            if (maxprice.HasValue)
                query = query.Where(product => product.Price <= maxprice);
            if (categoryids != null && categoryids.Length > 0)
                query = query.Where(product => categoryids.Contains(product.CategoryId));

            int totalCount = await query.CountAsync();
            List<Product> products = await query
                .OrderBy(product => product.Price)
                .Skip((position - 1) * skip)
                .Take(skip)
                .Include(product => product.Category)
                .ToListAsync();
            return (products, totalCount);
        }

        public async Task<List<Product>> GetProductsByIds(IEnumerable<int> ids)
        {
            return await context.Products.Where(product => ids.Contains(product.ProductId)).ToListAsync();
        }
    }
}
