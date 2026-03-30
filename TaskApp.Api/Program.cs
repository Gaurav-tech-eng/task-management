using Microsoft.EntityFrameworkCore;
using TaskApp.Api.Data;
using TaskApp.Api.Repositories;
using TaskApp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Support both Web API Controllers and MVC Views
builder.Services.AddControllersWithViews();

// Setup Entity Framework Core In-Memory Database
builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseInMemoryDatabase("TasksDb"));

// Dependency Injection layer
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

// CORS policy for Angular Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Swagger/OpenAPI configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Use appropriate exception pages in development if needed
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Commented out to simplify local development if certs drop, but normally enabled

app.UseRouting();

// Enable CORS between routing and authorization
app.UseCors("AllowAngularApp");

app.UseAuthorization();

// Map both Attribute routed API controllers AND convention based MVC controllers
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=MvcTasks}/{action=Index}/{id?}");

app.Run();
