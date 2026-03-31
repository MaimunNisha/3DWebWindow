using _3DWebWindow.Models;
using _3DWebWindow.Repository;
using Microsoft.AspNetCore.Mvc;

namespace _3DWebWindow.Controllers.Api
{
    [Route("api/itemcategory")]
    [ApiController]
    public class ItemCategoryApiController : ControllerBase
    {
        private readonly IItemCategoryRepository _repo;
        public ItemCategoryApiController(IItemCategoryRepository repo) => _repo = repo;

        private bool IsLoggedIn() =>
            HttpContext.Session.GetString("IsLoggedIn") == "true";

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string search = "", [FromQuery] int page = 1, [FromQuery] int pageSize = 5)
        {
            if (!IsLoggedIn()) return Unauthorized();
            var all = await _repo.GetAllAsync(search);
            var total = all.Count();
            var paged = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Ok(new
            {
                data = paged,
                totalCount = total,
                totalPages = (int)Math.Ceiling((double)total / pageSize),
                currentPage = page
            });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ItemCategoryModel model)
        {
            if (!IsLoggedIn()) return Unauthorized();
            if (string.IsNullOrWhiteSpace(model.ItemCategory))
                return BadRequest(new { message = "Item Category is required!" });

            model.EntryBy = HttpContext.Session.GetString("Username") ?? "System";
            try
            {
                var id = await _repo.AddAsync(model);
                return Ok(new { success = true, id, message = "Category added successfully!" });
            }
            catch (Exception ex) when (ex.Message.Contains("already exists"))
            {
                return BadRequest(new { message = "This Item Category already exists!" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, [FromBody] ItemCategoryModel model)
        {
            if (!IsLoggedIn()) return Unauthorized();
            model.CategoryId = id;
            model.UpdatedBy = HttpContext.Session.GetString("Username") ?? "System";
            model.UpdatedDate = DateTime.Now;
            await _repo.UpdateAsync(model);
            return Ok(new { success = true, message = "Category updated successfully!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLoggedIn()) return Unauthorized();
            try
            {
                await _repo.DeleteAsync(id);
                return Ok(new { success = true, message = "Category deleted successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}