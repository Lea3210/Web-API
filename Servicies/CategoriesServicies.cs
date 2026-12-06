using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servicies
{
    public class CategoriesServicies : ICategoriesServicies
    {
        ICateroriesRepository cateroriesRepository;

        public CategoriesServicies(ICateroriesRepository cateroriesRepository)
        {
            this.cateroriesRepository = cateroriesRepository;
        }

        public async Task<IEnumerable<Category>> GetCategory()
        {
            return await cateroriesRepository.GetCategory();
        }
    }
}
