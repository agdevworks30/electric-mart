using Microsoft.AspNetCore.Identity;

namespace DemoApplication.DAL.Entities
{
    public class UserModel : IdentityUser
    {
        // Additional properties can be added here
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
