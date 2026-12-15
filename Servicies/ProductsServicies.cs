using Repositories;
using Repositories.Models;

namespace Servicies
{
    public class ProductsServicies : IProductsServicies
    {
        private readonly IProductsRepository productsRepository;

        public ProductsServicies(IProductsRepository productsRepository)
        {
            this.productsRepository = productsRepository;
        }

        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice)
        {
            return await productsRepository.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
        }
    }
}
