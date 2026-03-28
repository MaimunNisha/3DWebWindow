using _3DWebWindow.Models;
using _3DWebWindow.Repository;
using Microsoft.AspNetCore.Mvc;

namespace _3DWebWindow.Controllers
{
    public class ItemCategoryController : Controller
    {
        private readonly IItemCategoryRepository _repo;

        public ItemCategoryController(IItemCategoryRepository repo) => _repo = repo;

        public async Task<IActionResult> Index(string search = "", int page = 1)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login", "Auth");
            int pageSize = 5;

            var allData = await _repo.GetAllAsync(search);

            int totalRecords = allData.Count();
            var data = allData
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new ItemCategoryListModel
            {
                Categories = data,
                Search = search,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ItemCategoryModel model)
        {
            if (string.IsNullOrWhiteSpace(model.ItemCategory))
            {
                TempData["Error"] = "Item Category is required!";
                return RedirectToAction("Index");
            }

            model.EntryBy = HttpContext.Session.GetString("Username") ?? "System";

            try
            {
                await _repo.AddAsync(model);
                TempData["Success"] = "Category added successfully!";
            }
            catch (Exception ex) when (ex.Message.Contains("UNIQUE") || ex.Message.Contains("duplicate"))
            {
                TempData["Error"] = "This Item Category already exists!";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ItemCategoryModel model)
        {
            if (model.CategoryId == 0) return BadRequest();

            model.UpdatedBy = HttpContext.Session.GetString("Username") ?? "System";
            model.UpdatedDate = DateTime.Now;

            await _repo.UpdateAsync(model);
            TempData["Success"] = "Category updated successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            TempData["Success"] = "Category deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}