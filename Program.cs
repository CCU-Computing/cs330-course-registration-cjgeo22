using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using cs330_proj1; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container so the app knows they exist
builder.Services.AddControllers();

// Register your Database Repository and Service layer (Dependency Injection)
builder.Services.AddScoped<ICourseRepository, MySQLCourseRepository>();
builder.Services.AddScoped<CourseServices>();

var app = builder.Build();

// Configure the HTTP request pipeline
app.MapControllers(); // Tells the app to look for your CoreGoalsController

// Starts the web server listening on port 5001 (as your assignment requests)
app.Run("http://localhost:5001");