using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VTS_Task.Encryption;
using System.Data.Entity;

namespace VTS_Task.Controllers
{
    public class AccountController : Controller
    {
        private readonly IEncryption CryptoHelper;

        public AccountController(IEncryption cryptoHelper)
        {
            CryptoHelper = cryptoHelper;
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var encryptedPassword = CryptoHelper.Encrypt(password);

            using (var db = new VTS_Task.ApplicationDbContext.ApplicationDbContext())
            {
                var user = db.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u =>
                        u.Email == email &&
                        u.Password == encryptedPassword);

                if (user == null)
                {
                    ViewBag.Error = "Invalid username or password";
                    return View();
                }

                var token = Guid.NewGuid().ToString();

                user.LoginToken = token;
                user.IsLoggedIn = true;
                user.LoginTime = DateTime.Now;

                db.SaveChanges();

                
                var tokenCookie = new HttpCookie("AUTH_TOKEN", token);
                tokenCookie.Expires = DateTime.Now.AddHours(3);
                tokenCookie.HttpOnly = true;
                Response.Cookies.Add(tokenCookie);

                var roleCookie = new HttpCookie("USER_ROLE", user.Role.Name);
                roleCookie.Expires = DateTime.Now.AddHours(3);
                roleCookie.HttpOnly = true;
                Response.Cookies.Add(roleCookie);

                return RedirectToAction("Index", "Home");
            }
        }


        public ActionResult Logout()
        {
            var tokenCookie = Request.Cookies["AUTH_TOKEN"];

            if (tokenCookie != null)
            {
                using (var db = new VTS_Task.ApplicationDbContext.ApplicationDbContext())
                {
                    var user = db.Users
                        .FirstOrDefault(u => u.LoginToken == tokenCookie.Value);

                    if (user != null)
                    {
                        user.IsLoggedIn = false;
                        user.LoginToken = null;
                        user.LoginTime = null;
                        db.SaveChanges();
                    }
                }
            }

            Response.Cookies["AUTH_TOKEN"].Expires = DateTime.Now.AddDays(-1);
            Response.Cookies["USER_ROLE"].Expires = DateTime.Now.AddDays(-1);

            return RedirectToAction("Login");
        }


    }
}