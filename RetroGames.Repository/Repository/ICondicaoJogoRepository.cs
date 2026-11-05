using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public interface ICondicaoJogoRepository
{
    Task<List<CondicaoJogo>> ListarAsync();
}