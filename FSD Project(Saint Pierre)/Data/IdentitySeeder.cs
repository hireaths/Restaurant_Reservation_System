using Microsoft.AspNetCore.Identity;

namespace FSD_Project_Saint_Pierre_.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            
            string[] roles = { "Customer", "Staff" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

         
            string email = "staff@saintpierre.com";

            var staff = await userManager.FindByEmailAsync(email);

            if (staff == null)
            {
                staff = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = "Saint",
                    LastName = "Pierre",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    staff, "SaintPierreStaff2026!");

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(staff, "Staff"))
            {
                await userManager.AddToRoleAsync(staff, "Staff");
            }
        }
    }
}
