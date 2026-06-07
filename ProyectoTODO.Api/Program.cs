using Microsoft.EntityFrameworkCore;
using ProyectoTODO.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Registra el DbContext usando SQL Server y la cadena de conexión de appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Swagger / OpenAPI: genera la especificación y la interfaz visual.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

app.Run();
