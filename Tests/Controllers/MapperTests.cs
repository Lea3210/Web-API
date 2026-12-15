using AutoMapper;
using DTOs;
using Repositories.Models;

namespace Tests.Controllers
{
    public class MapperTests
    {
        private readonly IMapper mapper = TestMapper.Create();

        [Fact]
        public void UserDTO_HasNoPassword()
        {
            Assert.Null(typeof(UserDTO).GetProperty("Password"));
        }

        [Fact]
        public void User_MapsToUserDTO()
        {
            var user = new User { Id = 3, FirstName = "Dina", LastName = "Levi", Email = "dina@test.com", Password = "secret" };

            UserDTO dto = mapper.Map<UserDTO>(user);

            Assert.Equal(new UserDTO(3, "Dina", "Levi", "dina@test.com"), dto);
        }

        [Fact]
        public void Product_MapsToProductDTO_WithId()
        {
            var product = new Product { ProductId = 7, Name = "Ball", Price = 30, Image = "3.jpg", Description = "a red ball" };

            ProductDTO dto = mapper.Map<ProductDTO>(product);

            Assert.Equal(new ProductDTO(7, "Ball", 30, "3.jpg", "a red ball"), dto);
        }

        [Fact]
        public void Category_MapsToCategoryDTO()
        {
            Assert.Equal("Books", mapper.Map<CategoryDTO>(new Category { Id = 1, Name = "Books" }).name);
        }

        [Fact]
        public void Order_MapsToOrderDTO_WithUserNameAndOneLinePerItem()
        {
            var order = new Order
            {
                Id = 5,
                Date = new DateOnly(2026, 12, 1),
                Sum = 80,
                User = new User { FirstName = "Dina" },
                OrderItems =
                [
                    new OrderItem { Quuantity = 2, Product = new Product { Name = "Ball", Price = 30 } },
                    new OrderItem { Quuantity = 1, Product = new Product { Name = "Book", Price = 20 } }
                ]
            };

            OrderDTO dto = mapper.Map<OrderDTO>(order);

            Assert.Equal(5, dto.Id);
            Assert.Equal(new DateOnly(2026, 12, 1), dto.Date);
            Assert.Equal(80, dto.Sum);
            Assert.Equal("Dina", dto.UserName);
            Assert.Equal(
                new[] { new OrderItemDTO("Ball", 2, 30), new OrderItemDTO("Book", 1, 20) },
                dto.Items);
        }

        // nchar columns come back from SQL Server padded with spaces; DTOs must not carry them to the client.
        [Fact]
        public void PaddedNcharValues_AreTrimmedInAllDTOs()
        {
            var user = new User { Id = 1, FirstName = "Dina    ", LastName = "Levi    ", Email = "dina@test.com    " };
            var product = new Product { ProductId = 1, Name = "Ball    ", Image = "3.jpg   ", Description = "a red ball   ", Price = 30 };
            var order = new Order
            {
                User = user,
                OrderItems = [new OrderItem { Quuantity = 1, Product = product }]
            };

            Assert.Equal(new UserDTO(1, "Dina", "Levi", "dina@test.com"), mapper.Map<UserDTO>(user));
            Assert.Equal(new ProductDTO(1, "Ball", 30, "3.jpg", "a red ball"), mapper.Map<ProductDTO>(product));
            Assert.Equal("Books", mapper.Map<CategoryDTO>(new Category { Name = "Books    " }).name);
            OrderDTO orderDto = mapper.Map<OrderDTO>(order);
            Assert.Equal("Dina", orderDto.UserName);
            Assert.Equal("Ball", orderDto.Items.Single().ProductName);
        }

        [Fact]
        public void NullStrings_StayNull()
        {
            var user = new User { Id = 1, FirstName = null, LastName = "Levi", Email = "dina@test.com" };

            Assert.Null(mapper.Map<UserDTO>(user).FirstName);
        }

        [Fact]
        public void OrderPostDTO_MapsToOrder_WithItemsAndQuantity()
        {
            var orderPost = new OrderPostDTO(1, [new OrderItemPostDTO(7, 3)]);

            Order order = mapper.Map<Order>(orderPost);

            Assert.Equal(1, order.UserId);
            OrderItem item = Assert.Single(order.OrderItems);
            Assert.Equal(7, item.ProductId);
            Assert.Equal(3, item.Quuantity);
        }
    }
}
