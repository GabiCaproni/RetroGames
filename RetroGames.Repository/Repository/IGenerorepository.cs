using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public interface IGeneroRepository
{
    Task<List<Genero>> ListarAsync();
}