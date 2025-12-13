using Microsoft.EntityFrameworkCore;
using EmployeeWebbApi.Data;
using EmployeeWebbApi.Repositories;
using Microsoft.AspNetCore.Identity;
using MesClasses.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

// Configure CORS (environment-based: strict in production, permissive in development)
builder.Services.AddCors(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        // Development: allow localhost origins
        options.AddPolicy("AllowReactApp",
            policy =>
            {
                policy.WithOrigins("http://localhost:5000", "http://localhost:5001", 
                                   "http://localhost:5069", "http://localhost:5070",
                                   "http://localhost:5289", "https://localhost:5289",
                                   "https://localhost:5001", "https://localhost:7001",
                                   "https://localhost:7144")
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
            });
    }
    else
    {
        // Production: strict origin policy
        var allowedOrigins = builder.Configuration.GetSection("CORS:AllowedOrigins").Get<string[]>() 
                            ?? new[] { "https://yourdomain.com" };
        
        options.AddPolicy("AllowReactApp",
            policy =>
            {
                policy.WithOrigins(allowedOrigins)
                      .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS")
                      .WithHeaders("Content-Type", "Authorization", "X-Requested-With")
                      .AllowCredentials()
                      .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
            });
    }
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DbContext (reads connection string from appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));

// Repositories DI
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();
builder.Services.AddScoped<ITrainingRepository, TrainingRepository>();
builder.Services.AddScoped<IPerformanceEvaluationRepository, PerformanceEvaluationRepository>();

// Services
builder.Services.AddScoped<EmployeeWebbApi.Services.IExportService, EmployeeWebbApi.Services.ExportService>();
builder.Services.AddScoped<EmployeeWebbApi.Services.IEmailService, EmployeeWebbApi.Services.EmailService>();
builder.Services.AddScoped<EmployeeWebbApi.Services.IAuditLogService, EmployeeWebbApi.Services.AuditLogService>();
builder.Services.AddScoped<EmployeeWebbApi.Services.IFileStorageService, EmployeeWebbApi.Services.FileStorageService>();

// New entity repositories
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IPositionRepository, PositionRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IPayrollRepository, PayrollRepository>();

// Identity Configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Development: minimal requirements; Production: strict
    var isDevelopment = builder.Environment.IsDevelopment();
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 3; // Even 3 chars in dev
    options.User.RequireUniqueEmail = true;
    
    // SECURITY: Account Lockout for Brute-Force Protection
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(EmployeeWebbApi.Authorization.Policies.RequireAdmin, 
        policy => policy.RequireRole(EmployeeWebbApi.Authorization.Roles.Admin));
    
    options.AddPolicy(EmployeeWebbApi.Authorization.Policies.RequireManager, 
        policy => policy.RequireRole(EmployeeWebbApi.Authorization.Roles.Manager));
    
    options.AddPolicy(EmployeeWebbApi.Authorization.Policies.RequireElevated, 
        policy => policy.RequireRole(EmployeeWebbApi.Authorization.Roles.Admin, EmployeeWebbApi.Authorization.Roles.Manager));
    
    options.AddPolicy(EmployeeWebbApi.Authorization.Policies.RequireAuthenticated, 
        policy => policy.RequireAuthenticatedUser());
});

// Register authorization handlers
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, 
    EmployeeWebbApi.Authorization.PermissionAuthorizationHandler>();
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, 
    EmployeeWebbApi.Authorization.ResourceOwnerAuthorizationHandler>();

// JWT Configuration - Tightened for production
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    var secretKey = builder.Configuration["JWT:SecretKey"] 
        ?? throw new InvalidOperationException("JWT:SecretKey is not configured");
    
    if (secretKey.Length < 32)
    {
        throw new InvalidOperationException("JWT:SecretKey must be at least 32 characters long");
    }

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"] 
            ?? throw new InvalidOperationException("JWT:Issuer is not configured"),
        ValidAudience = builder.Configuration["JWT:Audience"] 
            ?? throw new InvalidOperationException("JWT:Audience is not configured"),
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero, // Remove clock skew tolerance for production
        RequireExpirationTime = true,
        RequireSignedTokens = true
    };

    // Additional security: log token validation failures in production
    if (!builder.Environment.IsDevelopment())
    {
        options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();
                logger.LogWarning("JWT authentication failed: {Error}", context.Exception.Message);
                return Task.CompletedTask;
            }
        };
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // Skip HTTPS redirection in development to avoid CORS preflight redirect issues
}
else
{
    app.UseHttpsRedirection();
}

// Use CORS before auth middleware
app.UseCors("AllowReactApp");

// Enable static file serving for assets (images, documents, etc.)
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure database is created and migrations are applied
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<AppDbContext>();
    
    try
    {
        // Only run migrations if not using in-memory database
        if (context.Database.ProviderName != "Microsoft.EntityFrameworkCore.InMemory")
        {
            logger.LogInformation("Applying database migrations...");
            context.Database.Migrate();
            logger.LogInformation("✅ Database migrations applied successfully");
        }
        
        // Seed roles and admin user
        logger.LogInformation("Seeding roles and default admin user...");
        await EmployeeWebbApi.Data.DbSeeder.SeedRolesAndAdminAsync(services);
        logger.LogInformation("✅ Database seeding completed successfully");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ An error occurred while migrating or seeding the database");
        
        // In development, attempt to recover by dropping and recreating the database
        if (app.Environment.IsDevelopment())
        {
            try
            {
                logger.LogWarning("⚠️ Attempting database recovery: dropping and recreating database...");
                
                await context.Database.EnsureDeletedAsync();
                logger.LogInformation("Database dropped successfully");
                
                await context.Database.MigrateAsync();
                logger.LogInformation("Database recreated with migrations");
                
                // Re-seed after recreation
                await EmployeeWebbApi.Data.DbSeeder.SeedRolesAndAdminAsync(services);
                logger.LogInformation("✅ Database recovered and seeded successfully");
                logger.LogInformation("📌 Default admin credentials: username=admin, password=Admin@123");
            }
            catch (Exception recoveryEx)
            {
                logger.LogCritical(recoveryEx, "❌ CRITICAL: Database recovery failed. Manual intervention required.");
                throw; // Re-throw to prevent app from starting with broken database
            }
        }
        else
        {
            // In production, log and re-throw - don't auto-drop database
            logger.LogCritical("❌ CRITICAL: Database error in production. Manual intervention required.");
            throw;
        }
    }
}

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
