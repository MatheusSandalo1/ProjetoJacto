using ProjetoJacto.Domain.Entites;
using ProjetoJacto.Domain.Interfaces;
using ProjetoJacto.Infra.Data;

namespace ProjetoJacto.Infra.Repositories
{
    public class DadosRepository : IDadosRepository
    {
        private readonly MockDataProvider _provider;

        public DadosRepository(MockDataProvider provider)
        {
            _provider = provider;
        }

        public Task<IEnumerable<DadosAgricolas>> GetAllAsync()
        {
            try
            {
                return _provider.ObterDadosAsync();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
