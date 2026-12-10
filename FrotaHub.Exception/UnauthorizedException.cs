namespace FrotaHub.Exception;
public class UnauthorizedException : FrotaHubException
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
