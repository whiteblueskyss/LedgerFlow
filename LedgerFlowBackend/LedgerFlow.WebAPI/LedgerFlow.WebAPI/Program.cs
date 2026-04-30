using Microsoft.EntityFrameworkCore;
using LedgerFlow.Infrastructure.DataContext;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers();

// 1. Register Swagger Generator
builder.Services.AddEndpointsApiExplorer(); // Required for Swagger to find endpoints
builder.Services.AddSwaggerGen();           // Adds Swagger generation services

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // 2. Enable Swagger UI in Development
    // swagger here: https://localhost:7255/swagger/index.html
    app.UseSwagger();
    app.UseSwaggerUI(); // This provides the interactive UI at /swagger
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();