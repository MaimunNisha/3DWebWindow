using _3DWebWindow.Models;
using _3DWebWindow.Repository;
using Microsoft.AspNetCore.Mvc;

namespace _3DWebWindow.Controllers.Api
{
    [Route("api/item")]
    [ApiController]
    public class ItemApiController : ControllerBase
    {
        private readonly IItemRepository _repo;
        public ItemApiController(IItemRepository repo) => _repo = repo;

        private bool IsLoggedIn() =>
            HttpContext.Session.GetString("IsLoggedIn") == "true";

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string search = "",[FromQuery] int page = 1,[FromQuery] int pageSize = 5)
        {
            if (!IsLoggedIn()) return Unauthorized();
            var (items, total) = await _repo.GetAllAsync(search, page, pageSize);
            return Ok(new
            {
                data = items,
                totalCount = total,
                totalPages = (int)Math.Ceiling((double)total / pageSize),
                currentPage = page
            });
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            if (!IsLoggedIn()) return Unauthorized();
            var cats = await _repo.GetCategoriesForDropdownAsync();
            return Ok(cats);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ItemModel model)
        {
            if (!IsLoggedIn()) return Unauthorized();
            model.EntryBy = HttpContext.Session.GetString("Username") ?? "System";
            var id = await _repo.AddAsync(model);
            return Ok(new { success = true, id, message = "Item added successfully!" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, [FromBody] ItemModel model)
        {
            if (!IsLoggedIn()) return Unauthorized();
            model.ItemId = id;
            model.UpdatedBy = HttpContext.Session.GetString("Username") ?? "System";
            model.UpdatedDate = DateTime.Now;
            await _repo.UpdateAsync(model);
            return Ok(new { success = true, message = "Item updated successfully!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLoggedIn()) return Unauthorized();
            await _repo.DeleteAsync(id);
            return Ok(new { success = true, message = "Item deleted successfully!" });
        }
    }
}