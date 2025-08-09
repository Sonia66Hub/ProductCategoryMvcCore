using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ProductCategoryMvcCore.Models;
using ProductCategoryMvcCore.Services;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// ?? Connection String
var connectionString = builder.Configuration.GetConnectionString("con") ??
    throw new InvalidOperationException("Connection string 'con' not found.");

// ?? DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// ?? Dependency Injection
builder.Services.AddScoped<IUserService, UserService>();

// ?? Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MyAuthCookie";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// ?? Authorization Policy (Optional)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireUserRole", policy => policy.RequireRole("User"));
});

// ?? MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ?? Seed Default Admin/User Accounts (Optional)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var userService = services.GetRequiredService<IUserService>();

        var adminUser = await userService.GetUserByEmail("admin@example.com");
        if (adminUser == null)
        {
            await userService.CreateUser("admin@example.com", "AdminP@ss123", new List<string> { "Admin", "User" });
            Console.WriteLine("? Admin user created.");
        }

        var regularUser = await userService.GetUserByEmail("user@example.com");
        if (regularUser == null)
        {
            await userService.CreateUser("user@example.com", "UserP@ss123", new List<string> { "User" });
            Console.WriteLine("? Regular user created.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "? Error occurred during seeding.");
    }
}

// ?? Middleware Setup
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
