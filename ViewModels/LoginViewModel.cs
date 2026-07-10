using System.ComponentModel.DataAnnotations;

namespace MINI_STORE.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Validation.Required.Email")]
        [EmailAddress(ErrorMessage = "Validation.Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Validation.Required.Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }
    }
}
