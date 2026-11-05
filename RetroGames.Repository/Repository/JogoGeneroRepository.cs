using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public class JogoGeneroRepository : RepositoryBase, IJogoGeneroRepository
{
    public JogoGeneroRepository(RepositoryConfig config)
        : base(config)
    {
    }

    // Lista os gêneros associados a um jogo.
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
            associacoes.Add(new JogoGenero
            {
                IdJogo = leitor.GetInt32("co_jogo"),
                IdGenero = leitor.GetInt32("co_genero")
            });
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
}

internal interface IJogoGeneroRepository
{
}