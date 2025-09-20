using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using ProjetoJacto.Application.Services;
using ProjetoJacto.Domain.Services;

namespace ProjetoJacto.Presentation.Endpoints
{
    public static class DadosEndpoints
    {
        public static void  MapDadosEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/dados", async ([FromServices] IDadosServices service) =>
            {
                try
                {
                    Console.WriteLine("Endpoint /dados chamado");
                    var dados = await service.ObterDadosAgricolasAsync();
                    Console.WriteLine($"Retornando {dados.Count()} registros");
                    return Results.Ok(dados);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro no endpoint /dados: {ex.Message}");
                    return Results.Problem($"Erro interno: {ex.Message}");
                }
            });
        }   
    }

}


