namespace FrotaHub.Domain.Models;
public abstract class Usuario
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Senha { get; private set; } = string.Empty;

    public Usuario()
    {
    }

    public Usuario(string nome, string email, string senha)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome invalido", nameof(nome));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email invalida", nameof(email));

        if (string.IsNullOrWhiteSpace(senha))
            throw new ArgumentException("Senha invalido", nameof(senha));


        Nome = nome;
        Email = email;
        HashSenha(senha);
    }


    public void HashSenha(string senha)
    {
        Senha = BCrypt.Net.BCrypt.HashPassword(senha);
    }

    public bool VerificarSenha(string senha)
    {
        return BCrypt.Net.BCrypt.Verify(senha, Senha);
    }

    public void AtualizarUsuario(string? nome, string? email, string? senha)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome invalido", nameof(nome));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email invalida", nameof(email));

        if (string.IsNullOrWhiteSpace(senha))
            throw new ArgumentException("Senha invalido", nameof(senha));


        Nome = nome;
        Email = email;
        HashSenha(senha);
    }
}
