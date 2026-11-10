using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public interface IJogoGeneroRepository
{
    Task<List<JogoGenero>> ListarTodosAsync();

    Task<List<JogoGenero>> ListarPorJogosAsync(List<int> idsJogos);

    Task<List<JogoGenero>> ListarPorJogoAsync(int idJogo);

    Task<int> InserirAsync(JogoGenero jogoGenero);

    Task<int> ExcluirPorJogoAsync(int idJogo);
}