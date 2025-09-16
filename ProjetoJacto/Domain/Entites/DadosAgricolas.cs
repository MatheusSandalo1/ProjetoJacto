namespace ProjetoJacto.Domain.Entites
{
    public class DadosAgricolas
    {
        public string Estado { get; set; }
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public DadosAgricolas(string estado, string produto, int quantidade)
        {
            Estado = estado;
            Produto = produto;
            Quantidade = quantidade;
        }

    }
}
