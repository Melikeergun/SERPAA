using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SERPA.Models;

namespace SERPA.Controllers
{
    [Authorize(Roles = "Yönetici,Personel")]
    public class InvoicesController : BaseController
    {
        private readonly SerpaContext db = new SerpaContext();

        public ActionResult Index()
        {
            var invoices = db.Invoices.Include(i => i.Items).ToList();
            return View(invoices);
        }

        public ActionResult Create()
        {
            ViewBag.WarehouseItems = db.WarehouseItems.ToList();
            return View(new Invoice { InvoiceDate = DateTime.Today, Status = InvoiceStatus.Unpaid });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Invoice model, int[] selectedWarehouseItemIds, int[] quantities)
        {
            if (model.Items == null) model.Items = new System.Collections.Generic.List<InvoiceItem>();

            if (!ModelState.IsValid || selectedWarehouseItemIds == null || quantities == null)
            {
                ViewBag.WarehouseItems = db.WarehouseItems.ToList();
                return View(model);
            }

            if (selectedWarehouseItemIds == null || quantities == null || selectedWarehouseItemIds.Length != quantities.Length)
            {
                ModelState.AddModelError("", "Ürün seçimleri eksik/hatalı.");
                ViewBag.WarehouseItems = db.WarehouseItems.ToList();
                return View(model);
            }

            var anyValid = false;

            for (int i = 0; i < selectedWarehouseItemIds.Length; i++)
            {
                var qty = quantities[i];
                if (qty <= 0) continue;

                var w = db.WarehouseItems.Find(selectedWarehouseItemIds[i]);
                if (w == null) continue;

                if (w.Quantity < qty)
                {
                    ModelState.AddModelError("", $"{w.Name} için stok yetersiz! (Stok: {w.Quantity}, İstenen: {qty})");
                    ViewBag.WarehouseItems = db.WarehouseItems.ToList();
                    return View(model);
                }

                w.Quantity -= qty;

                model.Items.Add(new InvoiceItem
                {
                    WarehouseItemId = w.ItemId,
                    ProductName = w.Name,
                    Quantity = qty,
                    UnitPrice = w.UnitPrice
                });

                anyValid = true;
            }

            if (!anyValid)
            {
                ModelState.AddModelError("", "Geçerli miktarda en az bir ürün seçmelisiniz.");
                ViewBag.WarehouseItems = db.WarehouseItems.ToList();
                return View(model);
            }

            if (model.InvoiceDate == default(DateTime)) model.InvoiceDate = DateTime.Today;

            db.Invoices.Add(model);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
