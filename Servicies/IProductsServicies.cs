using Repositories.Models;

namespace Servicies
{
    public interface IProductsServicies
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice);
    }
}