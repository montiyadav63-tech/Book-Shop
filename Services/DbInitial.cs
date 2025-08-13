using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyKeeda.BookShop.API.Services
{
    public class DbInitial : IDbInitial
    {
        private UserManager<IdentityUser> _userManager;
        private RoleManager<IdentityRole> _roleManager;

        public DbInitial(UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public Task Seed()
        {
            if (!_roleManager.RoleExistsAsync("Admin").GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole("Admin")).GetAwaiter().GetResult();
                

                var user = new IdentityUser
                {
                    Email = "admin@gmail.com",
                    UserName = "admin@gmail.com"

                };
                _userManager.CreateAsync(user, "Admin@12345").GetAwaiter().GetResult();
                _userManager.AddToRoleAsync(user, "Admin").GetAwaiter().GetResult();
                var claim = new Claim(ClaimTypes.Role, "Admin");
                _userManager.AddClaimAsync(user, claim).GetAwaiter().GetResult();

            }
            return Task.CompletedTask;
        }
    }
}
