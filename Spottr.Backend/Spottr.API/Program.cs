using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spottr.API.Data;
using Spottr.API.DataAccess.GroupDataAccess;
using Spottr.API.DataAccess.TrophyCaseDataAccess;
using Spottr.API.DataAccess.UserDataAccess;
using Spottr.API.DataAccess.WorkoutDataAccess;
using Spottr.API.Models;
using Spottr.API.Services;

var builder = WebApplication.CreateBuilder(args);


//ADD DataAccess
builder.Services.AddScoped<IUserReader, UserReader>();
builder.Services.AddScoped<IUserWriter, UserWriter>();
builder.Services.AddScoped<IGroupReader, GroupReader>();
builder.Services.AddScoped<IGroupWriter, GroupWriter>();
builder.Services.AddScoped<IWorkoutReader, WorkoutReader>();
builder.Services.AddScoped<IWorkoutWriter, WorkoutWriter>();
builder.Services.AddScoped<ITrophyCaseReader, TrophyCaseReader>();
builder.Services.AddScoped<ITrophyCaseWriter, TrophyCaseWriter>();

//Add Services
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IWorkoutService, WorkoutService>();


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

// --- ADD SWAGGER / OPENAPI SERVICES HERE ---
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Generates the Swagger JSON schema
// --------------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    // --- SWAGGER MIDDLEWARE ---
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Spottr API v1");
        c.RoutePrefix = string.Empty; // <-- CHANGE THIS LINE (Serves Swagger directly at http://localhost:5098)
    });
    // --------------------------
}

app.UseHttpsRedirection();

// 3. Enable CORS middleware (must be between UseHttpsRedirection and UseAuthorization)
app.UseCors("AllowVueDev");

app.UseAuthorization();

app.MapControllers();

app.Run();