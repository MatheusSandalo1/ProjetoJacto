using ProjetoJacto.Domain.Entites;

namespace ProjetoJacto.Domain.Interfaces
{
    public interface IDadosRepository
    {
        Task<IEnumerable<DadosAgricolas>> GetAllAsync();
    }
}
