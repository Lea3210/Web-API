using Repositories.Models;

namespace Repositories
{
    public interface ICateroriesRepository
    {
        Task<IEnumerable<Category>> GetCategories();
    }
}
