using TaskManagement.Application;
using TaskManagement.Application.Models;
using TaskManagement.Application.Services;
using TaskManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

builder.Services
    .AddApplication()
    .AddInfrastructure();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.UseHttpsRedirection();

// Task Management API Endpoints
var tasksGroup = app.MapGroup("/api/tasks");

tasksGroup.MapGet("/", async (ITaskItemService service) =>
{
    var tasks = await service.GetAllAsync();
    
    return Results.Ok(tasks);
})
.WithName("GetAllTasks")
.WithOpenApi();

tasksGroup.MapPost("/", async (TaskItemCreateModel model, ITaskItemService service) =>
{
    var id = await service.CreateAsync(model);

    return Results.Created();
})
.WithName("CreateTask")
.WithOpenApi();

tasksGroup.MapPatch("/{id}/toggle", async (Guid id, ITaskItemService service) =>
{
    try
    {
        await service.ToggleStatusAsync(id);

        return Results.Ok();
    }
    catch (InvalidOperationException)
    {
        return Results.NotFound(new { message = $"Task with ID {id} not found." });
    }
})
.WithName("ToggleTaskStatus")
.WithOpenApi();

app.Run();
