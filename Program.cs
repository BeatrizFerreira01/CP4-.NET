using Microsoft.OpenApi.Models;
using GeoMasterApi.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Controllers + ajustes de JSON
builder.Services.AddControllers()
    .AddJsonOptions(_ => { /* manter defaults do System.Text.Json */ });

// Swagger (um único bloco, com XML comments e descrição)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GeoMaster API",
        Version = "v1",
        Description = "API para cálculos geométricos 2D/3D e validações."
    });

    var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var path = Path.Combine(AppContext.BaseDirectory, xml);
    if (File.Exists(path))
        opt.IncludeXmlComments(path, includeControllerXmlComments: true);
});

// DI do serviço
builder.Services.AddSingleton<ICalculadoraService, CalculadoraService>();

var app = builder.Build();

// Swagger UI sempre ligado
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GeoMaster API v1");
    c.RoutePrefix = "swagger"; // acessa em /swagger
});

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
