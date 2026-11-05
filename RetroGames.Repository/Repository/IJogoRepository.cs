using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public interface IJogoRepository
{
    Task<(List<Jogo> Jogos, int Total)> ListarAsync(
        string? busca,
        int? idPlataforma,
        List<int>? ids,
        bool incluirInativos,
        int pagina,
        int tamanhoPagina);

    Task<Jogo?> BuscarPorIdAsync(int id);

    Task<int> InserirAsync(Jogo jogo);

    Task<int> AlterarAsync(Jogo jogo);

    Task<int> DesativarAsync(int id);
}