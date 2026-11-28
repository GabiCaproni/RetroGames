using Microsoft.AspNetCore.Authorization;
using RetroGames.Model.Constantes;

namespace RetroGames.WebApi.Configuration;

public static class AutorizacaoConfig
{
    public static IServiceCollection AddAutorizacao(
        this IServiceCollection services)
    {
        services.AddAuthorization(opcoes =>
        {
            // Política padrão: toda rota exige login,
            // exceto as marcadas com [AllowAnonymous].
            opcoes.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            // Gravação do catálogo: só o administrador.
            opcoes.AddPolicy(
                Politicas.Administrador,
                politica =>
                {
                    politica.RequireAuthenticatedUser();
                    politica.RequireRole(Perfis.Administrador);
                });
        });

        return services;
    }
}