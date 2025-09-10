using SERPA.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SERPA.Data
{
    public static class DataSeeder
    {
        public static void SeedIfEmpty()
        {
            using (var db = new SerpaContext())
            {
                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Username = "admin", Password = "123456", Email = "admin@serpa.local", Role = "Yönetici" });
                    db.Users.Add(new User { Username = "depo", Password = "123456", Email = "depo@serpa.local", Role = "Depo" });
                    db.Users.Add(new User { Username = "personel", Password = "123456", Email = "personel@serpa.local", Role = "Personel" });
                }

                if (!db.Warehouses.Any())
                {
                    var kalem = new Warehouse { Name = "Kalem" };
                    kalem.Items.Add(new WarehouseItem
                    {
                        Name = "Tükenmez Kalem",
                        Category = "Kırtasiye",
                        Quantity = 150,
                        Unit = "Adet",
                        UnitPrice = 12m,
                        ProductionDate = DateTime.Today.AddMonths(-1),
                        ExpirationDate = DateTime.Today.AddYears(3),
                        SupplierId = 1,
                        ProducedByCustomerId = 0
                    });
                    var defter = new Warehouse { Name = "Defter" };
                    defter.Items.Add(new WarehouseItem
                    {
                        Name = "Spiralli Defter",
                        Category = "Kırtasiye",
                        Quantity = 80,
                        Unit = "Adet",
                        UnitPrice = 35m,
                        ProductionDate = DateTime.Today.AddMonths(-2),
                        ExpirationDate = DateTime.Today.AddYears(5),
                        SupplierId = 2,
                        ProducedByCustomerId = 0
                    });
                    var silgi = new Warehouse { Name = "Silgi" };
                    silgi.Items.Add(new WarehouseItem
                    {
                        Name = "Vinil Silgi",
                        Category = "Kırtasiye",
                        Quantity = 200,
                        Unit = "Adet",
                        UnitPrice = 8m,
                        ProductionDate = DateTime.Today.AddMonths(-3),
                        ExpirationDate = DateTime.Today.AddYears(5),
                        SupplierId = 3,
                        ProducedByCustomerId = 0
                    });

                    db.Warehouses.Add(kalem);
                    db.Warehouses.Add(defter);
                    db.Warehouses.Add(silgi);
                }

                if (!db.Invoices.Any())
                {
                    var anyItem = db.WarehouseItems.FirstOrDefault();
                    if (anyItem != null && anyItem.Quantity >= 5)
                    {
                        anyItem.Quantity -= 5;
                        db.Invoices.Add(new Invoice
                        {
                            CustomerName = "ABC Kırtasiye",
                            InvoiceDate = DateTime.Today.AddDays(-2),
                            Status = InvoiceStatus.Unpaid,
                            Items = new List<InvoiceItem>
                            {
                                new InvoiceItem{ WarehouseItemId = anyItem.ItemId, ProductName = anyItem.Name, Quantity=5, UnitPrice=anyItem.UnitPrice }
                            }
                        });
                    }
                }

                db.SaveChanges();
            }
        }
    }
}
