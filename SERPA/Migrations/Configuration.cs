using SERPA.Models;

namespace SERPA.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<SERPA.Models.SerpaContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(SERPA.Models.SerpaContext context)
        {
      
            // Eğer admin kullanıcı yoksa ekle
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                context.Users.AddOrUpdate(new User
                {
                    Username = "admin",
                    Email = "admin@serpa.com",
                    Password = "admin123", // geçici şifre
                    Role = "Yönetici"
                });
            }

            // Diğer verileri de buraya ekleyebilirsin
            context.SaveChanges();
        }

    }
}

