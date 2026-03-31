
using _3DWebWindow.Data;
using _3DWebWindow.Models;
using Dapper;

namespace _3DWebWindow.Repository
{
    public class ItemCategoryRepository : IItemCategoryRepository
    {
        private readonly DapperContext _context;
        public ItemCategoryRepository(DapperContext context) => _context = context;

        //        public async Task<IEnumerable<ItemCategoryModel>> GetAllAsync(string search = "")
        //        {
        //            var sql = "SELECT * FROM ItemCategoryMst ORDER BY ItemCategory";
        //            using var conn = _context.CreateConnection();
        //            var list = await conn.QueryAsync<ItemCategoryModel>(sql);

        //            if (!string.IsNullOrEmpty(search))
        //                list = list.Where(x => x.ItemCategory.Contains(search, StringComparison.OrdinalIgnoreCase));

        //            return list;
        //        }

        //        public async Task<ItemCategoryModel?> GetByIdAsync(int id)
        //        {
        //            var sql = "SELECT * FROM ItemCategoryMst WHERE CategoryId = @id";
        //            using var conn = _context.CreateConnection();
        //            return await conn.QueryFirstOrDefaultAsync<ItemCategoryModel>(sql, new { id });
        //        }

        //        public async Task<int> AddAsync(ItemCategoryModel model)
        //        {
        //            var sql = @"INSERT INTO ItemCategoryMst (ItemCategory, Prefix, EntryBy, EntryDate)
        //                    VALUES (@ItemCategory, @Prefix, @EntryBy, @EntryDate);
        //                    SELECT CAST(SCOPE_IDENTITY() as int);";
        //            using var conn = _context.CreateConnection();
        //            return await conn.ExecuteScalarAsync<int>(sql, model);
        //        }

        //        public async Task UpdateAsync(ItemCategoryModel model)
        //        {
        //            var sql = @"UPDATE ItemCategoryMst 
        //                    SET ItemCategory = @ItemCategory, Prefix = @Prefix,
        //                        UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate 
        //                    WHERE CategoryId = @CategoryId";
        //            using var conn = _context.CreateConnection();
        //            await conn.ExecuteAsync(sql, model);
        //        }

        //        public async Task DeleteAsync(int id)
        //        {
        //            var sql = "DELETE FROM ItemCategoryMst WHERE CategoryId = @id";
        //            using var conn = _context.CreateConnection();
        //            await conn.ExecuteAsync(sql, new { id });
        //        }
    
        public async Task<IEnumerable<ItemCategoryModel>> GetAllAsync(string search = "")
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<ItemCategoryModel>(
                "sp_GetAllCategories",
                new { Search = search ?? "" },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<ItemCategoryModel?> GetByIdAsync(int id)
        {
            using var conn = _context.CreateConnection();
            var list = await conn.QueryAsync<ItemCategoryModel>(
                "sp_GetAllCategories", new { Search = "" },
                commandType: System.Data.CommandType.StoredProcedure);
            return list.FirstOrDefault(x => x.CategoryId == id);
        }

        public async Task<int> AddAsync(ItemCategoryModel model)
        {
            using var conn = _context.CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                "sp_AddCategory",
                new { model.ItemCategory, model.Prefix, model.EntryBy },
                commandType: System.Data.CommandType.StoredProcedure);
            return result?.NewId ?? 0;
        }

        public async Task UpdateAsync(ItemCategoryModel model)
        {
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(
                "sp_UpdateCategory",
                new { model.CategoryId, model.ItemCategory, model.Prefix, model.UpdatedBy },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(
                "sp_DeleteCategory", new { CategoryId = id },
                commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}