namespace CicloHelper.Infrastructure
{
    using CicloHelper.Application.Authentication;
    using CicloHelper.Application.MenstrualTracking;
    using CicloHelper.Infrastructure.Authentication;
    using CicloHelper.Infrastructure.MenstrualTracking;
    using CicloHelper.Infrastructure.Persistence;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Resend;

    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                }));

            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

            // Authentication services
            services.AddScoped<IEmailVerificationCodeRepository, EmailVerificationCodeRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICodeGenerator, CodeGenerator>();
            services.AddScoped<ICodeHasher, CodeHasher>();
            services.AddScoped<IDateTimeProvider, DateTimeProvider>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAltchaService, AltchaService>();
            services.AddScoped<IIdempotencyKeyRepository, IdempotencyKeyRepository>();

            // Menstrual Tracking services
            services.AddScoped<IMenstrualPeriodRepository, MenstrualPeriodRepository>();

            // Cleanup service
            services.AddScoped<ICleanupService, CleanupService>();

            // Email sender - register based on environment
            var hostEnvironment = services.BuildServiceProvider().GetRequiredService<IHostEnvironment>();
            
            if (hostEnvironment.IsDevelopment())
            {
                services.AddScoped<IEmailSender, DevelopmentEmailSender>();
            }
            else
            {
                services.AddSingleton<IResend>(sp =>
                {
                    var apiKey = configuration["Resend:ApiKey"] ?? Environment.GetEnvironmentVariable("RESEND_API_KEY");
                    if (string.IsNullOrWhiteSpace(apiKey))
                        throw new InvalidOperationException("Resend API not configured.");
                    return ResendClient.Create(apiKey);
                });
                services.AddScoped<IEmailSender, ResendEmailSender>();
            }

            // Session service
            services.AddHttpContextAccessor();
            services.Configure<CicloHelper.Infrastructure.Authentication.CookieAuthenticationOptions>(configuration.GetSection("CookieAuth"));
            services.AddScoped<ISessionService, SessionService>();

            // Cookie authentication
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    options.Cookie.Name = configuration["CookieAuth:CookieName"] ?? "ciclohelper.session";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Strict;
                    options.Cookie.MaxAge = TimeSpan.FromDays(7);
                    options.SlidingExpiration = true;
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                    options.LoginPath = configuration["CookieAuth:LoginPath"] ?? "/auth/login";
                    options.AccessDeniedPath = configuration["CookieAuth:AccessDeniedPath"] ?? "/auth/access-denied";
                    options.Events.OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    };
                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    };
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
            });

            return services;
        }
    }
}
