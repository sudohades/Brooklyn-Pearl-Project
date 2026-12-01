using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;
using BrooklynPearlManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure SQLite database context via Entity Framework Core with Identity.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Identity with ApplicationUser and IdentityRole.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Configure cookie authentication.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});

// Register authorization policies.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageGuests", policy =>
        policy.RequireRole("Receptionist"));

    options.AddPolicy("CanManageTables", policy =>
        policy.RequireRole("Receptionist"));

    options.AddPolicy("CanManageReservations", policy =>
        policy.RequireRole("Receptionist", "Restaurant Staff"));

    options.AddPolicy("CanUpdateReservationStatus", policy =>
        policy.RequireRole("Restaurant Staff"));

    options.AddPolicy("CanViewReports", policy =>
        policy.RequireRole("Manager"));

    options.AddPolicy("CanBackupDatabase", policy =>
        policy.RequireRole("Manager"));

    options.AddPolicy("CanManageUsers", policy =>
        policy.RequireRole("Manager"));
});

// Register application services.
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<OccupancyService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<BackupService>();

var app = builder.Build();

// Apply migrations before seeding or serving requests.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Receptionist", "Restaurant Staff", "Manager" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Unable to create role '{role}'. " +
                    string.Join("; ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }

    // Demo accounts are created only in Development and only when they do not exist.
    // Existing passwords are never overwritten. Production accounts must be provisioned externally.
    if (app.Environment.IsDevelopment())
    {
        await SeedDemoAccountAsync(
            userManager,
            "Manager",
            builder.Configuration["SeedAccounts:Manager:Email"]!,
            builder.Configuration["SeedAccounts:Manager:Password"]!,
            builder.Configuration["SeedAccounts:Manager:FullName"]!);

        await SeedDemoAccountAsync(
            userManager,
            "Receptionist",
            builder.Configuration["SeedAccounts:Receptionist:Email"]!,
            builder.Configuration["SeedAccounts:Receptionist:Password"]!,
            builder.Configuration["SeedAccounts:Receptionist:FullName"]!);

        await SeedDemoAccountAsync(
            userManager,
            "Restaurant Staff",
            builder.Configuration["SeedAccounts:RestaurantStaff:Email"]!,
            builder.Configuration["SeedAccounts:RestaurantStaff:Password"]!,
            builder.Configuration["SeedAccounts:RestaurantStaff:FullName"]!);
    }
}

static async Task SeedDemoAccountAsync(
    UserManager<ApplicationUser> userManager,
    string role,
    string email,
    string password,
    string fullName)
{
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
    {
        throw new InvalidOperationException($"Seed account configuration for {role} is incomplete.");
    }

    var user = await userManager.FindByEmailAsync(email);
    if (user != null)
    {
        return;
    }

    user = new ApplicationUser
    {
        UserName = email,
        Email = email,
        EmailConfirmed = true,
        FullName = fullName
    };

    var createResult = await userManager.CreateAsync(user, password);
    if (!createResult.Succeeded)
    {
        throw new InvalidOperationException(
            $"Unable to create demo account '{email}'. " +
            string.Join("; ", createResult.Errors.Select(error => error.Description)));
    }

    var roleResult = await userManager.AddToRoleAsync(user, role);
    if (!roleResult.Succeeded)
    {
        throw new InvalidOperationException(
            $"Unable to assign role '{role}' to '{email}'. " +
            string.Join("; ", roleResult.Errors.Select(error => error.Description)));
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
