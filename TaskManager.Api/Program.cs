using TaskManager.Api.Repositories;
using TaskManager.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
builder.Services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();
builder.Services.AddSingleton<IHolidayService, DefaultHolidayService>();
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/tasks/{id:int}", (int id, HttpContext context, TaskService service) =>
{
    if (!SimpleAuth.IsAuthorized(context)) return Results.Unauthorized();
    var task = service.GetById(id);
    return task is null ? Results.NotFound() : Results.Ok(task);
});

app.MapPost("/api/tasks", (CreateTaskRequest request, HttpContext context, TaskService service) =>
{
    if (!SimpleAuth.IsAuthorized(context)) return Results.Unauthorized();
    try
    {
        var result = service.CreateTask(request);
        return Results.Created($"/api/tasks/{result.Task.Id}", result);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
    catch (KeyNotFoundException exception)
    {
        return Results.NotFound(new { error = exception.Message });
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new { error = exception.Message });
    }
});

app.MapDelete("/api/tasks/{id:int}", (int id, HttpContext context, TaskService service) =>
{
    if (!SimpleAuth.IsAuthorized(context)) return Results.Unauthorized();
    if (!SimpleAuth.IsAuthorized(context, SimpleAuth.AdminRole)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (service.GetById(id) is null) return Results.NotFound();
    service.Delete(id);
    return Results.NoContent();
});

app.Run();

static class SimpleAuth
{
    public const string AdminRole = "Admin";
    private const string BearerPrefix = "Bearer ";
    private const string AdminToken = "valid-admin-token";
    private const string UserToken = "valid-user-token";

    public static bool IsAuthorized(HttpContext context, string? requiredRole = null)
    {
        var authorizationHeader = context.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authorizationHeader) || !authorizationHeader.StartsWith(BearerPrefix))
            return false;

        var token = authorizationHeader[BearerPrefix.Length..].Trim();
        if (requiredRole == AdminRole)
            return token == AdminToken;

        return token is AdminToken or UserToken;
    }
}

public partial class Program { }
