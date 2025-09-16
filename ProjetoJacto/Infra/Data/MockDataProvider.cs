using ProjetoJacto.Application.DTOs;
using ProjetoJacto.Domain.Entites;

namespace ProjetoJacto.Infra.Data
{
    public class MockDataProvider
    {
        public static readonly List<DadosAgricolas> _list = new()
        {
            new DadosAgricolas("SP", "Açúcar", 900),
            new DadosAgricolas("SP", "Soja", 1200),
            new DadosAgricolas("SP", "Milho", 1500),
            new DadosAgricolas("SP", "Café", 800),
            new DadosAgricolas("PR", "Soja", 2000),
            new DadosAgricolas("PR", "Milho", 1800),
            new DadosAgricolas("PR", "Trigo", 950),
            new DadosAgricolas("RS", "Arroz", 1700),
            new DadosAgricolas("RS", "Soja", 2200),
            new DadosAgricolas("RS", "Milho", 1450),
            new DadosAgricolas("MT", "Soja", 3000),
            new DadosAgricolas("MT", "Milho", 2800),
            new DadosAgricolas("MT", "Algodão", 1100),
            new DadosAgricolas("GO", "Soja", 2500),
            new DadosAgricolas("GO", "Milho", 2100),
            new DadosAgricolas("GO", "Feijão", 750),
            new DadosAgricolas("MG", "Café", 2700),
            new DadosAgricolas("MG", "Leite", 1600),
            new DadosAgricolas("BA", "Cacau", 1300),
            new DadosAgricolas("BA", "Algodão", 1200),
        };
        public async Task<IEnumerable<DadosAgricolas>> ObterDadosAsync()
        {
            await Task.Delay(100);

            return _list.AsReadOnly();
        }

        

    }
}
