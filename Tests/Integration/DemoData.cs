using Repositories.Models;

namespace Tests.Integration
{
    // Demo rows for the temporary test database.
    public static class DemoData
    {
        public const string DinaEmail = "dina@test.com";
        public const string DinaPassword = "Kx9#vT2!mQp7Lw";

        public static Category Books { get; private set; } = null!;
        public static Category Toys { get; private set; } = null!;
        public static User Dina { get; private set; } = null!;
        public static Product CheapBook { get; private set; } = null!;
        public static Product Ball { get; private set; } = null!;

        public static async Task FillAsync(ShopContext context)
        {
            Books = new Category { Name = "Books" };
            Toys = new Category { Name = "Toys" };
            context.Categories.AddRange(Books, Toys);

            CheapBook = new Product { Name = "Cheap book", Price = 10, Category = Books, Description = "a short book", Image = "1.jpg" };
            Ball = new Product { Name = "Ball", Price = 30, Category = Toys, Description = "a red ball", Image = "3.jpg" };
            context.Products.AddRange(
                CheapBook,
                new Product { Name = "Long book", Price = 50, Category = Books, Description = "a long book", Image = "2.jpg" },
                Ball,
                new Product { Name = "Puzzle", Price = 70, Category = Toys, Description = "a big puzzle", Image = "4.jpg" });

            Dina = new User { FirstName = "Dina", LastName = "Levi", Email = DinaEmail, Password = DinaPassword };
            context.Users.Add(Dina);

            await context.SaveChangesAsync();
        }
    }
}
