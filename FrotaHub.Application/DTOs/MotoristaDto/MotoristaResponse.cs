using FrotaHub.Domain.Models.Enums;

namespace FrotaHub.Application.DTOs.MotoristaDto;
public class MotoristaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NumeroCnh { get; set; } = string.Empty;
    public StatusMotorista StatusMotorista { get; set; }
}
