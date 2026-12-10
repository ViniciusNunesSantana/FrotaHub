using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FrotaHub.Application.DTOs.UsuarioDto;
public class LoginRequest
{
    
    [Required(ErrorMessage = "O campo email é obrigatorio")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo senha é obrigatorio")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Senha deve ter entre {2} a {1} caracteres")]
    public string Senha { get; set; } = string.Empty;
}
