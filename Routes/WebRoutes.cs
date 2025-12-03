using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


namespace ProjetRH
{
    public static class WebRoutes
    {
        public static void RegisterRoutes(IEndpointRouteBuilder endpoints)
        {
            // Route par défaut
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Employe}/{action=Index}/{id?}");

            // Exemples de routes personnalisées :
            endpoints.MapControllerRoute(
                name: "Absence",
                pattern: "Absence/{action=Index}/{id?}",
                defaults: new { controller = "Absence", action = "Index" });

            endpoints.MapControllerRoute(
                name: "Performance",
                pattern: "Performance/{action=Index}/{id?}",
                defaults: new { controller = "Performance", action = "Index" });

            endpoints.MapControllerRoute(
                name: "Formation",
                pattern: "Formation/{action=Index}/{id?}",
                defaults: new { controller = "Formation", action = "Index" });

            endpoints.MapControllerRoute(
                name: "Rapport",
                pattern: "Rapport/{action=Index}/{id?}",
                defaults: new { controller = "Rapport", action = "Index" });

            endpoints.MapControllerRoute(
                name: "Prediction",
                pattern: "Prediction/{action=Index}/{id?}",
                defaults: new { controller = "Prediction", action = "Index" });
        }
    }
}
