using ProjetoJacto.Application.DTOs;

namespace ProjetoJacto.Domain.Services
{
    public interface IDadosServices
    {
        Task<IEnumerable<DadosAgricolasDTO>> ObterDadosAgricolasAsync();
    }
}
