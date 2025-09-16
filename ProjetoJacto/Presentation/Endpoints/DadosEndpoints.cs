using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using ProjetoJacto.Application.Services;

namespace ProjetoJacto.Presentation.Endpoints
{
    public static class DadosEndpoints
    {
        public static void MapDadosEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/dados", ([FromServices] DadosService service) =>
            {
                var dados = service.ObterDadosAgricolasAsync();
                return Results.Ok(dados);
            });
        }
    }

}


