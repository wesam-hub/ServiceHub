using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace ServiceHub.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
                "Employee",
                "Manager",
                "Technician",
                "Admin"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
                }
            }
        }

        public static async Task SeedAdminAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password)
        {
            var admin =
                await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email.Split('@')[0],
                    Email = email
                };

                var result =
                    await userManager.CreateAsync(
                        admin,
                        password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                    ", ",
                    result.Errors.Select(e => e.Description));

                    throw new Exception(
                        $"Failed to create admin user: {errors}");
                }
            }

            var isAdmin =
                await userManager.IsInRoleAsync(
                    admin,
                    "Admin");

            if (!isAdmin)
            {
                await userManager.AddToRoleAsync(
                    admin,
                    "Admin");
            }
        }
    }
}