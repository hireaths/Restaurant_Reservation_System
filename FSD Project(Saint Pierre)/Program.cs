
using FSD_Project_Saint_Pierre_.Components;
using FSD_Project_Saint_Pierre_.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.User.RequireUniqueEmail = true;

    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(
    IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();

    if (!await db.MenuItems.AnyAsync())
    {
        db.MenuItems.AddRange(
            new MenuItem { MenuType = MenuType.Food, Category = "Starters", Name = "Seared Scallops", Description = "Fresh scallops with a delicate seasonal garnish.", Price = 28m },
            new MenuItem { MenuType = MenuType.Food, Category = "Starters", Name = "Roasted Pumpkin Soup", Description = "Slow-roasted pumpkin with aromatic herbs.", Price = 18m },
            new MenuItem { MenuType = MenuType.Food, Category = "Main Courses", Name = "Grilled Beef Tenderloin", Description = "Premium beef served with seasonal vegetables.", Price = 58m },
            new MenuItem { MenuType = MenuType.Food, Category = "Main Courses", Name = "Pan-Seared Salmon", Description = "Fresh salmon with a light butter sauce.", Price = 42m },

            new MenuItem { MenuType = MenuType.Drinks, Category = "Wine", Name = "House Red", Description = "Medium-bodied red, by the glass.", Price = 16m },
            new MenuItem { MenuType = MenuType.Drinks, Category = "Non-Alcoholic", Name = "Sparkling Elderflower", Description = "Chilled elderflower with a squeeze of lime.", Price = 9m },

            new MenuItem { MenuType = MenuType.Seasonal, Category = "Specials", Name = "Winter Truffle Risotto", Description = "Creamy risotto finished with shaved truffle.", Price = 48m }
        );
        await db.SaveChangesAsync();
    }

    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

