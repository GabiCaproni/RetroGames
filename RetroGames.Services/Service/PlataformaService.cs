using RetroGames.Model.Model;
using RetroGames.Repository.Repository;
using RetroGames.Services.Business;

namespace RetroGames.Services.Service;

public class PlataformaService : IPlataformaService
{
    private readonly IRepositorySet _repository;

    public PlataformaService(IRepositorySet repository)
    {
        _repository = repository;
    }

    public async Task<List<Plataforma>> ListarAsync()
    {
        return await _repository.Plataforma.ListarAsync();
    }

    public async Task<Plataforma> BuscarPorIdAsync(int id)
    {
        var plataforma = await _repository.Plataforma.BuscarPorIdAsync(id);

        if (plataforma == null)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NAO_ENCONTRADA);
        }

        return plataforma;
    }

    public async Task<Plataforma> InserirAsync(Plataforma plataforma)
    {
        plataforma.Nome = plataforma.Nome.Trim();

        if (await _repository.Plataforma.ExisteNomeAsync(plataforma.Nome))
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        try
        {
            plataforma.Id = await _repository.Plataforma.InserirAsync(plataforma);
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        return plataforma;
    }

    public async Task<Plataforma> AlterarAsync(Plataforma plataforma)
    {
        await BuscarPorIdAsync(plataforma.Id);

        plataforma.Nome = plataforma.Nome.Trim();

        if (await _repository.Plataforma.ExisteNomeAsync(
            plataforma.Nome, plataforma.Id))
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        try
        {
            await _repository.Plataforma.AlterarAsync(plataforma);
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        return plataforma;
    }

    public async Task ExcluirAsync(int id)
    {
        await BuscarPorIdAsync(id);

        if (await _repository.Plataforma.PossuiJogosAsync(id))
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_POSSUI_JOGOS);
        }

        await _repository.Plataforma.ExcluirAsync(id);
    }
}