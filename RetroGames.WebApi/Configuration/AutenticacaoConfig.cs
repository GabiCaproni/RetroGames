using Microsoft.AspNetCore.Authentication.Cookies;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;

namespace RetroGames.WebApi.Configuration;

public static class AutenticacaoConfig
{
    public static IServiceCollection AddAutenticacao(
        this IServiceCollection services)
    {
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(opcoes =>
            {
                opcoes.Cookie.Name = "retrogames.sessao";
                opcoes.Cookie.HttpOnly = true;
                opcoes.Cookie.SameSite = SameSiteMode.Strict;
                opcoes.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

                opcoes.ExpireTimeSpan = TimeSpan.FromHours(2);
                opcoes.SlidingExpiration = true;

                // Sem login: 401 com o envelope, em vez de redirecionar.
                opcoes.Events.OnRedirectToLogin = async contexto =>
                {
                    contexto.Response.StatusCode =
                        StatusCodes.Status401Unauthorized;

                    await contexto.Response.WriteAsJsonAsync(
                        new RetroGamesResponseApiModel
                        {
                            ResponseCode = ResponseCodes.NAO_AUTENTICADO.Code,
                            ErrorMessage = ResponseCodes.NAO_AUTENTICADO.DefaultMessage
                        });
                };

                // Logado sem o perfil exigido: 403 com o envelope.
                opcoes.Events.OnRedirectToAccessDenied = async contexto =>
                {
                    contexto.Response.StatusCode =
                        StatusCodes.Status403Forbidden;

                    await contexto.Response.WriteAsJsonAsync(
                        new RetroGamesResponseApiModel
                        {
                            ResponseCode = ResponseCodes.ACESSO_NEGADO.Code,
                            ErrorMessage = ResponseCodes.ACESSO_NEGADO.DefaultMessage
                        });
                };
            });

        services.AddAuthorization(opcoes =>
        {
            opcoes.AddPolicy(
                PoliticasAutorizacao.SomenteAdministrador,
                politica =>
                {
                    politica.RequireAuthenticatedUser();
                    politica.RequireRole("Administrador");
                });
        });

        return services;
    }
}

public static class PoliticasAutorizacao
{
    public const string SomenteAdministrador =
        nameof(SomenteAdministrador);
}