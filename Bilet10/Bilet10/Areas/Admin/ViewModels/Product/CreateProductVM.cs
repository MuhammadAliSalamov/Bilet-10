using System.ComponentModel.DataAnnotations;
using Bilet10.Areas.Admin.ViewModels.Base;
namespace Bilet10.Areas.Admin.ViewModels.Product;

public class CreateProductVM : BaseEntityVM
{
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(30, ErrorMessage = "Name length must be between 3 and 30 characters"), MinLength(3, ErrorMessage = "Name length must be between 3 and 30 characters")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Description is required")]
    [MaxLength(500, ErrorMessage = "Description length must not exceed 500 characters")]
    public string Description { get; set; }
    public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "Price is required")]
    public decimal Price { get; set; }
    [Required(ErrorMessage = "Raiting is required")]
        [Range(1, 5, ErrorMessage = "Raiting must be between 1 and 5")]
        public int Raiting { get; set; }
    public IFormFile ImageFile { get; set; }
}
