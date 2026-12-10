namespace FrotaHub.Domain.Models;
public class Admin : Usuario
{
    public Admin()
    {   
    }


    public Admin(string nome, string email, string senha) : base(nome, email, senha)
    {
    }
}
