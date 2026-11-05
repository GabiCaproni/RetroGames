using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public class JogoGeneroRepository : RepositoryBase, IJogoGeneroRepository
{
    public JogoGeneroRepository(RepositoryConfig config)
        : base(config)
    {
    }

    // Lista todas as associações entre jogos e gêneros.
    public async Task<List<JogoGenero>> ListarTodosAsync()
    {
        const string sql = """
            SELECT co_jogo, co_genero
            FROM tb_jogo_genero;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        await using var leitor = await comando.ExecuteReaderAsync();

        var associacoes = new List<JogoGenero>();

        while (await leitor.ReadAsync())
        {
            associacoes.Add(MapearJogoGenero(leitor));
        }

        return associacoes;
    }

    // Lista as associações de uma lista de jogos em uma única consulta.
    public async Task<List<JogoGenero>> ListarPorJogosAsync(List<int> idsJogos)
    {
        if (idsJogos.Count == 0)
        {
            return new List<JogoGenero>();
        }

        var parametrosIds = new List<string>();

        for (int i = 0; i < idsJogos.Count; i++)
        {
            parametrosIds.Add($"@id{i}");
        }

        string sql = $"""
            SELECT co_jogo, co_genero
            FROM tb_jogo_genero
            WHERE co_jogo IN ({string.Join(", ", parametrosIds)});
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        for (int i = 0; i < idsJogos.Count; i++)
        {
            AdicionarParametro(comando, $"@id{i}", idsJogos[i]);
        }

        await using var leitor = await comando.ExecuteReaderAsync();

        var associacoes = new List<JogoGenero>();

        while (await leitor.ReadAsync())
        {
            associacoes.Add(MapearJogoGenero(leitor));
        }

        return associacoes;
    }

    // Lista os gêneros associados a um jogo específico.
    public async Task<List<JogoGenero>> ListarPorJogoAsync(int idJogo)
    {
        const string sql = """
            SELECT co_jogo, co_genero
            FROM tb_jogo_genero
            WHERE co_jogo = @idJogo;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idJogo", idJogo);

        await using var leitor = await comando.ExecuteReaderAsync();

        var associacoes = new List<JogoGenero>();

        while (await leitor.ReadAsync())
        {
            associacoes.Add(MapearJogoGenero(leitor));
        }

        return associacoes;
    }

    // Insere uma associação entre jogo e gênero.
    public async Task<int> InserirAsync(JogoGenero jogoGenero)
    {
        const string sql = """
            INSERT INTO tb_jogo_genero (co_jogo, co_genero)
            VALUES (@idJogo, @idGenero);
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idJogo", jogoGenero.IdJogo);
        AdicionarParametro(comando, "@idGenero", jogoGenero.IdGenero);

        return await ExecutarGravacaoAsync(comando);
    }

    // Exclui todas as associações de gêneros de um jogo.
    public async Task<int> ExcluirPorJogoAsync(int idJogo)
    {
        const string sql = """
            DELETE FROM tb_jogo_genero
            WHERE co_jogo = @idJogo;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idJogo", idJogo);

        return await comando.ExecuteNonQueryAsync();
    }

    // Converte uma linha do banco em um objeto JogoGenero.
    private static JogoGenero MapearJogoGenero(MySqlDataReader leitor)
    {
        return new JogoGenero
        {
            IdJogo = leitor.GetInt32("co_jogo"),
            IdGenero = leitor.GetInt32("co_genero")
        };
    }
}