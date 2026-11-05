using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository.Repository;

public class JogoRepository : RepositoryBase, IJogoRepository
{
    public JogoRepository(RepositoryConfig config)
        : base(config)
    {
    }

    // Lista os jogos com filtros, paginação e total de registros encontrados.
    public async Task<(List<Jogo> Jogos, int Total)> ListarAsync(
        string? busca,
        int? idPlataforma,
        List<int>? ids,
        bool incluirInativos,
        int pagina,
        int tamanhoPagina)
    {
        string filtroIds = string.Empty;

        if (ids is not null)
        {
            if (ids.Count == 0)
            {
                filtroIds = " AND 1 = 0";
            }
            else
            {
                var parametrosIds = new List<string>();

                for (int i = 0; i < ids.Count; i++)
                {
                    parametrosIds.Add($"@id{i}");
                }

                filtroIds = $" AND co_seq_jogo IN ({string.Join(", ", parametrosIds)})";
            }
        }

        const string filtros = """
            WHERE (@busca IS NULL OR no_jogo LIKE CONCAT('%', @busca, '%'))
              AND (@idPlataforma IS NULL OR co_plataforma = @idPlataforma)
              AND (@incluirInativos = TRUE OR st_ativo = TRUE)
            """;

        string sqlContagem = $"""
            SELECT COUNT(*)
            FROM tb_jogo
            {filtros}
            {filtroIds};
            """;

        string sqlLista = $"""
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
            {filtros}
            {filtroIds}
            ORDER BY no_jogo
            LIMIT @limite OFFSET @deslocamento;
            """;

        int deslocamento = (pagina - 1) * tamanhoPagina;

        await using var conexao = await AbrirConexaoAsync();

        // Consulta a quantidade total de jogos encontrados.
        await using var comandoContagem = CriarComando(conexao, sqlContagem);

        AdicionarParametrosListagem(
            comandoContagem, busca, idPlataforma, ids, incluirInativos);

        int total = Convert.ToInt32(
            await comandoContagem.ExecuteScalarAsync());

        // Consulta somente os jogos da página solicitada.
        await using var comandoLista = CriarComando(conexao, sqlLista);

        AdicionarParametrosListagem(
            comandoLista, busca, idPlataforma, ids, incluirInativos);

        AdicionarParametro(comandoLista, "@limite", tamanhoPagina);
        AdicionarParametro(comandoLista, "@deslocamento", deslocamento);

        await using var leitor = await comandoLista.ExecuteReaderAsync();

        var jogos = new List<Jogo>();

        while (await leitor.ReadAsync())
        {
            jogos.Add(MapearJogo(leitor));
        }

        return (jogos, total);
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

    nal interface IJogoGeneroRepository
{
}// Insere um novo jogo e retorna o ID gerado.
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

    // Adiciona os parâmetros comuns e os IDs à consulta.
    private void AdicionarParametrosListagem(
        MySqlCommand comando,
        string? busca,
        int? idPlataforma,
        List<int>? ids,
        bool incluirInativos)
    {
        AdicionarParametro(comando, "@busca", busca);
        AdicionarParametro(comando, "@idPlataforma", idPlataforma);
        AdicionarParametro(comando, "@incluirInativos", incluirInativos);

        if (ids is not null)
        {
            for (int i = 0; i < ids.Count; i++)
            {
                AdicionarParametro(comando, $"@id{i}", ids[i]);
            }
        }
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