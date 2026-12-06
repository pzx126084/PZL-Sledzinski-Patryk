using DemoApp.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<ITaskService, TaskService>();
var app = builder.Build();
app.MapControllers();
app.MapGet("/api/minimal/tasks", (string? status, ITaskService service) => Results.Ok(service.GetAll(status)));
app.MapGet("/api/minimal/tasks/{id}", (int id, ITaskService service) => service.GetById(id) is { } task ? Results.Ok(task) : Results.NotFound());
app.Run();
