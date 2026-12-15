using Repositories;
using Repositories.Models;

namespace Servicies
{
    public class CategoriesServicies : ICategoriesServicies
    {
        private readonly ICateroriesRepository categoriesRepository;

        public CategoriesServicies(ICateroriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await categoriesRepository.GetCategories();
        }
    }
}
