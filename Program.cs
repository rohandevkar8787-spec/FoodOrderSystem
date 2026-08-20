using Microsoft.EntityFrameworkCore;
using FoodOrderSystem.Data; // Ensure this matches your project's namespace

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache(); // Required for Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session expires after 30 mins
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// 1. Add services to the container.
builder.Services.AddControllersWithViews();

// 2. Register ApplicationDbContext with SQL Server
// This tells the app to use the "DefaultConnection" string from appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// In .NET 8/9/10, MapStaticAssets replaces UseStaticFiles for better performance
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=CustomerLogin}/{id?}");

app.Run();