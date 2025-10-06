using HR.BLJ.Application;
using HR.BLJ.Infrastructure;
//using HR.Shared;
using HR.BLJ.API.Configuration;
using Shared.Messaging.Extensions;
using HR.BLJ.API.Models;
using HR.BLJ.API.Services;
using HR.BLJ.API.Middleware;

using HR.BLJ.API;
using Microsoft.AspNetCore.Mvc;
using HR.BLJ.Infrastructure.Interfaces;
using Serilog.Events;
using Serilog;


var builder = WebApplication.CreateBuilder(args);
// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()

    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Hour)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .Select(x => new
            {
                Field = x.Key,
                Errors = x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
            }).ToArray();

        var response = new
        {
            Message = "Validation failed. Please correct the input and try again.",
            Errors = errors
        };

        return new BadRequestObjectResult(response);
    };
});


builder.Services.Configure<JwtDto>(builder.Configuration.GetSection("JwtSettings"));
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<IAppEnvironment, AppEnvironment>();
// Add services to the container.
builder.Services.Configure<KeycloakSettings>(builder.Configuration.GetSection("KeyCloak"));

builder.Services.AddHttpClient<KeyCloakService>();
var baseUrl = builder.Configuration["ApiSettings:PdpApiBaseUrl"];



//builder.Services.AddSharedApplication();

// Register the default implementation (used by regular EmployeesController)
builder.Services.AddInfrastructure(builder.Configuration);

// Register the Entity Framework implementation
builder.Services.AddEntityFrameworkInfrastructure(builder.Configuration);

builder.Services.AddHttpContextAccessor(); // Required to access HttpContext

// Add application services
builder.Services.AddApplication();

builder.Services.AddAuthorization();


// Add RabbitMQ message bus
builder.Services.AddRabbitMQMessageBus(
    builder.Configuration["RabbitMQ:HostName"] ?? "rabbitmq",
    builder.Configuration["RabbitMQ:UserName"] ?? "guest",
    builder.Configuration["RabbitMQ:Password"] ?? "guest");

// Add Temporal services
builder.Services.AddTemporalServices(builder.Configuration);

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "HR API", Version = "v1" });
    
    // Set the comments path for the Swagger JSON and UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
    
    // Ensure all controllers are discovered
    c.EnableAnnotations();
});

builder.Environment.WebRootPath ??= Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
if (!Directory.Exists(builder.Environment.WebRootPath))
{
    Directory.CreateDirectory(builder.Environment.WebRootPath);
}
// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();



// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HR API v1");
    });
//}
app.UseStaticFiles();
app.UseHttpsRedirection();

app.UseCors("AllowAll");


app.UseMiddleware<JwtMiddleware>();


app.UseAuthorization();


app.MapControllers();

app.Run();
