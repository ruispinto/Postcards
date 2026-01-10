using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Postcards.DataAccess.Data;
using Postcards.DataAccess.DbInitializer;
using Postcards.DataAccess.Repository;
using Postcards.DataAccess.Repository.IRepository;
using Postcards.Utility;
using Postcards.Utility.Services;
using System;
using CultureService = Postcards.Utility.Services.CultureService;
using EmailSender = Postcards.Utility.Services.EmailSender;
using ICultureService = Postcards.Utility.Services.ICultureService;
using IEmailSender = Postcards.Utility.Services.IEmailSender;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

// application cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Customer/Home/Index";
    options.AccessDeniedPath = $"/Customer/Home/Index";
});

builder.Services.AddAuthentication()
    .AddFacebook(facebookOptions =>
        {
            facebookOptions.AppId = builder.Configuration["Authentication:Facebook:ClientId"]!;
            facebookOptions.AppSecret = builder.Configuration["Authentication:Facebook:ClientSecret"]!;
        })
    .AddGoogle(googleOptions =>
        {
            googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
            googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
        })
    .AddMicrosoftAccount(microsoftOptions =>
    {
        microsoftOptions.ClientId = builder.Configuration["Authentication:Microsoft:ClientId"]!;
        microsoftOptions.ClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"]!;
    })
    ;

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

// register culture service
builder.Services.AddScoped<ICultureService, CultureService>();

builder.Services.AddRazorPages();

builder.Services.AddScoped<IDbInitializer, DbInitializer>();

// start of longer session timeout
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// end of longer session timeout

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            var exceptionFeature =
                context.Features.Get<IExceptionHandlerPathFeature>();

            var exception = exceptionFeature?.Error;

            if (exception is SqlException ||
                exception is DbUpdateException ||
                exception?.InnerException is SqlException)
            {
                context.Response.Redirect("/maintenance");
            }
            else
            {
                context.Response.Redirect("/Error");
            }
        });
    });
}

app.Use(async (context, next) =>
{
    if (!context.Request.Path.StartsWithSegments("/maintenance"))
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await db.Database.OpenConnectionAsync();
            await db.Database.CloseConnectionAsync();
        }
        catch
        {
            context.Response.Redirect("/maintenance");
            return;
        }
    }

    await next();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Maintenance/Index");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// read cookie and apply culture using the service
app.Use(async (context, next) =>
{
    var cultureService = context.RequestServices.GetRequiredService<ICultureService>();
    if (context.Request.Cookies.TryGetValue("Language", out var cookie))
    {
        var culture = cultureService.GetCulture(cookie);
        cultureService.ApplyCulture(culture);
    }
    else
    {
        var culture = cultureService.GetCulture("pt");
        cultureService.ApplyCulture(culture);
    }
    await next.Invoke();
});


app.UseAuthentication();
app.UseAuthorization();

// invoke the initialize method every time the app starts
SeedDatabase();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

app.Run();

void SeedDatabase()
{
    using (var scope = app.Services.CreateScope())
    {
        var dbInitialize = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
        dbInitialize.Initialize();
    }
}
