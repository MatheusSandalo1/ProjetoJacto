using ProjetoJacto.Application.Services;
using ProjetoJacto.Domain.Interfaces;
using ProjetoJacto.Infra.Repositories;
using ProjetoJacto.Infra.Data;
using ProjetoJacto.Presentation.Endpoints;
using ProjetoJacto.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<MockDataProvider>();

builder.Services.AddScoped<IDadosRepository, DadosRepository>();

builder.Services.AddScoped<IDadosServices, DadosService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Usar CORS ANTES do UseHttpsRedirection
app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapDadosEndpoints();

app.Run();
