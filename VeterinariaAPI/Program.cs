using VeterinariaAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("React",
    x => x.AllowAnyHeader()
          .AllowAnyMethod()
          .AllowAnyOrigin());
});

builder.Services.AddDbContext<AppDbContext>(
options => options.UseSqlServer(
builder.Configuration.GetConnectionString("Conexion")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("React");

app.UseAuthorization();

app.MapControllers();

app.Run();
