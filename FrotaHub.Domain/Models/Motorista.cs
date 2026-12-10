using FrotaHub.Domain.Models.Enums;

namespace FrotaHub.Domain.Models;
public class Motorista : Usuario
{
    public string NumeroCnh { get; private set; } = string.Empty;
    public StatusMotorista StatusMotorista { get; private set; }
    public ICollection<Viagem> Viagens { get; private set; } = new List<Viagem>();

    public Motorista()
    {
    }

    public Motorista(string nome, string email, string senha, string numeroCnh, StatusMotorista statusMotorista) : base(nome, email, senha)
    {
        
        if (string.IsNullOrWhiteSpace(numeroCnh))
            throw new ArgumentException("Cnh invalida", nameof(numeroCnh));

        if (!Enum.IsDefined(typeof(StatusMotorista), statusMotorista))
            throw new ArgumentOutOfRangeException(nameof(statusMotorista), "Status do motorista invalido");

        NumeroCnh = numeroCnh;
        StatusMotorista = statusMotorista;
    }

    public void AtualizarCnh(string numeroCnh)
    {
       
        if (string.IsNullOrWhiteSpace(numeroCnh))
            throw new ArgumentException("Nome invalido", nameof(numeroCnh));

        NumeroCnh = numeroCnh;
    }

    public void AlterarStatus(StatusMotorista statusMotorista)
    {
        if (!Enum.IsDefined(typeof(StatusMotorista), statusMotorista))
            throw new ArgumentException("Status do motorista invalido", nameof(statusMotorista));

        StatusMotorista = statusMotorista;
    }
}
