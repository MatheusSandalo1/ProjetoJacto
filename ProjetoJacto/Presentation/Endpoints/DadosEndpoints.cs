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
                var dados = await service.ObterDadosAgricolasAsync();
                return Results.Ok(dados);
            });
        }
    }

}


