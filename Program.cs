// using ProjetRH.Models;
// using Microsoft.EntityFrameworkCore;


// var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// builder.Services.AddControllersWithViews(); // Pour MVC classiques

// var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.UseDeveloperExceptionPage();
// }

// app.UseRouting();
// app.UseEndpoints(endpoints =>
// {
//     endpoints.MapControllerRoute(
//         name: "default",
//         pattern: "{controller=Home}/{action=Index}/{id?}");
// });

// app.Run(); // <-- cette ligne lance vraiment ton serveur web !

using ProjetRH.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}


// Affichage détaillé des erreurs en dev
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();           // Ajoute cette ligne pour servir les fichiers statiques (js/css/images)

app.UseRouting();

app.UseAuthorization();         // Si tu as de l'authentification

// ==> Modifie ici la route par défaut selon tes contrôleurs réels :
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Employe}/{action=Index}/{id?}");

    endpoints.MapControllerRoute(
        name: "Employe",
        pattern: "Employe/{action=Index}/{id?}",
        defaults: new { controller = "Employe", action = "Index" });
    
    endpoints.MapControllerRoute(
        name: "Absence",
        pattern: "Absence/{action=Index}/{id?}",
        defaults: new { controller = "Absence", action = "Index" });

    endpoints.MapControllerRoute(
        name: "Formation",
        pattern: "Formation/{action=Index}/{id?}",
        defaults: new { controller = "Formation", action = "Index" });

    endpoints.MapControllerRoute(
        name: "Performance",
        pattern: "Performance/{action=Index}/{id?}",
        defaults: new { controller = "Performance", action = "Index" });

    endpoints.MapControllerRoute(
        name: "Rapport",
        pattern: "Rapport/{action=Index}/{id?}",
        defaults: new { controller = "Rapport", action = "Index" });

    endpoints.MapControllerRoute(
        name: "Prediction",
        pattern: "Prediction/{action=Index}/{id?}",
        defaults: new { controller = "Prediction", action = "Index" });

    // Ajoute ici d'autres routes si tu as d'autres entités/contrôleurs
});


app.Run();
