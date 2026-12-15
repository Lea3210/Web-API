using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class OrderRepositoryTests
    {
        private readonly ShopContext context;
        private readonly OrderRepository repository;

        public OrderRepositoryTests()
        {
            context = TestShopContext.Create();
            context.Categories.Add(new Category { Id = 1, Name = "Books" });
            context.Products.Add(new Product { ProductId = 1, Name = "Book", Price = 20, CategoryId = 1, Description = "a book", Image = "1.jpg" });
            context.Users.Add(new User { Id = 1, FirstName = "Dina", LastName = "Levi", Email = "dina@test.com", Password = "x" });
            context.SaveChanges();
            repository = new OrderRepository(context);
        }

        [Fact]
        public async Task AddOrder_SavesOrderWithItems()
        {
            var order = new Order
            {
                UserId = 1,
                Date = new DateOnly(2026, 1, 1),
                Sum = 40,
                OrderItems = [new OrderItem { ProductId = 1, Quuantity = 2 }]
            };

            Order createdOrder = await repository.AddOrder(order);

            Assert.NotEqual(0, createdOrder.Id);
            Assert.Single(context.OrderItems);
        }

        [Fact]
        public async Task GetOrderById_IncludesUserItemsAndProducts()
        {
            var order = new Order { UserId = 1, Sum = 20, OrderItems = [new OrderItem { ProductId = 1, Quuantity = 1 }] };
            await repository.AddOrder(order);
            context.ChangeTracker.Clear();

            Order loadedOrder = await repository.GetOrderById(order.Id);

            Assert.Equal("Dina", loadedOrder.User.FirstName);
            Assert.Equal("Book", loadedOrder.OrderItems.Single().Product.Name);
        }

        [Fact]
        public async Task GetOrderById_UnknownId_ReturnsNull()
        {
            Assert.Null(await repository.GetOrderById(99));
        }
    }
}
