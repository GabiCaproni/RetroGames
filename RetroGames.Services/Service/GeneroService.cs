using RetroGames.Model.Model;
using RetroGames.Repository.Repository;

namespace RetroGames.Services.Service;

public class GeneroService : IGeneroService
{
    private readonly IRepositorySet _repository;

    public GeneroService(IRepositorySet repository)
    {
        _repository = repository;
    }

    public async Task<List<Genero>> ListarAsync()
    {
        return await _repository.Genero.ListarAsync();
    }
}