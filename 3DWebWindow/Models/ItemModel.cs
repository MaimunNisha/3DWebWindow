using System.ComponentModel.DataAnnotations;

namespace _3DWebWindow.Models
{
    public class ItemModel
    {
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Item Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Item Description is required")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        [Display(Name = "Item Description")]
        public string ItemDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Stock is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Stock cannot be negative")]
        [Display(Name = "Stock Quantity")]
        public decimal Stock { get; set; }

        [Display(Name = "Stock Date")]
        public DateTime? StockDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        public string? EntryBy { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        // For display in grid
        public string? CategoryName { get; set; }

        // Helper property for validation failure case
        public List<ItemCategoryModel> Categories { get; set; } = new();
    }

    public class ItemListModel
    {
        public List<ItemModel> Items { get; set; } = new();
        public List<ItemCategoryModel> Categories { get; set; } = new();
        // Pagination
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public string Search { get; set; }
    }
}