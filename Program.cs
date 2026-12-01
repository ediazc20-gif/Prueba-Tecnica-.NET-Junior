using GestionVentasApp.Data;
using GestionVentasApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));

// Cadena de conexión: "ConnectionStrings:Test" en appsettings, o la variable de
// entorno ConnectionStrings__Test (la usa docker-compose para apuntar al
// contenedor de SQL Server en vez de a LocalDB).
var connectionString = builder.Configuration.GetConnectionString("Test")
    ?? throw new InvalidOperationException("ConnectionStrings:Test no está configurada.");

builder.Services.AddDbContext<TestDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IAsesorService, AsesorService>();
builder.Services.AddScoped<IClienteService, ClienteService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gestión de Clientes y Asesores de Ventas",
        Version = "v1",
        Description = "Prueba técnica .NET Full Stack (C#): CRUD de Clientes y Asesores, y consulta jerárquica."
    });
});

// Frontend estático (wwwroot) consumiendo el mismo API: permite abrir todo el
// proyecto desde Visual Studio con F5 sin depender de otra app por separado.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// En docker-compose, SQL Server tarda unos segundos en aceptar conexiones
// después de levantar el contenedor: se reintenta la migración/seed en vez de
// que el API falle al iniciar.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TestDbContext>();
    const int maxIntentos = 10;

    for (var intento = 1; intento <= maxIntentos; intento++)
    {
        try
        {
            DbSeeder.Seed(context);
            break;
        }
        catch (Exception) when (intento < maxIntentos)
        {
            Thread.Sleep(3000);
        }
    }
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Gestión Comercial API v1");
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("Frontend");

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
