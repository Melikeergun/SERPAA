using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace SERPA.Models
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
        }
        // Kullanıcı tablosu
        public DbSet<User> Users { get; set; }

        // Depo (Warehouse) tablosu
        public DbSet<Warehouse> Warehouses { get; set; }

        // Görevler tablosu
        public DbSet<Task> Tasks { get; set; }

        // Faturalar tablosu
        public DbSet<Invoice> Invoices { get; set; }
    }
}