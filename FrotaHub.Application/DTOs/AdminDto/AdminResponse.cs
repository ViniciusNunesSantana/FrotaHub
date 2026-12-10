using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FrotaHub.Application.DTOs.AdminDto;
public class AdminResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
