namespace RetroGames.Services.Service;

public interface IUsuarioAtualService
{
    // Indica se há um usuário logado na requisição.
    bool EstaAutenticado { get; }

    // Id do usuário logado; nulo se ninguém estiver logado.
    int? IdUsuario { get; }

    // Indica se o usuário logado é administrador.
    bool EhAdministrador { get; }
}