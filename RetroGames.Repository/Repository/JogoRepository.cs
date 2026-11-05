using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public class JogoRepository : RepositoryBase, IJogoRepository
{
    public JogoRepository(RepositoryConfig config)
        : base(config)
    {
    }

    // Lista jogos com busca, filtro por plataforma e paginação.
    public async Task<List<Jogo>> ListarAsync(
        string? busca,
        int? idPlataforma,
        bool incluirInativos,
        int pagina,
        int tamanhoPagina)
    {
        const string sql = """
            SELECT co_seq_jogo,
                   no_jogo,
                   ds_jogo,
                   nu_ano_lancamento,
                   vl_preco,
                   qt_estoque,
                   st_ativo,
                   dt_cadastro,
                   co_plataforma,
                   co_condicao_jogo
            FROM tb_jogo
            WHERE (@busca IS NULL OR no_jogo LIKE CONCAT('%', @busca, '%'))
              AND (@idPlataforma IS NULL OR co_plataforma = @idPlataforma)
              AND (@incluirInativos = TRUE OR st_ativo = TRUE)
            ORDER BY no_jogo
            LIMIT @limite OFFSET @deslocamento;
            """;

        int deslocamento = (pagina - 1) * tamanhoPagina;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@busca", busca);
        AdicionarParametro(comando, "@idPlataforma", idPlataforma);
        AdicionarParametro(comando, "@incluirInativos", incluirInativos);
        AdicionarParametro(comando, "@limite", tamanhoPagina);
        AdicionarParametro(comando, "@deslocamento", deslocamento);

        await using var leitor = await comando.ExecuteReaderAsync();

        var jogos = new List<Jogo>();

        while (await leitor.ReadAsync())
        {
            jogos.Add(MapearJogo(leitor));
        }

        return jogos;
    }

    // Busca um jogo pelo ID.
    public async Task<Jogo?> BuscarPorIdAsync(int id)
    {
        const string sql = """
            SELECT co_seq_jogo,
                   no_jogo,
                   ds_jogo,
                   nu_ano_lancamento,
                   vl_preco,
                   qt_estoque,
                   st_ativo,
                   dt_cadastro,
                   co_plataforma,
                   co_condicao_jogo
            FROM tb_jogo
            WHERE co_seq_jogo = @id;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@id", id);

        await using var leitor = await comando.ExecuteReaderAsync();

        if (await leitor.ReadAsync())
        {
            return MapearJogo(leitor);
        }

        return null;
    }

    // Insere um novo jogo e retorna o ID gerado.
    public async Task<int> InserirAsync(Jogo jogo)
    {
        const string sql = """
            INSERT INTO tb_jogo
                (no_jogo, ds_jogo, nu_ano_lancamento, vl_preco,
                 qt_estoque, st_ativo, dt_cadastro, co_plataforma,
                 co_condicao_jogo)
            VALUES
                (@nome, @descricao, @anoLancamento, @preco,
                 @estoque, @ativo, @dataCadastro, @idPlataforma,
                 @idCondicaoJogo);
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@nome", jogo.Nome);
        AdicionarParametro(comando, "@descricao", jogo.Descricao);
        AdicionarParametro(comando, "@anoLancamento", jogo.AnoLancamento);
        AdicionarParametro(comando, "@preco", jogo.Preco);
        AdicionarParametro(comando, "@estoque", jogo.Estoque);
        AdicionarParametro(comando, "@ativo", jogo.Ativo);
        AdicionarParametro(comando, "@dataCadastro", jogo.DataCadastro);
        AdicionarParametro(comando, "@idPlataforma", jogo.IdPlataforma);
        AdicionarParametro(comando, "@idCondicaoJogo", jogo.IdCondicaoJogo);

        await ExecutarGravacaoAsync(comando);

        return checked((int)comando.LastInsertedId);
    }

    // Altera os dados de um jogo.
    public async Task<int> AlterarAsync(Jogo jogo)
    {
        const string sql = """
            UPDATE tb_jogo
            SET no_jogo = @nome,
                ds_jogo = @descricao,
                nu_ano_lancamento = @anoLancamento,
                vl_preco = @preco,
                qt_estoque = @estoque,
                st_ativo = @ativo,
                co_plataforma = @idPlataforma,
                co_condicao_jogo = @idCondicaoJogo
            WHERE co_seq_jogo = @id;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@id", jogo.Id);
        AdicionarParametro(comando, "@nome", jogo.Nome);
        AdicionarParametro(comando, "@descricao", jogo.Descricao);
        AdicionarParametro(comando, "@anoLancamento", jogo.AnoLancamento);
        AdicionarParametro(comando, "@preco", jogo.Preco);
        AdicionarParametro(comando, "@estoque", jogo.Estoque);
        AdicionarParametro(comando, "@ativo", jogo.Ativo);
        AdicionarParametro(comando, "@idPlataforma", jogo.IdPlataforma);
        AdicionarParametro(comando, "@idCondicaoJogo", jogo.IdCondicaoJogo);

        return await ExecutarGravacaoAsync(comando);
    }

    // Desativa um jogo sem excluir seu registro.
    public async Task<int> DesativarAsync(int id)
    {
        const string sql = """
            UPDATE tb_jogo
            SET st_ativo = FALSE
            WHERE co_seq_jogo = @id;
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@id", id);

        return await comando.ExecuteNonQueryAsync();
    }

    // Converte uma linha do banco em um objeto Jogo.
    private static Jogo MapearJogo(MySqlDataReader leitor)
    {
        return new Jogo
        {
            Id = leitor.GetInt32("co_seq_jogo"),
            Nome = leitor.GetString("no_jogo"),
            Descricao = leitor.IsDBNull(leitor.GetOrdinal("ds_jogo"))
                ? null
                : leitor.GetString("ds_jogo"),
            AnoLancamento = leitor.GetInt32("nu_ano_lancamento"),
            Preco = leitor.GetDecimal("vl_preco"),
            Estoque = leitor.GetInt32("qt_estoque"),
            Ativo = leitor.GetBoolean("st_ativo"),
            DataCadastro = leitor.GetDateTime("dt_cadastro"),
            IdPlataforma = leitor.GetInt32("co_plataforma"),
            IdCondicaoJogo = leitor.GetInt32("co_condicao_jogo")
        };
    }
}