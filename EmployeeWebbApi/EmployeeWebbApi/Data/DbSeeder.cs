using Microsoft.AspNetCore.Identity;
using MesClasses.Models;
using EmployeeWebbApi.Authorization;
using System.Security.Claims;

namespace EmployeeWebbApi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                // Seed roles and their permissions
                foreach (var roleName in Roles.All)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                        logger.LogInformation("Created role: {Role}", roleName);
                    }

                    // Assign permissions to role
                    var role = await roleManager.FindByNameAsync(roleName);
                    if (role != null)
                    {
                        var existingClaims = await roleManager.GetClaimsAsync(role);
                        var permissions = RolePermissionMapping.GetPermissionsForRole(roleName);

                        foreach (var permission in permissions)
                        {
                            if (!existingClaims.Any(c => c.Type == "Permission" && c.Value == permission))
                            {
                                await roleManager.AddClaimAsync(role, new Claim("Permission", permission));
                            }
                        }
                        
                        logger.LogInformation("✅ Assigned {Count} permissions to role {Role}", permissions.Count, roleName);
                    }
                }

                // Seed admin user
                const string adminUsername = "admin";
                const string adminEmail = "admin@hrms.com";
                const string adminPassword = "Admin@123";

                var adminUser = await userManager.FindByNameAsync(adminUsername);
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = adminUsername,
                        Email = adminEmail,
                        EmailConfirmed = true,
                        IsActive = true,
                        IsApproved = true, // Admin is pre-approved
                        CreatedAt = DateTime.UtcNow,
                        FullName = "System Administrator"
                    };

                    var result = await userManager.CreateAsync(adminUser, adminPassword);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, Roles.Admin);
                        logger.LogInformation("✅ Default admin user created: username={Username}, password={Password}", 
                            adminUsername, adminPassword);
                        logger.LogWarning("⚠️ SECURITY: Change the default admin password immediately in production!");
                    }
                    else
                    {
                        logger.LogError("Failed to create admin user: {Errors}", 
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    // Ensure admin is activated and approved
                    var needsUpdate = false;
                    if (!adminUser.IsActive)
                    {
                        adminUser.IsActive = true;
                        needsUpdate = true;
                    }
                    if (!adminUser.IsApproved)
                    {
                        adminUser.IsApproved = true;
                        needsUpdate = true;
                    }
                    
                    if (needsUpdate)
                    {
                        await userManager.UpdateAsync(adminUser);
                        logger.LogInformation("Updated admin user activation/approval status");
                    }
                    
                    // Ensure admin has Admin role
                    if (!await userManager.IsInRoleAsync(adminUser, Roles.Admin))
                    {
                        await userManager.AddToRoleAsync(adminUser, Roles.Admin);
                        logger.LogInformation("Added Admin role to existing user: {Username}", adminUsername);
                    }
                }

                // Seed test users for each role (only in development)
                var environment = serviceProvider.GetRequiredService<IWebHostEnvironment>();
                if (environment.IsDevelopment())
                {
                    await SeedTestUser(userManager, "manager", "manager@hrms.com", "Manager@123", Roles.Manager, logger);
                    await SeedTestUser(userManager, "user", "user@hrms.com", "User@123", Roles.User, logger);
                    await SeedTestUser(userManager, "employee", "employee@hrms.com", "Employee@123", Roles.Employee, logger);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database");
            }
        }

        private static async Task SeedTestUser(
            UserManager<ApplicationUser> userManager, 
            string username, 
            string email, 
            string password, 
            string role,
            ILogger logger)
        {
            var user = await userManager.FindByNameAsync(username);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = username,
                    Email = email,
                    EmailConfirmed = true,
                    IsActive = true,
                    IsApproved = true, // Test users are pre-approved in development
                    CreatedAt = DateTime.UtcNow,
                    FullName = $"Test {role}"
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                    logger.LogInformation("✅ Test user created: {Username} with role {Role}", username, role);
                }
            }
        }
    }
}
