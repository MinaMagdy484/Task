using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Data.Entity;

namespace VTS_Task.Attribute
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string[] _roles;

        public CustomAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var tokenCookie = httpContext.Request.Cookies["AUTH_TOKEN"];
            var roleCookie = httpContext.Request.Cookies["USER_ROLE"];

            if (tokenCookie == null || roleCookie == null)
                return false;

            using (var db = new VTS_Task.ApplicationDbContext.ApplicationDbContext())
            {
                var user = db.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u =>
                        u.LoginToken == tokenCookie.Value &&
                        u.IsLoggedIn);

                if (user == null)
                    return false;

                
                if (!user.LoginTime.HasValue ||
                    user.LoginTime.Value.AddHours(3) < DateTime.Now)
                {
                    user.IsLoggedIn = false;
                    user.LoginToken = null;
                    user.LoginTime = null;
                    db.SaveChanges();

                    return false;
                }

                if (_roles != null && _roles.Length > 0)
                {
                    if (!_roles.Contains(roleCookie.Value))
                        return false;
                }

                return true;
            }
        }

        protected override void HandleUnauthorizedRequest(
            AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(
                new RouteValueDictionary
                {
                { "controller", "Account" },
                { "action", "Login" }
                });
        }
    }

}