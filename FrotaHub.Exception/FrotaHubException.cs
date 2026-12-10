namespace FrotaHub.Exception;
public abstract class FrotaHubException : System.Exception
{
    protected FrotaHubException(string message) : base(message)
    {
    }
}
