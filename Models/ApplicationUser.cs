using Microsoft.AspNetCore.Identity;

namespace MINI_STORE.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
