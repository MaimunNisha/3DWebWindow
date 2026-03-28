using _3DWebWindow.Models;

namespace _3DWebWindow.Repository
{
    public interface IItemRepository
    {
        Task<(IEnumerable<ItemModel>, int)> GetAllAsync(string search, int page, int pageSize); Task<ItemModel?> GetByIdAsync(int id);
        Task<int> AddAsync(ItemModel model);
        Task UpdateAsync(ItemModel model);
        Task DeleteAsync(int id);
        Task<IEnumerable<ItemCategoryModel>> GetCategoriesForDropdownAsync();
    }
}
