using Microsoft.EntityFrameworkCore;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class CateroriesRepository : ICateroriesRepository
    {
        ShopContext context;

        public CateroriesRepository(ShopContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Category>> GetCategory()
        {
            return await context.Categories.ToListAsync();
        }
    }
}
