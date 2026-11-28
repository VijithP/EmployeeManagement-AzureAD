using Azure.Identity;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
var builder = WebApplication.CreateBuilder(args);

// 1. Configure Microsoft Entra ID authentication
builder.Services
    .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(
        builder.Configuration.GetSection("AzureAd"));

// 2. Configure MVC and Microsoft Identity UI
builder.Services
    .AddControllersWithViews()
    .AddMicrosoftIdentityUI();

// Add services to the container.
builder.Services.AddControllersWithViews().AddMicrosoftIdentityUI();;
builder.Services.AddScoped<EmployeeRepository>();



// // Azure Key Vault URL
// var keyVaultUrl = new Uri(
//     "https://kwemployeemanagement.vault.azure.net/"
// );

// // Connect to Azure Key Vault
// builder.Configuration.AddAzureKeyVault(
//     keyVaultUrl,
//     new DefaultAzureCredential()
// );

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
