using System.ComponentModel.DataAnnotations;
using MINI_STORE.Models;

namespace MINI_STORE.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب ادخال اسم الفئة")]
        [StringLength(20,ErrorMessage ="اسم الفئة طويل, يجب ان لا يتجاوز 20 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "يجب ادخال ايقونة الفئة")]
        [StringLength(64, ErrorMessage = " يجب ان لا يتجاوز 64 حرف")]
        public string Icon { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
