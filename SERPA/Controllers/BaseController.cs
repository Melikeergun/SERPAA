using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SERPA.Models;

namespace SERPA.Controllers
{
    public class BaseController : Controller
    {
        protected SerpaContext db = new SerpaContext();

        protected User CurrentUser
        {
            get
            {
                if (User.Identity.IsAuthenticated)
                {
                    return db.Users.FirstOrDefault(u => u.Username == User.Identity.Name);
                }

                return null;
            }
        }

        protected bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Yönetici";
        protected bool IsWarehouseStaff => CurrentUser != null && CurrentUser.Role == "Depo";
        protected bool IsPersonel => CurrentUser != null && CurrentUser.Role == "Personel";
    }
}