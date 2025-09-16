using ProjetoJacto.Application.DTOs;
using ProjetoJacto.Domain.Interfaces;
using ProjetoJacto.Domain.Services;
using ProjetoJacto.Infra.Repositories;

namespace ProjetoJacto.Application.Services
{
    public class DadosService : IDadosServices
    {
        private readonly IDadosRepository _repository;

        public DadosService(IDadosRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<DadosAgricolasDTO>> ObterDadosAgricolasAsync()
        {
            try
            {
                var dados = await _repository.GetAllAsync();
                var dadosDto = dados.ToDto();
                return dadosDto;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
