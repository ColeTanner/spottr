using Microsoft.EntityFrameworkCore;
// using Spottr.Api.Data; // Adjust this namespace to match where your DbContext is located

var builder = WebApplication.CreateBuilder(args);

// 1. Add PostgreSQL DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Add CORS policy for Vue frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Default Vite dev server port
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 3. Enable CORS middleware (must be between UseHttpsRedirection and UseAuthorization)
app.UseCors("AllowVueDev");

app.UseAuthorization();

app.MapControllers();

app.Run();