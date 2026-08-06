using MarathonTracker.API.Data;
using MarathonTracker.API.Hubs;
using MarathonTracker.API.Services;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Configurar controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar EF Core PostgreSQL
var pgConnection = builder.Configuration.GetConnectionString("PostgreSQL");
builder.Services.AddDbContext<MarathonDbContext>(options =>
    options.UseNpgsql(pgConnection));

// Configurar Redis StackExchange
var redisConnection = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnection));
builder.Services.AddSingleton<RedisService>();

// Configurar SignalR / WebSockets
builder.Services.AddSignalR();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .SetIsOriginAllowed(_ => true)
              .AllowCredentials();
    });
});

var app = builder.Build();

// Asegurar creación automática de base de datos PostgreSQL
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MarathonDbContext>();
    try
    {
        db.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "No se pudo conectar inmediatamente a PostgreSQL al arrancar.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.MapHub<TrackingHub>("/hubs/tracking");

Console.WriteLine("🏃 MarathonTracker Pro ASP.NET Core API iniciada en: http://localhost:5000");

app.Run("http://localhost:5000");
