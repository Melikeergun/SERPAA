using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SERPA.Models
{

    public class Warehouse
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<WarehouseItem> Items { get; set; } = new List<WarehouseItem>();
    }
   
    public class WarehouseItem
    {
        [Key]
        public int ItemId { get; set; }

      
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }

       
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }

        public DateTime ProductionDate { get; set; }
        public DateTime ExpirationDate { get; set; }

        public int SupplierId { get; set; }
        public int ProducedByCustomerId { get; set; }

        public int WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();



    }
}