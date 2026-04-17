using Microsoft.AspNetCore.Localization;
using System.Globalization;
using BankApp.Services; // Підключаємо папку з сервісами

var builder = WebApplication.CreateBuilder(args);

// Додаємо сервіси MVC
builder.Services.AddControllersWithViews();

// === ВИПРАВЛЕННЯ ПОМИЛКИ (Реєстрація сервісів) ===
builder.Services.AddSingleton<InMemoryDebtRepository>();
builder.Services.AddTransient<DebtCalculatorService>();
// =================================================

var app = builder.Build();

// === БЛОК ЛОКАЛІЗАЦІЇ (УКРАЇНСЬКА МОВА) ===
var defaultCulture = new CultureInfo("uk-UA");
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(defaultCulture),
    SupportedCultures = new List<CultureInfo> { defaultCulture },
    SupportedUICultures = new List<CultureInfo> { defaultCulture }
};
app.UseRequestLocalization(localizationOptions);
// ===========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();