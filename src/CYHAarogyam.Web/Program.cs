using System.Text.Encodings.Web;
using System.Text.Unicode;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Data;
using CYHAarogyam.Services;
using CYHAarogyam.Web.Filters;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

var resilienceSettings = new DataResilienceSettings
{
    EnableSampleFallbackOnDbFailure = !string.Equals(
        builder.Configuration["DataMode:EnableSampleFallbackOnDbFailure"],
        "false",
        StringComparison.OrdinalIgnoreCase)
};

var adminDemoSettings = new AdminDemoSettings
{
    InviteCode = builder.Configuration["AdminAuth:InviteCode"] ?? "CYH-ADMIN-2026",
    EnableDemoBypass = string.Equals(builder.Configuration["AdminAuth:EnableDemoBypass"], "true", StringComparison.OrdinalIgnoreCase),
    DemoEmail = builder.Configuration["AdminAuth:DemoEmail"] ?? "demo@aarogyamshriayurveda.com",
    DemoPassword = builder.Configuration["AdminAuth:DemoPassword"] ?? "Demo@123"
};

var keysDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys");
Directory.CreateDirectory(keysDir);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysDir));

builder.Services.AddDataLayer();
builder.Services.AddApplicationServices(resilienceSettings, adminDemoSettings);
builder.Services.AddAuthentication("AdminCookie")
    .AddCookie("AdminCookie", options =>
    {
        options.Cookie.Name = "CYHAarogyam.Admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/Admin/Auth/Login";
        options.LogoutPath = "/Admin/Auth/Logout";
        options.AccessDeniedPath = "/Admin/Auth/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });
builder.Services.AddScoped<SiteSettingsFilter>();
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<SiteSettingsFilter>();
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage", "?statusCode={0}");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
