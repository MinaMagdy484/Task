namespace VTS_Task.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using VTS_Task.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<VTS_Task.ApplicationDbContext.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(VTS_Task.ApplicationDbContext.ApplicationDbContext context)
        {
            context.Roles.AddOrUpdate(
               r => r.Name,
               new Role { Name = "Admin" },
               new Role { Name = "Cashier" },
               new Role { Name = "Manager" }
           );

            context.Users.AddOrUpdate(
                u => u.Email,
                new User { Email = "admin@gmail.com", Password = "Admin@123", RoleId = 1, PreferredLanguage = "en" }
            );

            context.SaveChanges();

        }
    }
}
