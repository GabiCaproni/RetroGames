using RetroGames.Model.Model;
using RetroGames.Repository.Repository;

namespace RetroGames.Services.Service;

public class CondicaoJogoService : ICondicaoJogoService
{
    private readonly IRepositorySet _repository;

    public CondicaoJogoService(IRepositorySet repository)
    {
        _repository = repository;
    }

    public async Task<List<CondicaoJogo>> ListarAsync()
    {
        return await _repository.CondicaoJogo.ListarAsync();
    }
}