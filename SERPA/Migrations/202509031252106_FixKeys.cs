namespace SERPA.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixKeys : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false, maxLength: 50),
                        Password = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Role = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.WarehouseItems",
                c => new
                    {
                        ItemId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Category = c.String(),
                        Quantity = c.Int(nullable: false),
                        Unit = c.String(),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ProductionDate = c.DateTime(nullable: false),
                        ExpirationDate = c.DateTime(nullable: false),
                        SupplierId = c.Int(nullable: false),
                        ProducedByCustomerId = c.Int(nullable: false),
                        WarehouseId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ItemId)
                .ForeignKey("dbo.Warehouses", t => t.WarehouseId, cascadeDelete: true)
                .Index(t => t.WarehouseId);
            
            CreateTable(
                "dbo.Warehouses",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tasks",
                c => new
                    {
                        TaskId = c.Int(nullable: false, identity: true),
                        Category = c.String(nullable: false, maxLength: 50),
                        DueDate = c.DateTime(nullable: false),
                        Description = c.String(nullable: false, maxLength: 500),
                        IsCompleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.TaskId);
            
            AddColumn("dbo.InvoiceItems", "WarehouseItemId", c => c.Int(nullable: false));
            AddColumn("dbo.Invoices", "UserId", c => c.String());
            AddColumn("dbo.Invoices", "User_Id", c => c.Int());
            AlterColumn("dbo.InvoiceItems", "ProductName", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Invoices", "CustomerName", c => c.String(nullable: false, maxLength: 100));
            CreateIndex("dbo.InvoiceItems", "WarehouseItemId");
            CreateIndex("dbo.Invoices", "User_Id");
            AddForeignKey("dbo.Invoices", "User_Id", "dbo.Users", "Id");
            AddForeignKey("dbo.InvoiceItems", "WarehouseItemId", "dbo.WarehouseItems", "ItemId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.InvoiceItems", "WarehouseItemId", "dbo.WarehouseItems");
            DropForeignKey("dbo.WarehouseItems", "WarehouseId", "dbo.Warehouses");
            DropForeignKey("dbo.Invoices", "User_Id", "dbo.Users");
            DropIndex("dbo.WarehouseItems", new[] { "WarehouseId" });
            DropIndex("dbo.Invoices", new[] { "User_Id" });
            DropIndex("dbo.InvoiceItems", new[] { "WarehouseItemId" });
            AlterColumn("dbo.Invoices", "CustomerName", c => c.String());
            AlterColumn("dbo.InvoiceItems", "ProductName", c => c.String());
            DropColumn("dbo.Invoices", "User_Id");
            DropColumn("dbo.Invoices", "UserId");
            DropColumn("dbo.InvoiceItems", "WarehouseItemId");
            DropTable("dbo.Tasks");
            DropTable("dbo.Warehouses");
            DropTable("dbo.WarehouseItems");
            DropTable("dbo.Users");
        }
    }
}
