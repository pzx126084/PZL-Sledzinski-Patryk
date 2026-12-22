using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManager.Api.Data;
using TaskManager.Api.Repositories;
using TaskManager.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Missing Jwt:Key");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "TaskFlow.Api";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "TaskFlow.Client";

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();
builder.Services.AddScoped<IProjectRepository, EfProjectRepository>();
builder.Services.AddHttpClient<IHolidayService, NagerHolidayService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddScoped<TaskService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(exception, "Obsłużono nieobsłużony wyjątek w {Path}", context.Request.Path);

        var (status, title) = exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "Nieprawidłowe dane wejściowe"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Nie znaleziono zasobu"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Konflikt stanu zasobu"),
            _ => (StatusCodes.Status500InternalServerError, "Wewnętrzny błąd serwera")
        };

        await Results.Problem(title: title, detail: exception?.Message, statusCode: status).ExecuteAsync(context);
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsSqlite())
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();
}

app.MapPost("/api/auth/token", (TokenRequest req) =>
{
    var role = req.Username.Equals("admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User";
    var claims = new[]
    {
        new Claim(ClaimTypes.Name, req.Username),
        new Claim(ClaimTypes.Role, role)
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(jwtIssuer, jwtAudience, claims, expires: DateTime.UtcNow.AddHours(2), signingCredentials: creds);

    return Results.Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), role });
});

app.MapGet("/api/tasks/{id:int}", (int id, TaskService service, ILogger<Program> logger) =>
{
    logger.LogInformation("Pobieranie zadania o ID {TaskId}", id);
    var task = service.GetById(id);
    return task is null ? Results.NotFound() : Results.Ok(task);
}).RequireAuthorization();

app.MapPost("/api/tasks", (CreateTaskRequest request, TaskService service, ILogger<Program> logger) =>
{
    logger.LogInformation("Tworzenie zadania {Title} w projekcie {ProjectId}", request.Title, request.ProjectId);
    var result = service.CreateTask(request);
    return Results.Created($"/api/tasks/{result.Task.Id}", result);
}).RequireAuthorization();

app.MapDelete("/api/tasks/{id:int}", (int id, TaskService service, ILogger<Program> logger) =>
{
    if (service.GetById(id) is null) return Results.NotFound();
    logger.LogInformation("Usuwanie zadania o ID {TaskId}", id);
    service.Delete(id);
    return Results.NoContent();
}).RequireAuthorization("AdminOnly");

app.Run();

public record TokenRequest(string Username);
public partial class Program { }
