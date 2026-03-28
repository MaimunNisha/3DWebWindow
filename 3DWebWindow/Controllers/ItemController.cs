using _3DWebWindow.Models;
using _3DWebWindow.Repository;
using Microsoft.AspNetCore.Mvc;
namespace _3DWebWindow.Controllers
{
    public class ItemController : Controller
    {
        private readonly IItemRepository _repo;

        public ItemController(IItemRepository repo) => _repo = repo;

        public async Task<IActionResult> Index(string search = "", int page = 1)
        {

            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login", "Auth");
            int pageSize = 5;

            var (items, totalCount) = await _repo.GetAllAsync(search, page, pageSize);

            var categories = await _repo.GetCategoriesForDropdownAsync();

            var model = new ItemListModel
            {
                Items = items.ToList(),
                Categories = categories.ToList(),
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                Search = search
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Add(ItemModel model)
        {
            model.EntryBy = HttpContext.Session.GetString("Username") ?? "System";
            await _repo.AddAsync(model);
            TempData["Success"] = "Item added successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ItemModel model)
        {
            model.UpdatedBy = HttpContext.Session.GetString("Username") ?? "System";
            model.UpdatedDate = DateTime.Now;
            await _repo.UpdateAsync(model);
            TempData["Success"] = "Item updated successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            TempData["Success"] = "Item deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}