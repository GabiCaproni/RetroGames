using RetroGames.Model.Model;
using RetroGames.Services.ServiceModel;

namespace RetroGames.Services.Service;

public interface IJogoService
{
    // Lista os jogos com filtros e paginação.
    Task<(List<JogoDetalheServiceModel> Jogos, int Total)> ListarAsync(
        string? busca,
        int? idPlataforma,
        int? idGenero,
        bool incluirInativos,
        int pagina,
        int tamanhoPagina);

    // Busca um jogo pelo ID.
    Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id);

    // Insere um jogo e seus gêneros.
    Task<Jogo> InserirAsync(Jogo jogo, List<int> idsGeneros);

    // Altera um jogo e seus gêneros.
    Task<Jogo> AlterarAsync(Jogo jogo, List<int> idsGeneros);

    // Desativa um jogo.
    Task DesativarAsync(int id);
}