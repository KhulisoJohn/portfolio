
using DotNetEnv;
using Serilog;
using Server.Data;
using Server.Extensions;
using Server.Health;
using Server.Services;

Env.Load();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting up Server");

    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.AddEnvironmentVariables();

    // ============================================================
    // SERILOG
    // ============================================================

    builder.Host.UseSerilog((context, services, loggerConfig) =>
        loggerConfig
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                path: "logs/log-.txt",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                shared: true));

    // ============================================================
    // MONGODB
    // ============================================================

    var mongoConnectionString =
        Environment.GetEnvironmentVariable("MONGO_CONNECTION_STRING")
        ?? throw new Exception("MONGO_CONNECTION_STRING missing");

    var mongoDatabaseName =
        Environment.GetEnvironmentVariable("MONGO_DATABASE_NAME")
        ?? "PortfolioDb";

    builder.Services.Configure<MongoSettings>(options =>
    {
        options.ConnectionString = mongoConnectionString;
        options.DatabaseName = mongoDatabaseName;
    });

    // ============================================================
    // HEALTH CHECKS
    // ============================================================

    builder.Services.AddHealthChecks()
        .AddCheck<MongoDbHealthCheck>("mongodb");

    // ============================================================
    // BREVO
    // ============================================================

    builder.Services.Configure<BrevoSettings>(options =>
    {
        options.ApiKey =
            Environment.GetEnvironmentVariable("BREVO_API_KEY") ?? "";

        options.SenderEmail =
            Environment.GetEnvironmentVariable("BREVO_SENDER_EMAIL") ?? "";

        options.SenderName =
            Environment.GetEnvironmentVariable("BREVO_SENDER_NAME") ?? "";

        options.RecipientEmail =
            Environment.GetEnvironmentVariable("BREVO_RECIPIENT_EMAIL") ?? "";
    });

    // ============================================================
    // JWT
    // ============================================================

    builder.Services.Configure<JwtSettings>(options =>
    {
        options.Secret =
            Environment.GetEnvironmentVariable("JWT_SECRET") ?? "";

        options.Issuer =
            Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "";

        options.Audience =
            Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "";

        options.ExpiryMinutes = int.Parse(
            Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES")
            ?? "120");
    });

    // ============================================================
    // ADMIN
    // ============================================================

    builder.Services.Configure<AdminUserSettings>(options =>
    {
        options.Username =
            Environment.GetEnvironmentVariable("ADMIN_USERNAME") ?? "";

        options.PasswordHash =
            (Environment.GetEnvironmentVariable("ADMIN_PASSWORD_HASH") ?? "")
                .Trim()
                .Trim('"');
    });

    // ============================================================
    // DEPENDENCY INJECTION
    // ============================================================

    builder.Services.AddSingleton<PortfolioDbContext>();

    builder.Services.AddHttpClient<IEmailService, BrevoEmailService>();

    builder.Services.AddScoped<IContactService, ContactService>();

    builder.Services.AddScoped<IBlogService, BlogService>();

    builder.Services.AddScoped<IBlogImageService, BlogImageService>();

    builder.Services.AddScoped<IAuthService, AuthService>();

    // ============================================================
    // CONTROLLERS / SWAGGER
    // ============================================================

    builder.Services.AddControllers();

    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen();

    // ============================================================
    // RATE LIMITING
    // ============================================================

    builder.Services.AddApiRateLimiting();

    // ============================================================
    // CORS
    // ============================================================

    var allowedOrigins = builder.Configuration
        .GetSection("CorsSettings:AllowedOrigins")
        .Get<string[]>()
        ?? Array.Empty<string>();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("PortfolioFrontend", policy =>
        {
            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });

    // ============================================================
    // JWT AUTHENTICATION
    // ============================================================

    builder.Services.AddJwtAuthentication(builder.Configuration);

    // ============================================================
    // BUILD APPLICATION
    // ============================================================

    var app = builder.Build();

    // ============================================================
    // REQUEST LOGGING
    // ============================================================

    app.UseSerilogRequestLogging();

    // ============================================================
    // GLOBAL EXCEPTION HANDLING
    // ============================================================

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
                var feature = context.Features.Get<
                    Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();

                if (feature?.Error is { } ex)
                {
                    Log.Error(
                        ex,
                        "Unhandled exception on {Path}",
                        context.Request.Path);
                }

                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(
                    "{\"message\":\"An unexpected error occurred.\"}");
            });
        });
    }

    // ============================================================
    // SWAGGER
    // ============================================================

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // ============================================================
    // HTTPS
    // ============================================================

    // Disabled while testing HTTP locally.
    // Enable HTTPS redirection for production deployments.
    // app.UseHttpsRedirection();

    // ============================================================
    // STATIC FILES
    // ============================================================

    // Makes uploaded blog cover images publicly accessible.
    app.UseStaticFiles();

    // ============================================================
    // MIDDLEWARE
    // ============================================================

    app.UseCors("PortfolioFrontend");

    app.UseRateLimiter();

    app.UseAuthentication();

    app.UseAuthorization();

    // ============================================================
    // API ENDPOINTS
    // ============================================================

    app.MapControllers();

    // ============================================================
    // HEALTH CHECK
    // ============================================================

    app.MapHealthChecks("/health");

    // ============================================================
    // RUN
    // ============================================================

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Server terminated unexpectedly during startup");
}
finally
{
    Log.CloseAndFlush();
}
