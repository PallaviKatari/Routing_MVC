var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    // -------------------------
    // 1️⃣ Default MVC route
    // -------------------------
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    // -------------------------
    // 2️⃣ Route Group using Area (MapAreaControllerRoute)
    // -------------------------
    endpoints.MapAreaControllerRoute(
        name: "api-group",
        areaName: "ApiGroup",
        pattern: "api/group/{controller=Employee}/{action=Index}/{id?}"); //https://localhost:7058/api/group/employee/index

    endpoints.MapControllers();  // Enables attribute routing
});

app.Run();

//📌 Final Routes Created

//ProductsController	
///api/products
///api/products/5

//UsersController (Area)	
///api/ApiGroup/users
///api/ApiGroup/users/5

