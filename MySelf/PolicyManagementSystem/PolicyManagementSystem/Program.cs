using Microsoft.EntityFrameworkCore;
using PolicyManagementSystem.Data;
using PolicyManagementSystem.Helper;
using PolicyManagementSystem.Repositorys;
using PolicyManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
   options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));
builder.Services.AddHttpClient();

var app = builder.Build();

// ✅ Production-specific exception handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts(); // HTTP Strict Transport Security
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

// ✅ Custom global exception handler
app.UseMiddleware<CustomExceptionMiddleware>();

// ✅ Default Route: THIS IS CORRECT
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Policy}/{action=Index}/{id?}"
);

app.Run();
