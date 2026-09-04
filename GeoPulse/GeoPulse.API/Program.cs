using GeoPulse.API.Hubs;
using GeoPulse.API.Services;
using GeoPulse.Application;
using GeoPulse.Infrastructure;
using GeoPulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register our three backend layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Standard ASP.NET Core setup
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Allow our local test-client.html / map.html pages to connect (dev only)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowTestClient", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Teach .NET how to call our Python weather service.
// Locally this defaults to your own machine. In production (Render), set
// WEATHER_SERVICE_URL to your deployed weather service's URL.
var weatherServiceUrl = Environment.GetEnvironmentVariable("WEATHER_SERVICE_URL")
    ?? "http://127.0.0.1:8001";

builder.Services.AddHttpClient<WeatherServiceClient>(client =>
{
    client.BaseAddress = new Uri(weatherServiceUrl);
});

// Turn on the background worker that checks real weather against real rules
builder.Services.AddHostedService<AlertCheckerService>();

var app = builder.Build();

// Create the database tables automatically on first run, if they don't
// exist yet. This means a fresh Render Postgres database works immediately
// with no manual migration step. (Once the schema stabilizes, switch to
// proper EF migrations for safer, versioned schema changes.)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}

// Only show detailed API docs (Swagger) while developing locally
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowTestClient");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHub<AlertsHub>("/hubs/alerts");

app.Run();