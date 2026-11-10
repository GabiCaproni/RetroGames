using RetroGames.Model.Model;

namespace RetroGames.Services.Service;

public interface IGeneroService
{
    Task<List<Genero>> ListarAsync();
}