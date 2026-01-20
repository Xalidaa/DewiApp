using Microsoft.AspNetCore.Identity;

namespace DewiApp.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
