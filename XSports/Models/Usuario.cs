namespace XSports.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }  // ✔ chave primária 
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
    }
}