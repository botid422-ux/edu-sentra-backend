        using Microsoft.AspNetCore.Identity;
        using Microsoft.Extensions.DependencyInjection;
        using SchoolManagement.Modules.v1.Identity.Models.Entities;

        namespace SchoolManagement.Infrastructure.Persistence.Seeders
        {
            public static class UserSeeder
            {
                private sealed record DefaultUserSeed(
                    string Role,
                    string Email,
                    string Phone,
                    string Password,
                    bool IsSuperAdmin = false
                );

                public static async Task SeedDefaultUsersAsync(IServiceProvider serviceProvider)
                {
                    var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                    // Add/update roles here to match your system roles
                    var defaultUsers = new[]
                    {
                        new DefaultUserSeed("superadmin", "superadmin@schoolmanagement.com", "9816607597", "SuperAdmin@123", true)
                    };

                    foreach (var seed in defaultUsers)
                    {
                        // Ensure role exists
                        if (!await roleManager.RoleExistsAsync(seed.Role))
                        {
                            var createRoleResult = await roleManager.CreateAsync(new IdentityRole(seed.Role));
                            if (!createRoleResult.Succeeded)
                            {
                                var errors = string.Join(", ", createRoleResult.Errors.Select(e => e.Description));
                                throw new InvalidOperationException($"Failed to create role '{seed.Role}': {errors}");
                            }
                        }

                        // Ensure user exists
                        var existingUser = await userManager.FindByEmailAsync(seed.Email);
                        if (existingUser is null)
                        {
                            existingUser = new ApplicationUser
                            {
                                UserName = seed.Email,
                                Email = seed.Email,
                                EmailConfirmed = true,
                                PhoneNumber = seed.Phone,
                                PhoneNumberConfirmed = true,
                                IsSuperAdmin = seed.IsSuperAdmin
                            };

                            var createUserResult = await userManager.CreateAsync(existingUser, seed.Password);
                            if (!createUserResult.Succeeded)
                            {
                                var errors = string.Join(", ", createUserResult.Errors.Select(e => e.Description));
                                throw new InvalidOperationException($"Failed to create user '{seed.Email}': {errors}");
                            }
                        }
                        else
                        {
                            var mustUpdate = false;

                            if (existingUser.PhoneNumber != seed.Phone)
                            {
                                existingUser.PhoneNumber = seed.Phone;
                                existingUser.PhoneNumberConfirmed = true;
                                mustUpdate = true;
                            }

                            if (existingUser.IsSuperAdmin != seed.IsSuperAdmin)
                            {
                                existingUser.IsSuperAdmin = seed.IsSuperAdmin;
                                mustUpdate = true;
                            }

                            if (mustUpdate)
                            {
                                var updateResult = await userManager.UpdateAsync(existingUser);
                                if (!updateResult.Succeeded)
                                {
                                    var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                                    throw new InvalidOperationException($"Failed to update user '{seed.Email}': {errors}");
                                }
                            }
                        }

                        // Ensure user is in role
                        if (!await userManager.IsInRoleAsync(existingUser, seed.Role))
                        {
                            var addToRoleResult = await userManager.AddToRoleAsync(existingUser, seed.Role);
                            if (!addToRoleResult.Succeeded)
                            {
                                var errors = string.Join(", ", addToRoleResult.Errors.Select(e => e.Description));
                                throw new InvalidOperationException($"Failed to assign role '{seed.Role}' to '{seed.Email}': {errors}");
                            }
                        }
                    }
                }

                // Backward compatibility with existing calls
                public static Task SeedSuperAdminAsync(IServiceProvider serviceProvider)
                    => SeedDefaultUsersAsync(serviceProvider);
            }
        }
