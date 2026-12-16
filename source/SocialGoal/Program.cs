using System;
using System.Linq;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SocialGoal.Data;
using SocialGoal.Data.Identity;
using SocialGoal.Data.Infrastructure;
using SocialGoal.Data.Models;
using SocialGoal.Data.Repository;
using SocialGoal.Mappings;
using SocialGoal.Model.Models;
using SocialGoal.Service;
using SocialGoal.Web.Mailers;

// Entity Framework initializer (was in Global.asax Application_Start)
System.Data.Entity.Database.SetInitializer(new GoalsSampleData());

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SocialGoalEntities") ?? string.Empty;

// Autofac is the application's dependency-injection container (as in the old Bootstrapper)
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();
    container.Register(c => new DatabaseFactory(connectionString)).As<IDatabaseFactory>().InstancePerLifetimeScope();
    container.RegisterAssemblyTypes(typeof(FocusRepository).Assembly)
        .Where(t => t.Name.EndsWith("Repository"))
        .AsImplementedInterfaces().InstancePerLifetimeScope();
    container.RegisterAssemblyTypes(typeof(GoalService).Assembly)
        .Where(t => t.Name.EndsWith("Service"))
        .AsImplementedInterfaces().InstancePerLifetimeScope();
});

builder.Services
    .AddControllersWithViews()
    .AddControllersAsServices()
    .AddJsonOptions(options =>
    {
        // ASP.NET MVC wrote JSON property names exactly as declared; keep them
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.DictionaryKeyPolicy = null;
    });

// AutoMapper (was AutoMapperConfiguration.Configure)
builder.Services.AddSingleton<IMapper>(sp =>
{
    var configuration = new MapperConfiguration(cfg =>
    {
        cfg.AddProfile<DomainToViewModelMappingProfile>();
        cfg.AddProfile<ViewModelToDomainMappingProfile>();
    }, sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>());
    return configuration.CreateMapper();
});

// Session (was in-process ASP.NET session state)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ASP.NET Identity: same user store (SocialGoalEntities) and the same password rules as before
builder.Services.AddScoped(sp => new SocialGoalEntities(connectionString));
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = false;
        options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    })
    .AddUserStore<ApplicationUserStore>();
// Keep writing password hashes in the ASP.NET Identity 1.0/2.0 format, so the stored hashes stay readable by the old application
builder.Services.Configure<PasswordHasherOptions>(options =>
    options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2);

// Authentication: application cookie (was Forms/OWIN cookie) + external cookie for Google sign-in
var authentication = builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Account/Login";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.Cookie.HttpOnly = true;
    })
    .AddCookie(IdentityConstants.ExternalScheme, options =>
    {
        options.Cookie.Name = IdentityConstants.ExternalScheme;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
    });

var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    authentication.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
    {
        options.SignInScheme = IdentityConstants.ExternalScheme;
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
    });
}

builder.Services.AddAuthorization();

// Mail
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IUserMailer, UserMailer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
