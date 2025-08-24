using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace WebApp.Data
{
    public class DataSeed
    {
        

        public static async Task Initialize(IServiceProvider serviceProvider)
        {

            var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetService<RoleManager<IdentityRole>>();

            var role = await roleManager.FindByNameAsync("Admin");
            if (role == null)
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var user = await userManager.FindByEmailAsync("Admin@hotmail.com");
            if (user == null)
            {
                var admin = new IdentityUser
                {
                    UserName = "Admin@hotmail.com",
                    Email = "Admin@hotmail.com"
                };

                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }
            else
            {
                await userManager.AddToRoleAsync(user, "Admin");
            }

            //////////////////////////////////////


            var role2 = await roleManager.FindByNameAsync("User");
            if (role2 == null)
            {
                await  roleManager.CreateAsync(new IdentityRole("User"));
            }

            var user2 = await userManager.FindByEmailAsync("User@hotmail.com");
            if (user2 == null)
            {
                var admin = new IdentityUser
                {
                    UserName = "User@hotmail.com",
                    Email = "User@hotmail.com"
                };

                await userManager.CreateAsync(admin, password: "User@123");
                await userManager.AddToRoleAsync(admin, "User");
            }
            else
            {
                await  userManager.AddToRoleAsync(user2, "User");
            }

        }
    }
}
