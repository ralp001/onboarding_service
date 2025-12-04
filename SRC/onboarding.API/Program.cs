using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Behaviours;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;
using Onboarding.Infrastructure.Data;
using Onboarding.Infrastructure.Repositories;
using Onboarding.Infrastructure.Services;
using System.Reflection;
using System.Text;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Infrastructure Services (Database/Repositories) ---

// Configure DbContext with SQL Server (Read connection string from appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<OnboardingDbContext>(options =>
    options.UseSqlServer(connectionString, b =>
        b.MigrationsAssembly(typeof(OnboardingDbContext).Assembly.FullName)));

// Register concrete repository implementations with their interfaces
builder.Services.AddScoped<IAdmissionApplicationRepository, AdmissionApplicationRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IDocumentStorageService, MinIODocumentStorageService>();
builder.Services.AddScoped<IVideoConferenceService, DailyCoVideoConferenceService>();
builder.Services.AddScoped<IParentRepository, ParentRepository>();
builder.Services.AddScoped<IStaffRepository, StaffRepository>();
builder.Services.AddScoped<IUserAccountRepository, UserAccountRepository>();
// Inside Program.cs, after adding MediatR:
// Add FluentValidation setup
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly()); // Finds all validators
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>)); // Registers the interceptor

// Register Identity Service
builder.Services.AddScoped<IIdentityService, IdentityService>();
// Add more external services here (e.g., MinIO/DocumentStorageService)

// --- 2. Application Services (CQRS/MediatR) ---

// Register MediatR and automatically discover handlers in the Application assembly
// We use the typeof() of any class inside the Application project to specify the assembly.
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetAssembly(typeof(IAdmissionApplicationRepository))!));


// --- 3. API Services ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- 1. Infrastructure Services ---
// ... existing registrations ...

// Register Auth Service
builder.Services.AddScoped<IAuthService, AuthService>();

// --- 2. Configure JWT Authentication ---
var secretKey = builder.Configuration["JwtSettings:SecretKey"] ?? "VERY_LONG_AND_SECURE_SECRET_KEY";
var key = Encoding.ASCII.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false; // Set to true in production
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false, // Set to true if you want to validate the issuer URL
        ValidateAudience = false, // Set to true if you want to validate the audience
        ClockSkew = TimeSpan.Zero // Crucial: means token expires exactly at expiration time
    };
});

// Add Authorization policies
builder.Services.AddAuthorization(options =>
{
    // Example: Only Staff can access the VerifyDocument endpoint
    options.AddPolicy("RequireStaffRole", policy => policy.RequireRole(UserRole.Staff.ToString()));
    // Example: Only Parents can submit applications
    options.AddPolicy("RequireParentRole", policy => policy.RequireRole(UserRole.Parent.ToString()));
});

// IMPORTANT: Add the Authentication middleware

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();

app.Run();