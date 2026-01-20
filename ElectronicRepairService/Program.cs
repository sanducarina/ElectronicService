using ElectronicRepairService.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1) Connection string (MySQL / XAMPP)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 2) EF Core DbContext (MySQL)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 3) Identity + Roles + UI
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddDefaultUI();

// 4) Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AngajatOnly", policy => policy.RequireRole("Angajat"));
    options.AddPolicy("ClientOnly", policy => policy.RequireRole("Client"));
});

// 5) Razor Pages + restrictii pe foldere/pagini 
builder.Services.AddRazorPages(options =>
{
    // Angajat vede CRUD
    options.Conventions.AuthorizeFolder("/Clienti", "AngajatOnly");
    options.Conventions.AuthorizeFolder("/Dispozitive", "AngajatOnly");
    options.Conventions.AuthorizeFolder("/ComenziReparatie", "AngajatOnly");
    options.Conventions.AuthorizeFolder("/StariReparatie", "AngajatOnly");
    options.Conventions.AuthorizeFolder("/PozeReparatie", "AngajatOnly");
    options.Conventions.AuthorizePage("/StatusReparatii");

    // Client vede pagina lui 
    options.Conventions.AuthorizePage("/ComenzileMele", "ClientOnly");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    // Roluri
    string[] roles = { "Angajat", "Client" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Angajat prestabilit
    var workerEmail = "angajat@service.local";
    var workerPassword = "Angajat123!";

    var worker = await userManager.FindByEmailAsync(workerEmail);
    if (worker == null)
    {
        worker = new IdentityUser
        {
            UserName = workerEmail,
            Email = workerEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(worker, workerPassword);
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(worker, "Angajat");
        }
    }
    else
    {
        // asigura rolul
        if (!await userManager.IsInRoleAsync(worker, "Angajat"))
        {
            await userManager.AddToRoleAsync(worker, "Angajat");
        }
    }
}

app.Run();
