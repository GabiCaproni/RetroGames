using System.Security.Claims;
using RetroGames.Model.Constantes;
using RetroGames.Services.Service;
using RetroGames.WebApi.Extensions;

namespace RetroGames.WebApi.Services;

public class UsuarioAtualService : IUsuarioAtualService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioAtualService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Usuário da requisição atual (as claims do cookie).
    private ClaimsPrincipal? Principal =>
        _httpContextAccessor.HttpContext?.User;

    public bool EstaAutenticado =>
        Principal?.Identity?.IsAuthenticated == true;

    public int? IdUsuario =>
        EstaAutenticado ? Principal!.ObterIdUsuario() : null;

    public bool EhAdministrador =>
        EstaAutenticado && Principal!.IsInRole(Perfis.Administrador);
}