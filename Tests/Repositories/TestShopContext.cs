using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Tests.Repositories
{
    // A ShopContext backed by an in-memory database. Each call gets a new, empty database.
    public static class TestShopContext
    {
        public static ShopContext Create()
        {
            var options = new DbContextOptionsBuilder<ShopContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ShopContext(options);
        }
    }
}
