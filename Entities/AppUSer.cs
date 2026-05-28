using Microsoft.AspNetCore.Identity;

namespace Home_Simulation_1.Entities
{
    public class AppUser : IdentityUser
    {
        public string? Name { get; set; }

        public string? Surname { get; set; }

        public bool IsAdmin { get; set; } = false;

        public bool IsDeleted { get; set; }
    }
}
