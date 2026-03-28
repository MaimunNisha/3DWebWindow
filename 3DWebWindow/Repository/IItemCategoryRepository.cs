using _3DWebWindow.Models;

namespace _3DWebWindow.Repository
{
    public interface IItemCategoryRepository
    {
        Task<IEnumerable<ItemCategoryModel>> GetAllAsync(string search = "");
        Task<ItemCategoryModel?> GetByIdAsync(int id);
        Task<int> AddAsync(ItemCategoryModel model);
        Task UpdateAsync(ItemCategoryModel model);
        Task DeleteAsync(int id);
    }
}
