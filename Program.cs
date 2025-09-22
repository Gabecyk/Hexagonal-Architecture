using AdaptersPorts.Api.Core.Domain.Ports.Driven;
using AdaptersPorts.Api.Core.Domain.Ports.Driving;
using AdaptersPorts.Api.Core.Application;
using AdaptersPorts.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração padrão da API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==============================================================================
//           INJEÇÃO DE DEPENDÊNCIA: CONECTANDO PORTAS E ADAPTADORES
// ==============================================================================

// Registro do DbContext com MySQL (ajuste a connection string no appsettings.json)
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 36)) // ajuste a versão conforme seu MySQL
    )
);

// 1. Registra o Adaptador Secundário (Driven):
builder.Services.AddScoped<IProductRepository, MySqlProductRepository>();

// 2. Registra os Casos de Uso (Implementações das Portas Primárias):
builder.Services.AddScoped<ICreateProductUseCase, CreateProductUseCase>();
builder.Services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();

// ==============================================================================

var app = builder.Build();

// Configure o pipeline de requisições HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
