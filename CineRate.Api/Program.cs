using CineRate.Application.Common.Interfaces;
using CineRate.Application.Movies.Commands.CreateMovie;
using CineRate.Application.Movies.Commands.UpdateMovie;
using CineRate.Application.Movies.Queries.GetAllMovies;
using CineRate.Application.Movies.Queries.GetMovieById;
using CineRate.Infrastructure.Persistence;
using CineRate.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using MediatR;
using CineRate.Application.Movies.Commands.DeleteMovie;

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
//Command-Handler
builder.Services.AddScoped<CreateMovieCommandHandler>();
builder.Services.AddScoped<GetMovieByIdQueryHandler>();
builder.Services.AddScoped<GetAllMoviesQueryHandler>();
builder.Services.AddScoped<UpdateMovieCommandHandler>();
builder.Services.AddScoped<DeleteMovieCommandHandler>();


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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllers();

app.Run();
