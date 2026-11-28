using DocumentApproval.DAL.Data.Entities;
using DocumentApproval.DAL.Data.Entities.Enums;
using Microsoft.AspNetCore.Identity;

namespace DocumentApproval.DAL.Data.DataSeeding
{
    public class IdentitySeeder
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager,
                                           RoleManager<IdentityRole> roleManager,
                                           string demoPassword)
        {
            string[] roles =
        [
            AppRoles.Engineer,
            AppRoles.Manager
        ];

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    EnsureSucceeded(result);
                }
            }

            await SeedUserAsync(
            userManager,
            new ApplicationUser
            {
                Id = "USR-001",
                UserName = "ahmed",
                Email = "ahmed@example.com",
                EmailConfirmed = true,
                FullName = "Ahmed El-Mansoury",
                Department = Department.Exploration,
                JobTitle = "Lead Subsurface Petrophysicist",
                Sector = "Sector-09 Core Lab"
            },
            AppRoles.Engineer,
            demoPassword);


            await SeedUserAsync(
                userManager,
                new ApplicationUser
                {
                    Id = "USR-002",
                    UserName = "sara",
                    Email = "sara@example.com",
                    EmailConfirmed = true,
                    FullName = "Sara",
                    Department = Department.Production,
                    JobTitle = "Production & Well Logging Engineer",
                    Sector = "Production Operations"
                },
                AppRoles.Engineer,
                demoPassword);


            await SeedUserAsync(
            userManager,
            new ApplicationUser
            {
                Id = "USR-003",
                UserName = "mona",
                Email = "mona@example.com",
                EmailConfirmed = true,
                FullName = "Mona",
                Department = Department.Management,
                JobTitle = "Field Operations Manager",
                Sector = "Technical Verification"
            },
            AppRoles.Manager,
            demoPassword);
        }

        private static async Task SeedUserAsync(
        UserManager<ApplicationUser> userManager, ApplicationUser user,string role,string password)
        {
            var existingUser =await userManager.FindByNameAsync(user.UserName!);

            if (existingUser == null)
            {
                var createResult = await userManager.CreateAsync(user, password);

                EnsureSucceeded(createResult);

                existingUser = user;
            }

            if (!await userManager.IsInRoleAsync(existingUser, role))
            {
                var roleResult =await userManager.AddToRoleAsync(existingUser, role);

                EnsureSucceeded(roleResult);
            }
        }

        private static void EnsureSucceeded(IdentityResult result)
        {
            if (result.Succeeded)
                return;

            var errors = string.Join("; ",result.Errors.Select(error => error.Description));

            throw new InvalidOperationException($"Identity seeding failed: {errors}");
        }
    }
}
