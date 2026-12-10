using FrotaHub.Exception;
using System.Net;
using System.Text.Json;

namespace FrotaHub.Web.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger, RequestDelegate next)
    {
        _logger = logger;
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Ocorreu um erro nao tratado na aplicacao");

            await HandleExceptionAsync(context, ex);
        } 
    }

    private static Task HandleExceptionAsync(HttpContext context, System.Exception exception) 
    {
        HttpStatusCode code = HttpStatusCode.InternalServerError;
        string message = "Ocorreu um erro interno no servidor. Tente novamente mais tarde.";

        if(exception is ArgumentException || 
            exception is ArgumentNullException || 
            exception is ArgumentOutOfRangeException)
        {
            code = HttpStatusCode.BadRequest;
            message = exception.Message;
        }
        else if(exception is KeyNotFoundException)
        {
            code = HttpStatusCode.NotFound;
            message = exception.Message;
        }
        else if(exception is ConflictException ||
                 exception is InvalidOperationException)
        {
            code = HttpStatusCode.Conflict;
            message = exception.Message;
        }
        else if(exception is UnauthorizedException)
        {
            code = HttpStatusCode.Unauthorized;
            message = exception.Message;
        }
        else if(exception is UnauthorizedAccessException)
        {
            code = HttpStatusCode.Forbidden;
            message = exception.Message;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        var responseOutput = new
        {
            StatusCode = context.Response.StatusCode,
            Message = message
        };


        string result = JsonSerializer.Serialize(responseOutput);

        return context.Response.WriteAsync(result);
    }
}
