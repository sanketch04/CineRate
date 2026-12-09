
using System.Security.Claims;
using System.Text;

using CineRate.Application.Common.Interfaces;
using CineRate.Application.Movies.Commands.DeleteMovie;

using CineRate.Infrastructure.Configuration;
using CineRate.Infrastructure.Persistence;
using CineRate.Infrastructure.Repositories;
using CineRate.Infrastructure.Services;

using MediatR;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

#region Service Configuration

#region Controllers & Antiforgery

builder.Services.AddControllersWithViews(options =>
{
    // Validate CSRF tokens for unsafe HTTP methods.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Configure antiforgery cookie.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";

    options.Cookie.Name = "CineRate.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Path = "/";
});

#endregion

#region API Documentation

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("CsrfToken", new OpenApiSecurityScheme
    {
        Name = "X-CSRF-TOKEN",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Antiforgery request token obtained from GET /api/Auth/csrf."
    });
});

#endregion

#endregion

#region Dependency Injection

#region Database & Repositories

builder.Services.AddDbContext<CineRateDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IMovieReviewRepository, MovieReviewRepository>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

#endregion

#region MediatR

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<DeleteCommand>();
});

#endregion

#region External Services (TMDB)

builder.Services.Configure<TmdbOptions>(
    builder.Configuration.GetSection(TmdbOptions.SectionName));

builder.Services.AddHttpClient<ITmdbMovieService, TmdbMovieService>();

#endregion

#region Caching (Redis)

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
    options.InstanceName = "CineRate:";
});

builder.Services.AddScoped<ICacheService, RedisCacheService>();

#endregion

#region Poster Storage

builder.Services.AddScoped<IPosterStorageService>(serviceProvider =>
{
    var environment = serviceProvider
        .GetRequiredService<IWebHostEnvironment>();

    var posterFolderPath = Path.Combine(
        environment.WebRootPath ?? Path.Combine(
            environment.ContentRootPath,
            "wwwroot"),
        "uploads",
        "posters");

    return new PosterStorageService(posterFolderPath);
});

#endregion

#region Authentication Services

builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();

#endregion

#endregion

#region JWT Configuration

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

var jwtSettings = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException(
        "JWT configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
    Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must contain at least 32 bytes.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),

        RoleClaimType = ClaimTypes.Role,

        ClockSkew = TimeSpan.FromSeconds(30)
    };

    // Read JWT from the HttpOnly access-token cookie.
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["accessToken"];

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

#endregion

#region CORS Configuration

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

#endregion

var app = builder.Build();

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAngular");

app.UseAuthentication();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllers();

app.Run();

#endregion
