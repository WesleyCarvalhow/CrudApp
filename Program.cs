using Microsoft.EntityFrameworkCore;
using CrudAppApi.Data;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== CONFIGURAÇÃO DO BANCO DE DADOS =====
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=produtos.db";

builder.Services.AddDbContext<AplicacaoContext>(options =>
    options.UseSqlite(connectionString));

// ===== SERVIÇOS =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API de Produtos",
        Version = "v1",
        Description = "Exemplo simples de CRUD com ASP.NET e Entity Framework Core"
    });
});

var app = builder.Build();

// ===== PIPELINE =====
if (app.Environment.IsDevelopment())
{  app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Produtos v1");
        c.RoutePrefix = string.Empty; // abre o Swagger direto na raiz
    });
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

  
