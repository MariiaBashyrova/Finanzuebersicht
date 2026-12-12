using System.Globalization;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Finanzuebersicht.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<KontoService>();
builder.Services.AddScoped<ZeitraumService>();

builder.Services.AddDbContext<FinanzDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("FinanzDatenbank")));

builder.Services
    .AddDefaultIdentity<Benutzer>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<FinanzDbContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var kultur = new CultureInfo("de-DE");

    options.DefaultRequestCulture = new RequestCulture(kultur);
    options.SupportedCultures = new[] { kultur };
    options.SupportedUICultures = new[] { kultur };
    options.RequestCultureProviders.Clear();
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<FinanzDbContext>();

    db.Database.EnsureCreated();

    var userManager = scope.ServiceProvider
    .GetRequiredService<UserManager<Benutzer>>();

    var benutzer = await userManager.Users.ToListAsync();

    Console.WriteLine($"Registrierte Benutzer: {benutzer.Count}");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseRequestLocalization();
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
