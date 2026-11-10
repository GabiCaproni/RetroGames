using RetroGames.Model.Model;

namespace RetroGames.Services.Service;

public interface ICondicaoJogoService
{
    Task<List<CondicaoJogo>> ListarAsync();
}