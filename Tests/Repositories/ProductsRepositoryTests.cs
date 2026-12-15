using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class ProductsRepositoryTests
    {
        private readonly ShopContext context;
        private readonly ProductsRepository repository;

        public ProductsRepositoryTests()
        {
            context = TestShopContext.Create();
            context.Categories.AddRange(
                new Category { Id = 1, Name = "Books" },
                new Category { Id = 2, Name = "Toys" });
            context.Products.AddRange(
                new Product { ProductId = 1, Name = "Cheap book", Price = 10, CategoryId = 1, Description = "a short book", Image = "1.jpg" },
                new Product { ProductId = 2, Name = "Long book", Price = 50, CategoryId = 1, Description = "a long book", Image = "2.jpg" },
                new Product { ProductId = 3, Name = "Ball", Price = 30, CategoryId = 2, Description = "a red ball", Image = "3.jpg" },
                new Product { ProductId = 4, Name = "Puzzle", Price = 70, CategoryId = 2, Description = "a big puzzle", Image = "4.jpg" });
            context.SaveChanges();
            repository = new ProductsRepository(context);
        }

        [Fact]
        public async Task GetProducts_WithoutFilters_ReturnsAllProductsOrderedByPrice()
        {
            var (products, totalCount) = await repository.GetProducts(1, 10, null, [], null, null);

            Assert.Equal(4, totalCount);
            Assert.Equal(new[] { 10, 30, 50, 70 }, products.Select(product => product.Price));
        }

        [Fact]
        public async Task GetProducts_FiltersByDescription()
        {
            var (products, totalCount) = await repository.GetProducts(1, 10, "book", [], null, null);

            Assert.Equal(2, totalCount);
            Assert.All(products, product => Assert.Contains("book", product.Description));
        }

        [Fact]
        public async Task GetProducts_FiltersByPriceRange()
        {
            var (products, _) = await repository.GetProducts(1, 10, null, [], 20, 60);

            Assert.Equal(new[] { 3, 2 }, products.Select(product => product.ProductId));
        }

        [Fact]
        public async Task GetProducts_FiltersByCategories()
        {
            var (products, totalCount) = await repository.GetProducts(1, 10, null, [2], null, null);

            Assert.Equal(2, totalCount);
            Assert.All(products, product => Assert.Equal(2, product.CategoryId));
        }

        [Fact]
        public async Task GetProducts_ReturnsRequestedPage_AndTotalCountOfAllMatches()
        {
            var (products, totalCount) = await repository.GetProducts(2, 3, null, [], null, null);

            Assert.Equal(4, totalCount);
            Assert.Single(products);
            Assert.Equal(70, products[0].Price);
        }

        [Fact]
        public async Task GetProducts_IncludesCategory()
        {
            var (products, _) = await repository.GetProducts(1, 1, null, [], null, null);

            Assert.Equal("Books", products[0].Category.Name);
        }

        [Fact]
        public async Task GetProductsByIds_ReturnsOnlyExistingRequestedProducts()
        {
            var products = await repository.GetProductsByIds([1, 3, 99]);

            Assert.Equal(new[] { 1, 3 }, products.Select(product => product.ProductId).OrderBy(id => id));
        }
    }
}
