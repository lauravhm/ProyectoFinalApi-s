using API.W.Movies.DAL;
using API.W.Movies.MoviesMapper;
using API.W.Movies.Repository;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services;
using API.W.Movies.Services.IServices;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------
// 1. CONNECTION STRING + DB CONTEXT
// -----------------------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection")));

// -----------------------------------------
// 2. AUTOMAPPER
// -----------------------------------------
builder.Services.AddAutoMapper(typeof(Mappers));

// -----------------------------------------
// 3. REPOSITORIES
// -----------------------------------------
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// -----------------------------------------
// 4. SERVICES
// -----------------------------------------
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// -----------------------------------------
// 5. CONTROLLERS + SWAGGER
// -----------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// -----------------------------------------
// 6. MIDDLEWARE
// -----------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
