using Microsoft.AspNetCore.Authentication.Cookies;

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
                opcoes.Cookie.Name = "RetroGames.Sessao";
                opcoes.Cookie.HttpOnly = true;
                opcoes.Cookie.SameSite = SameSiteMode.Strict;

                // Em HTTPS, o cookie é seguro.
                // Em HTTP local, permite testar a sessão.
                opcoes.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

                opcoes.ExpireTimeSpan = TimeSpan.FromHours(2);
                opcoes.SlidingExpiration = true;

                // APIs retornam 401/403 em vez de redirecionar
                // para páginas HTML.
                opcoes.Events.OnRedirectToLogin = contexto =>
                {
                    contexto.Response.StatusCode =
                        StatusCodes.Status401Unauthorized;

                    return Task.CompletedTask;
                };

                opcoes.Events.OnRedirectToAccessDenied = contexto =>
                {
                    contexto.Response.StatusCode =
                        StatusCodes.Status403Forbidden;

                    return Task.CompletedTask;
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