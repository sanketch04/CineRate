using CineRate.Application.Common.Interfaces;
using CineRate.Application.Movies.Commands.CreateMovie;
using CineRate.Application.Movies.Commands.DeleteMovie;
using CineRate.Application.Movies.Commands.UpdateMovie;
using CineRate.Application.Movies.Queries.GetAllMovies;
using CineRate.Application.Movies.Queries.GetMovieById;
using CineRate.Infrastructure.Configuration;
using CineRate.Infrastructure.Persistence;
using CineRate.Infrastructure.Repositories;
using CineRate.Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region Dependency Injection

builder.Services.AddDbContext<CineRateDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMovieRepository, MovieRepository>();

#region MediatR

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(DeleteCommand).Assembly);
});

#endregion
//TMDB service
builder.Services.Configure<TmdbOptions>(
    builder.Configuration.GetSection(
        TmdbOptions.SectionName));

builder.Services.AddHttpClient<
    ITmdbMovieService,
    TmdbMovieService>();


#region Poster Storage

builder.Services.AddScoped<IPosterStorageService>(serviceProvider =>
{
    var environment = serviceProvider
        .GetRequiredService<IWebHostEnvironment>();

    var posterFolderPath = Path.Combine(
        environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
        "uploads",
        "posters");

    return new PosterStorageService(posterFolderPath);
});

#endregion

#endregion

#region CORS Configuration

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

#endregion

#region CORS Configuration

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

<<<<<<< Updated upstream
<<<<<<< Updated upstream
=======
=======
>>>>>>> Stashed changes

// CORS
app.UseCors("AllowAngular");

app.UseAuthentication();
>>>>>>> Stashed changes
app.UseAuthorization();

app.UseStaticFiles();

app.MapControllers();

app.Run();
