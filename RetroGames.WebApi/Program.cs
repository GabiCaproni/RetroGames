using DotNetEnv;
using MySqlConnector;
using RetroGames.WebApi.Exceptions;
using RetroGames.WebApi.Configuration;

// Carrega as variáveis de ambiente do arquivo .env
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Obtém a connection string
var connectionString = builder.Configuration["ConnectionStrings:Default"];

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A connection string 'ConnectionStrings:Default' não foi encontrada. " +
        "Verifique se a variável ConnectionStrings__Default está configurada no arquivo .env.");
}

// Verifica os dados da conexão sem exibir a senha
var configuracaoMySql = new MySqlConnectionStringBuilder(connectionString);

Console.WriteLine($"MySQL Server: {configuracaoMySql.Server}");
Console.WriteLine($"MySQL User: {configuracaoMySql.UserID}");
Console.WriteLine($"MySQL Database: {configuracaoMySql.Database}");

// Registra Repositories e Services
builder.Services.AddRepositorios(connectionString);
builder.Services.AddServicosDeNegocio();

// Registra os Controllers e o OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Registra o tratamento global de exceções
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

// Configuração necessária para usar o GlobalExceptionHandler
app.UseExceptionHandler(opcoes => { });

// Configura o Swagger em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(opcoes =>
    {
        opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();