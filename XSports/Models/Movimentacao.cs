using System.ComponentModel.DataAnnotations.Schema;

namespace XSports.Models
{
    public class Movimentacao
    {
        public int IdMovimentacao { get; set; } // ✔ chave primária

        public int IdProduto { get; set; }

        [ForeignKey(nameof(IdProduto))]
        public Produto? Produto { get; set; }

        public string Tipo { get; set; } = null!;
        public int Quantidade { get; set; }
        public DateTime DataMovimentacao { get; set; }
    }
}