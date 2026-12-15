using Repositories.Models;

namespace Servicies
{
    public interface ICategoriesServicies
    {
        Task<IEnumerable<Category>> GetCategories();
    }
}
