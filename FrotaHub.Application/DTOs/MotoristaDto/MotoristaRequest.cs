using FrotaHub.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FrotaHub.Application.DTOs.MotoristaDto;
public class MotoristaRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo nome é obrigatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Nome deve ter entre {2} a {1} caracteres")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo email é obrigatorio")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo senha é obrigatorio")]
    [StringLength(100, MinimumLength =8, ErrorMessage ="Senha deve ter entre {2} a {1} caracteres")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo numero da cnh é obrigatorio")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "A cnh deve ter 11 caracteres")]
    public string NumeroCnh { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo status do motorista é obrigatorio")]
    public StatusMotorista StatusMotorista { get; set; }
}
