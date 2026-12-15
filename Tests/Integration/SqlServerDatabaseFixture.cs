using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Tests.Integration
{
    // Creates a temporary database on the real SQL Server, builds the tables from the EF model,
    // fills demo data, and deletes the database when the tests finish. 8917_shop is never touched.
    public class SqlServerDatabaseFixture : IAsyncLifetime
    {
        private readonly string connectionString =
            $"Data Source=srv2\\pupils;Initial Catalog=8917_shop_test_{Guid.NewGuid():N};Integrated Security=True;Trust Server Certificate=True";

        public ShopContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ShopContext>().UseSqlServer(connectionString).Options;
            return new ShopContext(options);
        }

        public async Task InitializeAsync()
        {
            using ShopContext context = CreateContext();
            await context.Database.EnsureCreatedAsync();
            await DemoData.FillAsync(context);
        }

        public async Task DisposeAsync()
        {
            using ShopContext context = CreateContext();
            await context.Database.EnsureDeletedAsync();
        }
    }

    [CollectionDefinition(Name)]
    public class SqlServerCollection : ICollectionFixture<SqlServerDatabaseFixture>
    {
        public const string Name = "SQL Server";
    }
}
