using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace SERPA.Models
{
    public class SerpaContext:DbContext
    {
      
            public SerpaContext() : base("name=SerpaDbConnection") { }
            public DbSet<User> Users { get; set; }

            public DbSet<Warehouse>Warehouses { get; set; }
            public DbSet<WarehouseItem>WarehouseItems { get; set; }

            public DbSet<Invoice>Invoices { get; set; }
            public DbSet<InvoiceItem>InvoiceItems { get; set; }

            public DbSet<Task>Tasks { get; set; }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // InvoiceItem → WarehouseItem ilişki örneği
                modelBuilder.Entity<InvoiceItem>()
                    .HasRequired(i => i.WarehouseItem)
                    .WithMany(w => w.InvoiceItems)
                    .HasForeignKey(i => i.WarehouseItemId)
                    .WillCascadeOnDelete(false);

            }

    }
    }