using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using MINI_STORE.Models;

namespace MINI_STORE.ViewModels
{
    public class DashboardProductViewModel
    {
        [ValidateNever]
        public List<Product> ProductsList { get; set; }

        public Product Product { get; set; }
    }
}
