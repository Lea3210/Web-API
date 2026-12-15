using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class CateroriesRepository : ICateroriesRepository
    {
        private readonly ShopContext context;

        public CateroriesRepository(ShopContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await context.Categories.ToListAsync();
        }
    }
}
