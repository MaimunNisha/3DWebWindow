using System.ComponentModel.DataAnnotations;

namespace _3DWebWindow.Models
{
    public class ItemCategoryModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Item Category is required")]
        [StringLength(100)]
        public string ItemCategory { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Prefix { get; set; }

        public string? EntryBy { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class ItemCategoryListModel
    {
        public List<ItemCategoryModel> Categories { get; set; } = new();

        public string Search { get; set; }

        // Pagination
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}