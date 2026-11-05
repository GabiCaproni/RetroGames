using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public interface IPlataformaRepository
{
    Task<List<Plataforma>> ListarAsync();

    Task<Plataforma?> BuscarPorIdAsync(int id);

    Task<bool> ExisteNomeAsync(string nome, int? idIgnorar = null);

    Task<bool> PossuiJogosAsync(int idPlataforma);

    Task<int> InserirAsync(Plataforma plataforma);

    Task<int> AlterarAsync(Plataforma plataforma);

    Task<int> ExcluirAsync(int id);
}