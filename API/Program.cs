using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddHealthChecks();
var app = builder.Build();
app.MapHealthChecks("/health");
// Configure the HTTP request pipeline.

app.MapControllers();

app.Run();
