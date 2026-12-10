using CicloHelper.API.Middleware;
using CicloHelper.Application;
using CicloHelper.Infrastructure;
using CicloHelper.Infrastructure.Persistence;
using CicloHelper.Infrastructure.Authentication;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using System.Diagnostics;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "CicloHelper.API")
    .Enrich.With<CorrelationIdEnricher>()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File("logs/ciclohelper-.log",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}",
        retainedFileCountLimit: 30));

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Instance = ctx.HttpContext.Request.Path;
        ctx.ProblemDetails.Extensions["traceId"] = Activity.Current?.Id ?? ctx.HttpContext.TraceIdentifier;
    };
});

// Health checks - separate liveness (no deps) and readiness (with deps)
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>(tags: new[] { "ready" });

// Rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1)
            }));

    options.AddFixedWindowLimiter("fixed", options =>
    {
        options.PermitLimit = 10;
        options.Window = TimeSpan.FromMinutes(1);
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.QueueLimit = 2;
    });

    // Auth endpoints: 20 requests per minute per IP (increased from 5 to reduce false positives on shared networks)
    options.AddFixedWindowLimiter("auth", options =>
    {
        options.PermitLimit = 20;
        options.Window = TimeSpan.FromMinutes(1);
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.QueueLimit = 2;
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Cleanup background service
builder.Services.AddHostedService<CicloHelper.Infrastructure.Authentication.CleanupBackgroundService>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CicloHelper API",
        Version = "v1",
        Description = "API para acompanhamento do ciclo menstrual, bem-estar, diário pessoal, nutrição e exercícios.",
        Contact = new OpenApiContact
        {
            Name = "CicloHelper Team",
            Email = "suporte@ciclohelper.app"
        }
    });

    // Document cookie-based authentication (BFF pattern)
    options.AddSecurityDefinition("CookieAuth", new OpenApiSecurityScheme
    {
        Description = "Authentication via HTTP-only cookie managed by BFF. No token in header required.",
        Name = "Cookie",
        In = ParameterLocation.Cookie,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Cookie"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "CookieAuth" }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Development", policy =>
    {
         policy.WithOrigins("http://localhost:5173", "https://localhost:5173", "http://localhost:8082", "https://localhost:8082")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });

    // Allow configuration of additional CORS origins via environment variable
    // Format: comma-separated origins (e.g., "http://localhost:8082,https://app.example.com")
    var corsOrigins = builder.Configuration["CORS_ALLOWED_ORIGINS"] ?? 
                      Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS");
    
    if (!string.IsNullOrWhiteSpace(corsOrigins))
    {
        var origins = corsOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        options.AddPolicy("Production", policy =>
        {
            policy.WithOrigins(origins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
    }
    else if (!builder.Environment.IsDevelopment())
    {
        // Fail-fast in production if CORS_ALLOWED_ORIGINS is not configured
        // This prevents accidentally deploying with insecure CORS
        options.AddPolicy("Production", policy =>
        {
            policy.WithOrigins("https://invalid-origin-placeholder")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
    }
});

var app = builder.Build();

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.GetLevel = (httpContext, elapsed, ex) => ex != null ? LogEventLevel.Error : LogEventLevel.Information;
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value!);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("TraceId", Activity.Current?.Id ?? httpContext.TraceIdentifier);
    };
});

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger - habilitado via variável de ambiente ENABLE_SWAGGER (default: true em Development)
var enableSwagger = builder.Configuration.GetValue<bool>("ENABLE_SWAGGER", app.Environment.IsDevelopment());
if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CicloHelper API v1");
        options.RoutePrefix = "swagger";
        options.DisplayRequestDuration();
        options.EnableTryItOutByDefault();
    });
}

if (app.Environment.IsDevelopment())
{
    app.UseCors("Development");

    // HTTPS Redirection apenas em Development (com certificado dev)
    app.UseHttpsRedirection();
}
// Em Production: TLS termina no reverse proxy (nginx, Azure Front Door, etc.)
// Não usar UseHttpsRedirection() pois não há porta HTTPS configurada no container
else
{
    // Use Production CORS policy - will fail if CORS_ALLOWED_ORIGINS not configured
    var corsOrigins = app.Configuration["CORS_ALLOWED_ORIGINS"] ?? 
                      Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS");
    
    if (string.IsNullOrWhiteSpace(corsOrigins))
    {
        // Log warning but do not crash - allow startup for health checks
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogWarning("CORS_ALLOWED_ORIGINS not configured in Production. CORS will reject all origins.");
    }
    
    app.UseCors("Production");
}

app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();

    // Register test email endpoints (Development only)
    if (app.Environment.IsDevelopment())
    {
        app.MapTestEmailEndpoints(app.Environment);
    }

// Endpoint raiz simples para info da API
app.MapGet("/", () => Results.Json(new
{
    name = "CicloHelper API",
    version = "v1",
    description = "API para acompanhamento do ciclo menstrual, bem-estar, diário pessoal, nutrição e exercícios.",
    docs = "/swagger",
    health = new { live = "/health/live", ready = "/health/ready", full = "/health" }
})).ExcludeFromDescription();

// Liveness probe - no external dependencies, just process alive
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

// Readiness probe - includes database and other dependencies
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

// Full health check - all checks
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration.TotalMilliseconds
            }),
            totalDuration = report.TotalDuration.TotalMilliseconds
        };
        await context.Response.WriteAsJsonAsync(response);
    }
});

app.Run();
