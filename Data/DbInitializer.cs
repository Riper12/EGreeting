using EGreeting.Models;
using Microsoft.AspNetCore.Identity;

namespace EGreeting.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Create roles
            string[] roles = { "HR", "Employee" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Seed HR Admin
            if (await userManager.FindByEmailAsync("hr@egreeting.com") == null)
            {
                var hr = new ApplicationUser
                {
                    UserName = "hr@egreeting.com",
                    Email = "hr@egreeting.com",
                    FullName = "HR Administrator",
                    Department = "Human Resources",
                    Role = "HR",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(hr, "Hr@12345!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(hr, "HR");
            }

            // Seed sample employees
            var employees = new[]
            {
                ("Alice Johnson", "alice@egreeting.com", "Engineering"),
                ("Bob Smith", "bob@egreeting.com", "Marketing"),
                ("Carol White", "carol@egreeting.com", "Sales"),
                ("David Brown", "david@egreeting.com", "Finance"),
            };

            foreach (var (name, email, dept) in employees)
            {
                if (await userManager.FindByEmailAsync(email) == null)
                {
                    var emp = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        FullName = name,
                        Department = dept,
                        Role = "Employee",
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(emp, "Emp@12345!");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(emp, "Employee");
                }
            }
        }
    }
}
