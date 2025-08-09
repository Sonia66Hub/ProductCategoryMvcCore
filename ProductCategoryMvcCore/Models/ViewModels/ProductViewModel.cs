using System.ComponentModel.DataAnnotations;

namespace ProductCategoryMvcCore.Models.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }
        [Required, Display(Name = "Product Name")]
        public string ProductName { get; set; }
        public string? ImageUrl { get; set; }
        public int ProductCategoryId { get; set; }
        public virtual ProductCategory? ProductCategory { get; set; }
        public virtual IList<ProductCategory>? ProductCategorys { get; set; } = null!;
        public IFormFile? ProfileFile { get; set; } = null!;
    }
}
