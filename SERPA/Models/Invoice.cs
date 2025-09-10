using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SERPA.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        [Required, StringLength(100)]

        public string CustomerName { get; set; }
        [Required]
        public DateTime InvoiceDate { get; set; }
        [Required]

        public InvoiceStatus Status { get; set; }

        public virtual ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

        public string UserId { get; set; }
        public virtual User User { get; set; }
    }

    public class InvoiceItem
    {
        public int Id { get; set; }

        public int WarehouseItemId { get; set; }
        public virtual WarehouseItem WarehouseItem { get; set; }

        [Required, StringLength(100)]
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        [DataType(DataType.Currency)]
        public decimal UnitPrice { get; set; }

        public decimal TotalPrice => Quantity * UnitPrice;

        public int InvoiceId { get; set; }
        public virtual Invoice Invoice { get; set; }
    }

    public enum InvoiceStatus
    {
        Paid,
        Unpaid,
        Overdue
    }
}