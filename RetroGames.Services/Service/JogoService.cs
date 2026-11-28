using System.Transactions;
using RetroGames.Model.Model;
using RetroGames.Repository.Repository;
using RetroGames.Services.Business;
using RetroGames.Services.ServiceModel;

namespace RetroGames.Services.Service;

public class JogoService : IJogoService
{
    private readonly IRepositorySet _repository;
    private readonly IUsuarioAtualService _usuarioAtual;

    public JogoService(
        IRepositorySet repository,
        IUsuarioAtualService usuarioAtual)
    {
        _repository = repository;
        _usuarioAtual = usuarioAtual;
    }

    // Lista os jogos aplicando filtros e montando seus detalhes.
    public async Task<(List<JogoDetalheServiceModel> Jogos, int Total)> ListarAsync(
        string? busca,
        int? idPlataforma,
        int? idGenero,
        bool incluirInativos,
        int pagina,
        int tamanhoPagina)
    {
        // RN04: só o administrador enxerga jogos inativos.
        bool podeVerInativos = incluirInativos && _usuarioAtual.EhAdministrador;

        var associacoes = await _repository.JogoGenero.ListarTodosAsync();

        List<int>? idsJogos = null;

        if (idGenero.HasValue)
        {
            idsJogos = associacoes
                .Where(a => a.IdGenero == idGenero.Value)
                .Select(a => a.IdJogo)
                .Distinct()
                .ToList();
        }

        var resultado = await _repository.Jogo.ListarAsync(
            busca,
            idPlataforma,
            idsJogos,
            podeVerInativos,
            pagina,
            tamanhoPagina);

        var detalhes = await MontarDetalhesAsync(
            resultado.Jogos,
            associacoes);

        return (detalhes, resultado.Total);
    }

    // Busca um jogo pelo ID e monta seus detalhes.
    public async Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id)
    {
        var jogo = await _repository.Jogo.BuscarPorIdAsync(id);

        // RN04: jogo inativo não existe para quem não é administrador.
        if (jogo == null || (!jogo.Ativo && !_usuarioAtual.EhAdministrador))
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        var associacoes = await _repository.JogoGenero.ListarTodosAsync();

        var detalhes = await MontarDetalhesAsync(
            new List<Jogo> { jogo },
            associacoes);

        return detalhes.First();
    }

    // Insere um jogo e suas associações com gêneros.
    public async Task<Jogo> InserirAsync(
        Jogo jogo,
        List<int> idsGeneros)
    {
        ValidarValoresJogo(jogo);

        await ValidarReferenciasAsync(
            jogo.IdPlataforma,
            jogo.IdCondicaoJogo,
            idsGeneros);

        jogo.Ativo = true;
        jogo.DataCadastro = DateTime.UtcNow;

        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };

        using (var transactionScope = new TransactionScope(
            TransactionScopeOption.Required,
            transactionOptions,
            TransactionScopeAsyncFlowOption.Enabled))
        {
            jogo.Id = await _repository.Jogo.InserirAsync(jogo);

            foreach (int idGenero in idsGeneros.Distinct())
            {
                await _repository.JogoGenero.InserirAsync(
                    new JogoGenero
                    {
                        IdJogo = jogo.Id,
                        IdGenero = idGenero
                    });
            }

            transactionScope.Complete();
        }

        return jogo;
    }

    // Altera um jogo e substitui suas associações com gêneros.
    public async Task<Jogo> AlterarAsync(
        Jogo jogo,
        List<int> idsGeneros)
    {
        ValidarValoresJogo(jogo);

        await BuscarPorIdAsync(jogo.Id);

        await ValidarReferenciasAsync(
            jogo.IdPlataforma,
            jogo.IdCondicaoJogo,
            idsGeneros);

        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };

        using (var transactionScope = new TransactionScope(
            TransactionScopeOption.Required,
            transactionOptions,
            TransactionScopeAsyncFlowOption.Enabled))
        {
            await _repository.Jogo.AlterarAsync(jogo);

            // Remove as associações anteriores.
            await _repository.JogoGenero.ExcluirPorJogoAsync(jogo.Id);

            // Insere as novas associações.
            foreach (int idGenero in idsGeneros.Distinct())
            {
                await _repository.JogoGenero.InserirAsync(
                    new JogoGenero
                    {
                        IdJogo = jogo.Id,
                        IdGenero = idGenero
                    });
            }

            transactionScope.Complete();
        }

        return jogo;
    }

    // Desativa um jogo sem excluir seu registro ou suas associações.
    public async Task DesativarAsync(int id)
    {
        await BuscarPorIdAsync(id);

        await _repository.Jogo.DesativarAsync(id);
    }

    // Verifica se plataforma, condição e gêneros existem.
    private async Task ValidarReferenciasAsync(
        int idPlataforma,
        int idCondicaoJogo,
        List<int> idsGeneros)
    {
        var plataforma = await _repository.Plataforma
            .BuscarPorIdAsync(idPlataforma);

        if (plataforma == null)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NAO_ENCONTRADA);
        }

        var condicoes = await _repository.CondicaoJogo.ListarAsync();

        if (!condicoes.Any(c => c.Id == idCondicaoJogo))
        {
            throw new BusinessRuleException(
                BusinessErrors.CONDICAO_NAO_ENCONTRADA);
        }

        if (idsGeneros == null || idsGeneros.Count == 0)
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_SEM_GENERO);
        }

        var generos = await _repository.Genero.ListarAsync();

        bool todosGenerosExistem = idsGeneros
            .Distinct()
            .All(id => generos.Any(g => g.Id == id));

        if (!todosGenerosExistem)
        {
            throw new BusinessRuleException(
                BusinessErrors.GENERO_NAO_ENCONTRADO);
        }
    }

    // Monta os detalhes dos jogos combinando os dados das tabelas.
    private async Task<List<JogoDetalheServiceModel>> MontarDetalhesAsync(
        List<Jogo> jogos,
        List<JogoGenero> associacoes)
    {
        var plataformas = await _repository.Plataforma.ListarAsync();
        var condicoes = await _repository.CondicaoJogo.ListarAsync();
        var generos = await _repository.Genero.ListarAsync();

        var detalhes = jogos.Select(jogo => new JogoDetalheServiceModel
        {
            Jogo = jogo,

            NomePlataforma = plataformas
                .First(p => p.Id == jogo.IdPlataforma).Nome,

            DescricaoCondicao = condicoes
                .First(c => c.Id == jogo.IdCondicaoJogo).Descricao,

            Generos = associacoes
                .Where(a => a.IdJogo == jogo.Id)
                .Join(
                    generos,
                    associacao => associacao.IdGenero,
                    genero => genero.Id,
                    (associacao, genero) => genero
                )
                .ToList()
        }).ToList();

        return detalhes;
    }

    // Valida preço, estoque e ano de lançamento.
    private void ValidarValoresJogo(Jogo jogo)
    {
        if (jogo.Preco <= 0)
        {
            throw new BusinessRuleException(
                BusinessErrors.PRECO_INVALIDO);
        }

        if (jogo.Estoque < 0)
        {
            throw new BusinessRuleException(
                BusinessErrors.ESTOQUE_INVALIDO);
        }

        if (jogo.AnoLancamento < 1970 || jogo.AnoLancamento > 2100)
        {
            throw new BusinessRuleException(
                BusinessErrors.ANO_LANCAMENTO_INVALIDO);
        }
    }
}