using _3DWebWindow.Data;
using _3DWebWindow.Models;
using Dapper;


namespace _3DWebWindow.Repository
{
    public class ItemRepository : IItemRepository
    {
        private readonly DapperContext _context;
        public ItemRepository(DapperContext context) => _context = context;

        //    public async Task<(IEnumerable<ItemModel>, int)> GetAllAsync(string search, int page, int pageSize)
        //    {
        //        var whereClause = "";

        //        if (!string.IsNullOrEmpty(search))
        //        {
        //            whereClause = "WHERE i.ItemDescription LIKE @search OR c.ItemCategory LIKE @search";
        //            search = $"%{search}%";
        //        }

        //        var sql = $@"
        //    SELECT i.*, c.ItemCategory as CategoryName
        //    FROM ItemMst i
        //    INNER JOIN ItemCategoryMst c ON i.CategoryId = c.CategoryId
        //    {whereClause}
        //    ORDER BY i.ItemId DESC
        //    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

        //    SELECT COUNT(*)
        //    FROM ItemMst i
        //    INNER JOIN ItemCategoryMst c ON i.CategoryId = c.CategoryId
        //    {whereClause};
        //";

        //        using var conn = _context.CreateConnection();

        //        var multi = await conn.QueryMultipleAsync(sql, new
        //        {
        //            search,
        //            Offset = (page - 1) * pageSize,
        //            PageSize = pageSize
        //        });

        //        var items = await multi.ReadAsync<ItemModel>();
        //        var totalCount = await multi.ReadFirstAsync<int>();

        //        return (items, totalCount);
        //    }

        //    public async Task<ItemModel?> GetByIdAsync(int id)
        //        {
        //            var sql = @"SELECT i.*, c.ItemCategory as CategoryName 
        //                    FROM ItemMst i 
        //                    INNER JOIN ItemCategoryMst c ON i.CategoryId = c.CategoryId 
        //                    WHERE i.ItemId = @id";
        //            using var conn = _context.CreateConnection();
        //            return await conn.QueryFirstOrDefaultAsync<ItemModel>(sql, new { id });
        //        }

        //        public async Task<int> AddAsync(ItemModel model)
        //        {
        //            var sql = @"INSERT INTO ItemMst (CategoryId, ItemDescription, Stock, StockDate, Remarks, EntryBy, EntryDate)
        //                    VALUES (@CategoryId, @ItemDescription, @Stock, @StockDate, @Remarks, @EntryBy, @EntryDate);
        //                    SELECT CAST(SCOPE_IDENTITY() as int);";
        //            using var conn = _context.CreateConnection();
        //            return await conn.ExecuteScalarAsync<int>(sql, model);
        //        }

        //        public async Task UpdateAsync(ItemModel model)
        //        {
        //            var sql = @"UPDATE ItemMst 
        //                    SET CategoryId = @CategoryId,
        //                        ItemDescription = @ItemDescription,
        //                        Stock = @Stock,
        //                        StockDate = @StockDate,
        //                        Remarks = @Remarks,
        //                        UpdatedBy = @UpdatedBy,
        //                        UpdatedDate = @UpdatedDate
        //                    WHERE ItemId = @ItemId";
        //            using var conn = _context.CreateConnection();
        //            await conn.ExecuteAsync(sql, model);
        //        }

        //        public async Task DeleteAsync(int id)
        //        {
        //            var sql = "DELETE FROM ItemMst WHERE ItemId = @id";
        //            using var conn = _context.CreateConnection();
        //            await conn.ExecuteAsync(sql, new { id });
        //        }

        //        public async Task<IEnumerable<ItemCategoryModel>> GetCategoriesForDropdownAsync()
        //        {
        //            var sql = "SELECT CategoryId, ItemCategory FROM ItemCategoryMst ORDER BY ItemCategory";
        //            using var conn = _context.CreateConnection();
        //            return await conn.QueryAsync<ItemCategoryModel>(sql);
        //        }

        public async Task<(IEnumerable<ItemModel>, int)> GetAllAsync(string search, int page, int pageSize)
        {
            using var conn = _context.CreateConnection();
            var multi = await conn.QueryMultipleAsync(
                "sp_GetAllItems",
                new { Search = search ?? "", Page = page, PageSize = pageSize },
                commandType: System.Data.CommandType.StoredProcedure);

            var items = await multi.ReadAsync<ItemModel>();
            var totalCount = await multi.ReadFirstAsync<int>();
            return (items, totalCount);
        }

        public async Task<ItemModel?> GetByIdAsync(int id)
        {
            var (items, _) = await GetAllAsync("", 1, 9999);
            return items.FirstOrDefault(x => x.ItemId == id);
        }

        public async Task<int> AddAsync(ItemModel model)
        {
            using var conn = _context.CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                "sp_AddItem",
                new
                {
                    model.CategoryId,
                    model.ItemDescription,
                    model.Stock,
                    model.StockDate,
                    model.Remarks,
                    model.EntryBy
                },
                commandType: System.Data.CommandType.StoredProcedure);
            return result?.NewId ?? 0;
        }

        public async Task UpdateAsync(ItemModel model)
        {
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(
                "sp_UpdateItem",
                new
                {
                    model.ItemId,
                    model.CategoryId,
                    model.ItemDescription,
                    model.Stock,
                    model.StockDate,
                    model.Remarks,
                    model.UpdatedBy
                },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(
                "sp_DeleteItem", new { ItemId = id },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<ItemCategoryModel>> GetCategoriesForDropdownAsync()
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<ItemCategoryModel>(
                "sp_GetCategoriesDropdown",
                commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}