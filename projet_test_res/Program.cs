using Microsoft.EntityFrameworkCore;
using projet_test_res.Data;
using projet_test_res.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Configuration de la chaîne de connexion
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Ajouter les services au conteneur.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Gestion des rôles ajoutée ici
builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Exiger la confirmation de compte
})
.AddRoles<IdentityRole>() // Ajout des rôles
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Ajoutez cette ligne pour Razor Pages

var app = builder.Build();

// Configurer le pipeline de requête HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    // Créer le rôle "Admin" s'il n'existe pas
    if (await roleManager.RoleExistsAsync("Admin"))
    {
    }
    else
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Vérifier si l'utilisateur admin existe déjà
    var adminUser = await userManager.FindByEmailAsync("admin@exemple.com");

    if (adminUser == null)
    {
        // Créer un nouvel utilisateur admin uniquement s'il n'existe pas
        var newAdmin = new User
        {
            UserName = "admin@exemple.com",
            Email = "admin@exemple.com",
            EmailConfirmed = true // Confirmer le compte admin par défaut
        };

        var result = await userManager.CreateAsync(newAdmin, "AdminPassword123!");

        // Vérifiez si la création a réussi avant d'ajouter au rôle
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
        else
        {
            // Gérez les erreurs ici (facultatif)
            foreach (var error in result.Errors)
            {
                Console.WriteLine(error.Description);
            }
        }
    }
}


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
