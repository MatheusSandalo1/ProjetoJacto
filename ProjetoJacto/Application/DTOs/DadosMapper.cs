using ProjetoJacto.Domain.Entites;

namespace ProjetoJacto.Application.DTOs
{
    public static class DadosMapper
    {
        public static DadosAgricolasDTO ToDto(this DadosAgricolas Dado)
        {
            return new DadosAgricolasDTO(Dado.Estado, Dado.Produto, Dado.Quantidade);
        }
        public static IEnumerable<DadosAgricolasDTO> ToDto(this IEnumerable<DadosAgricolas> Dados)
        {
            return Dados.Select(Dados => Dados.ToDto());
        }
    }

}
