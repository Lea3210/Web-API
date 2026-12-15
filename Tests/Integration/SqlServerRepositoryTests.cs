using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Models;

namespace Tests.Integration
{
    // Runs the real repositories against SQL Server, to catch what EF InMemory can't:
    // SQL translation, nchar padding, column lengths and foreign keys.
    [Collection(SqlServerCollection.Name)]
    [Trait("Category", "Integration")]
    public class SqlServerRepositoryTests
    {
        private readonly SqlServerDatabaseFixture database;

        public SqlServerRepositoryTests(SqlServerDatabaseFixture database)
        {
            this.database = database;
        }

        [Fact]
        public async Task GetProducts_AllFilters_AreTranslatedToSql()
        {
            using ShopContext context = database.CreateContext();
            var repository = new ProductsRepository(context);

            var (products, totalCount) = await repository.GetProducts(1, 10, "book", [DemoData.Books.Id], 5, 60);

            Assert.Equal(2, totalCount);
            Assert.Equal(new[] { 10, 50 }, products.Select(product => product.Price));
            Assert.All(products, product => Assert.NotNull(product.Category));
        }

        [Fact]
        public async Task GetProducts_Paging_ReturnsSecondPage()
        {
            using ShopContext context = database.CreateContext();
            var repository = new ProductsRepository(context);

            var (products, totalCount) = await repository.GetProducts(2, 3, null, [], null, null);

            Assert.Equal(4, totalCount);
            Assert.Equal(70, Assert.Single(products).Price);
        }

        [Fact]
        public async Task NcharColumns_ArePaddedWithSpaces()
        {
            using ShopContext context = database.CreateContext();
            var repository = new UserRepository(context);

            User user = await repository.GetUserById(DemoData.Dina.Id);

            Assert.Equal(30, user.Email.Length); // email is nchar(30)
            Assert.Equal(DemoData.DinaEmail, user.Email.TrimEnd());
        }

        [Fact]
        public async Task LoginUser_Works_DespiteNcharPadding()
        {
            using ShopContext context = database.CreateContext();
            var repository = new UserRepository(context);

            User user = await repository.LoginUser(new LoginUser { lemail = DemoData.DinaEmail, lpassword = DemoData.DinaPassword });

            Assert.Equal(DemoData.Dina.Id, user.Id);
        }

        [Fact]
        public async Task AddUser_EmailLongerThanColumn_IsRejectedByDatabase()
        {
            using ShopContext context = database.CreateContext();
            var repository = new UserRepository(context);
            var user = new User { FirstName = "Long", LastName = "Email", Email = new string('a', 31) + "@test.com", Password = "x" };

            await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddUser(user));
        }

        [Fact]
        public async Task AddOrder_ThenGetOrderById_LoadsUserItemsAndProducts()
        {
            int orderId;
            using (ShopContext context = database.CreateContext())
            {
                var order = new Order
                {
                    UserId = DemoData.Dina.Id,
                    Date = new DateOnly(2026, 12, 15),
                    Sum = 50,
                    OrderItems =
                    [
                        new OrderItem { ProductId = DemoData.CheapBook.ProductId, Quuantity = 2 },
                        new OrderItem { ProductId = DemoData.Ball.ProductId, Quuantity = 1 }
                    ]
                };
                orderId = (await new OrderRepository(context).AddOrder(order)).Id;
            }

            using ShopContext readContext = database.CreateContext();
            Order loadedOrder = await new OrderRepository(readContext).GetOrderById(orderId);

            Assert.Equal("Dina", loadedOrder.User.FirstName.TrimEnd());
            Assert.Equal(
                new[] { "Ball", "Cheap book" },
                loadedOrder.OrderItems.Select(item => item.Product.Name.TrimEnd()).OrderBy(name => name));
        }

        [Fact]
        public async Task AddOrder_UnknownUser_IsRejectedByForeignKey()
        {
            using ShopContext context = database.CreateContext();
            var order = new Order { UserId = 999999, Date = new DateOnly(2026, 12, 15), Sum = 0 };

            await Assert.ThrowsAsync<DbUpdateException>(() => new OrderRepository(context).AddOrder(order));
        }

        [Fact]
        public async Task GetProductsByIds_ReturnsOnlyExistingProducts()
        {
            using ShopContext context = database.CreateContext();
            var repository = new ProductsRepository(context);

            var products = await repository.GetProductsByIds([DemoData.Ball.ProductId, 999999]);

            Assert.Equal(DemoData.Ball.ProductId, Assert.Single(products).ProductId);
        }
    }
}
