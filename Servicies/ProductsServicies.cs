using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servicies
{
    public class ProductsServicies : IProductsServicies
    {
        IProductsRepository productsRepository;

        public ProductsServicies()
        {
            IProductsRepository productsRepository;
        }
        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int minprice, int maxprice)
        {
            return await productsRepository.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
        }
    }
}
