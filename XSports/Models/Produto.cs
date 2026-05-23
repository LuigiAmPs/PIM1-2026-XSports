namespace XSports.Models
{
    public class Produto
    {
        public int IdProduto { get; set; }

        public string Nome { get; set; } = null!;
        public string Marca { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public string Imagem { get; set; } = null!;
        public int Quantidade { get; set; }
        public string? Tamanho { get; set; }
        public string? Cor { get; set; }
    }
}