using System.Web.Mvc;
using System.Web.Routing;

namespace ClingoUpload
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("{*favicon}", new { favicon = @"(.*/)?favicon.ico(/.*)?" });

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{Destination}",
                defaults: new { controller = "Login", action = "Index", Destination = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Private",
                url: "{controller}/{action}/{Destination}",
                defaults: new { controller = "LoginPrivate", action = "Index", Destination = UrlParameter.Optional }
            );
        }
    }
}
