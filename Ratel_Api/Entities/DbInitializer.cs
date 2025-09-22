using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Identity;
using Ratel_Api.Entities;


public class DbInitializer
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public DbInitializer(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAdminUser()
    {
        // Define the role and user details
        var adminRoleName = "أداري";
        var adminEmail = "admin@example.com";
        var adminUsername = "Admin";
        var adminPassword = "Admin@123";

        // Check if the "أداري" role exists; if not, create it
        var roleExists = await _roleManager.RoleExistsAsync(adminRoleName);
        if (!roleExists)
        {
            await _roleManager.CreateAsync(new IdentityRole(adminRoleName));
        }

        // Check if the user already exists; if not, create them
        var user = await _userManager.FindByNameAsync(adminUsername);
        if (user == null)
        {
            var adminUser = new AppUser
            {
                UserName = adminUsername,
                Email = adminEmail,
                PhoneNumber = "777777777",
                IsActive = true,
                PersonId = 1 // Assuming this Person record is seeded correctly.
            };

            var createResult = await _userManager.CreateAsync(adminUser, adminPassword);

            if (createResult.Succeeded)
            {
                // Assign the user to the "أداري" role
                await _userManager.AddToRoleAsync(adminUser, adminRoleName);
            }
        }
    }
}
