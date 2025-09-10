using System.Linq;
using System.Web.Mvc;
using SERPA.Models;

namespace SERPA.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var username = Session["Username"] as string;
            var role = Session["Role"] as string;

            using (var db = new SerpaContext())
            {
                ViewBag.WarehouseCount = db.Warehouses.Count();
                ViewBag.ItemCount = db.WarehouseItems.Any() ? db.WarehouseItems.Sum(x => (int?)x.Quantity) ?? 0 : 0;
                ViewBag.InvoiceCount = db.Invoices.Count();
                ViewBag.TaskOpenCount = db.Tasks.Count(t => !t.IsCompleted);
            }

            ViewBag.Username = username;
            ViewBag.Role = role;
            return View();
        }

        public ActionResult About() { return View(); }
        public ActionResult Contact() { return View(); }
    }
}
