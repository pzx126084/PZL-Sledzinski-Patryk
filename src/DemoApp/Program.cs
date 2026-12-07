using System.Diagnostics;
using System.Text;
using DemoApp.Integrations.Holidays;
using DemoApp.Middleware;
using DemoApp.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddUserSecrets<Program>(optional: true);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddSingleton<ITaskService, TaskService>();

var useMock = builder.Configuration.GetValue<bool>("ExternalServices:HolidayApi:UseMock");
if (useMock)
{
    builder.Services.AddScoped<IHolidayApiClient, MockHolidayApiClient>();
}
else
{
    var holidayBaseUrl = builder.Configuration["ExternalServices:HolidayApi:BaseUrl"] ?? "https://date.nager.at/";
    var timeoutSeconds = builder.Configuration.GetValue<int>("ExternalServices:HolidayApi:TimeoutSeconds", 5);
    var apiKey = builder.Configuration["ExternalServices:HolidayApi:ApiKey"];

    builder.Services.AddHttpClient<IHolidayApiClient, HolidayApiClient>(client =>
    {
        client.BaseAddress = new Uri(holidayBaseUrl);
        client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }
    });
}

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskFlow API",
        Version = "v1",
        Description = "API do zarządzania zadaniami z uwierzytelnianiem JWT i obsługą błędów Problem Details"
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Wklej sam token JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Brak Jwt:Key");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("VerifiedEmployeePolicy", policy =>
        policy.RequireClaim("Department", "IT"));
});

var app = builder.Build();

app.UseExceptionHandler();

app.Use(async (context, next) =>
{
    var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
    context.Response.Headers.Append("X-Trace-Id", traceId);
    await next();
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/api/minimal/tasks", (string? status, ITaskService service) => Results.Ok(service.GetAll(status))).AllowAnonymous();
app.MapGet("/api/minimal/tasks/{id}", (int id, ITaskService service) => Results.Ok(service.GetById(id))).RequireAuthorization();
app.Run();
