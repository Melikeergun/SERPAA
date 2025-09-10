using System;
using System.Linq;
using System.Web.Mvc;
using SERPA.Models;
using System.Data.Entity;

namespace SERPA.Controllers
{
    [Authorize]
    public class WarehouseController : Controller
    {
        private readonly SerpaContext db = new SerpaContext();

        // LISTE: Ürün sayıları doğru görünsün diye Items dahil
        [Authorize(Roles = "Yönetici,Depo")]
        public ActionResult Index()
        {
            var warehouses = db.Warehouses.Include("Items").ToList();
            return View(warehouses);
        }

        // DETAY: Depoyu ürünleriyle getir
        [Authorize(Roles = "Yönetici,Depo")]
        public ActionResult Details(int id)
        {
            var warehouse = db.Warehouses
                              .Include("Items")
                              .FirstOrDefault(w => w.Id == id);
            if (warehouse == null) return HttpNotFound();
            return View(warehouse);
        }

        // ---------- DEPO CRUD ----------
        [Authorize(Roles = "Yönetici")]
        public ActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Yönetici")]
        public ActionResult Create([Bind(Include = "Name")] Warehouse warehouse)
        {
            if (!ModelState.IsValid) return View(warehouse);
            db.Warehouses.Add(warehouse);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Yönetici")]
        public ActionResult Edit(int id)
        {
            var warehouse = db.Warehouses.Find(id);
            if (warehouse == null) return HttpNotFound();
            return View(warehouse);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Yönetici")]
        public ActionResult Edit([Bind(Include = "Id,Name")] Warehouse warehouse)
        {
            if (!ModelState.IsValid) return View(warehouse);
            db.Entry(warehouse).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Yönetici")]
        public ActionResult Delete(int id)
        {
            var warehouse = db.Warehouses.Find(id);
            if (warehouse == null) return HttpNotFound();
            db.Warehouses.Remove(warehouse);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ---------- ÜRÜN CRUD ----------
        [Authorize(Roles = "Yönetici,Depo")]
        public ActionResult CreateItem(int warehouseId)
        {
            if (!db.Warehouses.Any(w => w.Id == warehouseId)) return HttpNotFound();
            return View(new WarehouseItem
            {
                WarehouseId = warehouseId,
                ProductionDate = DateTime.Today,
                ExpirationDate = DateTime.Today.AddYears(1)
            });
        }

        private static DateTime ClampSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            var max = new DateTime(9999, 12, 31);
            if (dt < min) return min;
            if (dt > max) return max;
            return dt;
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Yönetici,Depo")]
        public ActionResult CreateItem([Bind(Include =
            "Name,Category,Quantity,Unit,UnitPrice,ProductionDate,ExpirationDate,SupplierId,ProducedByCustomerId,WarehouseId"
        )] WarehouseItem item)
        {
            if (!ModelState.IsValid) return View(item);

            item.ProductionDate = item.ProductionDate == default(DateTime) ? DateTime.Today : item.ProductionDate;
            item.ExpirationDate = item.ExpirationDate == default(DateTime) ? DateTime.Today.AddYears(1) : item.ExpirationDate;
            item.ProductionDate = ClampSqlDate(item.ProductionDate);
            item.ExpirationDate = ClampSqlDate(item.ExpirationDate);

            db.WarehouseItems.Add(item);
            db.SaveChanges();
            return RedirectToAction("Details", new { id = item.WarehouseId });
        }

        // GET: /Warehouse/EditItem/5  (nullable korumalı)
        [Authorize(Roles = "Yönetici,Depo")]
        public ActionResult EditItem(int? id)
        {
            if (id == null) return RedirectToAction("Index");
            var item = db.WarehouseItems.Find(id.Value);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Yönetici,Depo")]
        public ActionResult EditItem([Bind(Include =
            "ItemId,Name,Category,Quantity,Unit,UnitPrice,ProductionDate,ExpirationDate,SupplierId,ProducedByCustomerId,WarehouseId"
        )] WarehouseItem item)
        {
            if (!ModelState.IsValid) return View(item);

            item.ProductionDate = ClampSqlDate(item.ProductionDate == default(DateTime) ? DateTime.Today : item.ProductionDate);
            item.ExpirationDate = ClampSqlDate(item.ExpirationDate == default(DateTime) ? DateTime.Today.AddYears(1) : item.ExpirationDate);

            db.Entry(item).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Details", new { id = item.WarehouseId });
        }

        // GET: /Warehouse/DeleteItem/5  (nullable korumalı)
        [Authorize(Roles = "Yönetici,Depo")]
        public ActionResult DeleteItem(int? id)
        {
            if (id == null) return RedirectToAction("Index");
            var item = db.WarehouseItems.Find(id.Value);
            if (item == null) return HttpNotFound();

            var wid = item.WarehouseId;
            db.WarehouseItems.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Details", new { id = wid });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
