using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;
using Unity.Mvc5;
using VTS_Task.Encryption;

namespace VTS_Task
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            var container = new UnityContainer();
            container.RegisterType<IEncryption, AesEncryption>();
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));

            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}
