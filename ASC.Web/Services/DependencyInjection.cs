using ASC.Business;
using ASC.Business.Interfaces;
using ASC.DataAccess;
using ASC.Solution.Services;
using ASC.Web.Configuration;
using ASC.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ASC.Web.Services
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddConfig(this IServiceCollection services, IConfiguration config)
        {
            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddOptions();
            services.Configure<ApplicationSettings>(config.GetSection("AppSettings"));

            services.AddAuthentication()
                .AddGoogle(options =>
                {
                    IConfigurationSection googleSection = config.GetSection("Authentication:Google");

                    options.ClientId = googleSection["ClientId"];
                    options.ClientSecret = googleSection["ClientSecret"];
                });

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = config["CacheSettings:CacheConnectionString"];
                options.InstanceName = config["CacheSettings:CacheInstance"];
            });

            return services;
        }

        // ================= ADD DEPENDENCIES =================
        public static IServiceCollection AddMyDependencyGroup(this IServiceCollection services)
        {
            // 🔹 DbContext
            services.AddScoped<DbContext, ApplicationDbContext>();

            // 🔹 Identity
            services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // 🔹 Services
            services.AddTransient<IEmailSender, AuthMessageSender>();
            services.AddTransient<ISmsSender, AuthMessageSender>();
            services.AddSingleton<IIdentitySeed, IdentitySeed>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // 🔹 Master Data (đã thêm vào đây)
            services.AddScoped<IMasterDataCacheOperations, MasterDataCacheOperations>();
            services.AddScoped<IServiceRequestOperations, ServiceRequestOperations>();
            services.AddScoped<IMasterDataOperations, MasterDataOperations>();

            services.AddAutoMapper(typeof(ApplicationDbContext));

            // 🔹 Cache + Session
            services.AddDistributedMemoryCache();
            services.AddSession();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<INavigationCacheOperations, NavigationCacheOperations>();

            // 🔹 MVC + Razor
            services.AddRazorPages();
            services.AddControllersWithViews();
            services.AddDatabaseDeveloperPageExceptionFilter();

            return services;
        }
    }
}