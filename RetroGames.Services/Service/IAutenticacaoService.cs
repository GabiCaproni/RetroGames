using RetroGames.Model.Model;

namespace RetroGames.Services.Service;

public interface IAutenticacaoService
{
    Task<Usuario?> AutenticarAsync(string email, string senha);

    Task GarantirAdministradorInicialAsync(string email, string senha);
}
