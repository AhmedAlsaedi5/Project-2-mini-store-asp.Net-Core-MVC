using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MINI_STORE.Models
{
    public class Product
    {

        [Key]
        public int Id {  get; set; }

        [Required(ErrorMessage = "Validation.Required")]
        [StringLength(64, ErrorMessage = "Validation.StringLength")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Validation.Required")]
        [Range(0.01, 100000, ErrorMessage = "Validation.PriceRange")]
        public decimal Price { get; set; }

        [ValidateNever]
        public string Image {  get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Validation.Required.Image")]
        public IFormFile ImageFile { get; set; }

        [Required(ErrorMessage = "Validation.Required")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        [ValidateNever]
        public virtual Category Category { get; set; }

    }
}
