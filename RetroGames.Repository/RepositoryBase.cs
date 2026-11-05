using MySqlConnector;

namespace RetroGames.Repository.Repository;

public abstract class RepositoryBase
{
    private readonly RepositoryConfig _config;

    protected RepositoryBase(RepositoryConfig config)
    {
        _config = config;
    }

    // Abre uma conexão com o banco de dados.
    protected async Task<MySqlConnection> AbrirConexaoAsync()
    {
        var conexao = new MySqlConnection(_config.ConnectionString);

        await conexao.OpenAsync();

        return conexao;
    }

    // Cria um comando SQL associado a uma conexão.
    protected MySqlCommand CriarComando(MySqlConnection conexao, string sql)
    {
        var comando = conexao.CreateCommand();

        comando.CommandText = sql;

        return comando;
    }

    // Adiciona um parâmetro ao comando SQL.
    protected void AdicionarParametro(
        MySqlCommand comando,
        string nome,
        object? valor)
    {
        comando.Parameters.AddWithValue(nome, valor ?? DBNull.Value);
    }

    // Executa uma gravação e converte o erro 1062 em uma exceção própria.
    protected async Task<int> ExecutarGravacaoAsync(MySqlCommand comando)
    {
        try
        {
            return await comando.ExecuteNonQueryAsync();
        }
        catch (MySqlException excecao) when (excecao.Number == 1062)
        {
            throw new RegistroDuplicadoException(
                "Já existe um registro com esse valor.",
                excecao);
        }
    }
}