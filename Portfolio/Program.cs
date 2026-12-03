
using Microsoft.AspNetCore.Authentication.Cookies;
using Npgsql;
using Portfolio.Data;
using Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// MVC
// ==========================================

builder.Services.AddControllersWithViews();

// ==========================================
// DATABASE CONNECTION
// ==========================================

var connectionString =
    builder.Configuration.GetConnectionString("Portfolio");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "The Portfolio connection string is missing. " +
        "Configure it using User Secrets.");
}

// Configure PostgreSQL connection settings.
var connectionSettings =
    new NpgsqlConnectionStringBuilder(connectionString)
    {
        Timeout = 30,
        CommandTimeout = 60,
        KeepAlive = 30,
        Pooling = true
    };

// Create the database connection.
var dataSource =
    NpgsqlDataSource.Create(connectionSettings.ConnectionString);

builder.Services.AddSingleton(dataSource);

// ==========================================
// REPOSITORIES
// One repository per database table
// ==========================================

builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<ProjectRepository>();
builder.Services.AddScoped<ProjectImageRepository>();
builder.Services.AddScoped<MediaRepository>();
builder.Services.AddScoped<MediaFileService>();

// ==========================================
// SERVICES
// ==========================================

builder.Services.AddScoped<StorageService>();

// ==========================================
// EDITOR AUTHENTICATION
// ==========================================

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";

        options.Cookie.Name = "Portfolio.Editor";
        options.Cookie.HttpOnly = true;
        
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;

        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// ==========================================
// BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// ERROR HANDLING
// ==========================================

app.UseExceptionHandler("/Home/Error");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/Home/Status",
    "?code={0}");

// ==========================================
// MIDDLEWARE
// ==========================================

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// DEFAULT ROUTE
// ==========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ==========================================
// RUN APPLICATION
// ==========================================

app.Run();
