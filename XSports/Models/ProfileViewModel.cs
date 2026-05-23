using System.ComponentModel.DataAnnotations;

namespace XSports.Models
{
    public class ProfileViewModel
    {
        public int IdUsuario { get; set; }

        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        public string NovaSenha { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("NovaSenha", ErrorMessage = "A senha de confirmação não confere.")]
        public string ConfirmarSenha { get; set; } = string.Empty;
    }
}
