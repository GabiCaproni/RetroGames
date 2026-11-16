using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;

namespace RetroGames.WebApi.ActionFilters;

public class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var erros = new Dictionary<string, List<string>>();

        foreach (var parametro in context.ActionDescriptor.Parameters)
        {
            var tipoValidador = typeof(IValidator<>)
                .MakeGenericType(parametro.ParameterType);

            var validador = context.HttpContext.RequestServices
                .GetService(tipoValidador) as IValidator;

            if (validador == null)
                continue;

            context.ActionArguments.TryGetValue(
                parametro.Name,
                out var valor);

            if (valor == null)
            {
                context.Result = new BadRequestObjectResult(
                    new RetroGamesResponseApiModel
                    {
                        ResponseCode = ResponseCodes.MODEL_NULL.Code,
                        ErrorMessage = ResponseCodes.MODEL_NULL.DefaultMessage
                    });

                return;
            }

            var tipoContexto = typeof(ValidationContext<>)
                .MakeGenericType(parametro.ParameterType);

            var contextoValidacao = (IValidationContext)
                Activator.CreateInstance(tipoContexto, valor)!;

            ValidationResult resultado = await validador.ValidateAsync(
                contextoValidacao,
                context.HttpContext.RequestAborted);

            foreach (var erro in resultado.Errors)
            {
                var nomeCampo = JsonNamingPolicy.CamelCase.ConvertName(
                    erro.PropertyName);

                if (!erros.ContainsKey(nomeCampo))
                    erros[nomeCampo] = new List<string>();

                erros[nomeCampo].Add(erro.ErrorMessage);
            }
        }

        if (erros.Count > 0)
        {
            context.Result = new BadRequestObjectResult(
                new RetroGamesResponseApiModel<Dictionary<string, List<string>>>
                {
                    ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
                    Data = erros,
                    ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage
                });

            return;
        }

        await next();
    }
}