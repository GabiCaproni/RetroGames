using Microsoft.AspNetCore.Diagnostics;
using RetroGames.Services.Business;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;

namespace RetroGames.WebApi.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int codigo;
        string mensagem;
        int status;

        if (exception is BusinessRuleException erroNegocio)
        {
            codigo = erroNegocio.Erro.Code;
            mensagem = erroNegocio.Message;
            status = (int)erroNegocio.Erro.Status;
        }
        else
        {
            _logger.LogError(
                exception,
                "Ocorreu um erro inesperado.");

            codigo = ResponseCodes.ERRO;
            mensagem = "Ocorreu um erro inesperado.";
            status = StatusCodes.Status500InternalServerError;
        }

        httpContext.Response.StatusCode = status;

        var resposta = new RetroGamesResponseApiModel<object>
        {
            ResponseCode = codigo,
            ErrorMessage = mensagem
        };

        await httpContext.Response.WriteAsJsonAsync(
            resposta,
            cancellationToken);

        return true;
    }
}