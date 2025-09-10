using System.Linq;
using System.Web.Mvc;
using SERPA.Models;
using SERPA.Helpers;

namespace SERPA.Controllers
{
    public class AccountController : BaseController
    {
        private readonly SerpaContext db = new SerpaContext();

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = SafeReturnUrl(returnUrl, Url.Action("Index", "Home"));
            return View();
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            var user = db.Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            Session["UserId"] = user.Id; Session["Username"] = user.Username; Session["Role"] = user.Role;
            AuthHelper.SignInWithRole(user.Username, user.Role);

            return Redirect(SafeReturnUrl(returnUrl, Url.Action("Index", "Home")));
        }

        [AllowAnonymous]
        public ActionResult Register() => View();

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            if (db.Users.Any(u => u.Username == model.Username))
            {
                ModelState.AddModelError("", "Bu kullanıcı zaten alınmış!");
                return View(model);
            }

            var role = string.IsNullOrWhiteSpace(model.Role) ? "Personel" : model.Role;
            var user = new User { Username = model.Username, Password = model.Password, Email = model.Email, Role = role };

            db.Users.Add(user); db.SaveChanges();
            Session["UserId"] = user.Id; Session["Username"] = user.Username; Session["Role"] = user.Role;
            AuthHelper.SignInWithRole(user.Username, user.Role);

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public ActionResult Logout()
        {
            AuthHelper.SignOut(); Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        private string SafeReturnUrl(string url, string fallback)
            => (!string.IsNullOrEmpty(url) && Url.IsLocalUrl(url)) ? url : fallback;
    }
}
