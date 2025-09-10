using System;
using System.Web;
using System.Web.Security;

namespace SERPA.Helpers
{
    public static class AuthHelper
    {
        public static void SignInWithRole(string username, string role, bool persistent = false, int minutes = 240)
        {
            var ticket = new FormsAuthenticationTicket(
                1, username, DateTime.Now, DateTime.Now.AddMinutes(minutes),
                persistent, role, FormsAuthentication.FormsCookiePath);

            var enc = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, enc) { HttpOnly = true };
            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();
        }
    }
}
