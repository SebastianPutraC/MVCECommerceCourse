using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCECommerceCourse.Data;
using MVCECommerceCourse.Models;
using MVCECommerceCourse.Utility;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVCECommerceCourse.DataAccess.DBInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;

        public DbInitializer(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _db = db;
        }

        public async Task InitializeAsync()
        {
            try
            {
                //Retrieve any pending migration
                if ((await _db.Database.GetPendingMigrationsAsync()).Any())
                {
                    //Apply the pending migration
                    await _db.Database.MigrateAsync();
                }
            }
            catch (Exception)
            {
                throw;
            }

            //Create the roles if it doesnt exist yet
            if (!await _roleManager.RoleExistsAsync(SD.RoleCustomer))
            {
                await _roleManager.CreateAsync(new IdentityRole(SD.RoleCustomer));
                await _roleManager.CreateAsync(new IdentityRole(SD.RoleAdmin));
                await _roleManager.CreateAsync(new IdentityRole(SD.RoleEmployee));
            }

            ApplicationUser user = await _userManager.FindByEmailAsync("AdminFromDbInitializer@dotnetmastery.com");
            if (user == null)
            {
                var result = await _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "AdminFromDbInitializer@dotnetmastery.com",
                    Email = "AdminFromDbInitializer@dotnetmastery.com",
                    EmailConfirmed = true,
                    Name = "Admin DbInitializer",
                    PhoneNumber = "1112223333",
                    StreetAddress = "test 123 Ave",
                    State = "IL",
                    PostalCode = "23422",
                    City = "Chicago"
                }, "Admin123*");

                if (result.Succeeded)
                {
                    user = await _userManager.FindByEmailAsync("AdminFromDbInitializer@dotnetmastery.com");
                    await _userManager.AddToRoleAsync(user, SD.RoleAdmin);
                }
            }
        }
    }
}
