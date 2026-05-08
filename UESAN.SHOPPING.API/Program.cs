using Microsoft.EntityFrameworkCore;
using UESAN.SHOPPING.API.Controllers;
using UESAN.SHOPPING.CORE.Core.interfaces;
using UESAN.SHOPPING.CORE.infrastructure.Data;
using UESAN.SHOPPING.CORE.infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var _config = builder.Configuration;
var cnx = _config.GetConnectionString("DevConnection");
builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlServer(cnx)
);

builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
