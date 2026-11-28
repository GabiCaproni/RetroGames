// Toda configuração do projeto está aqui, incluindo a configuração do Swagger,
// injeção de dependência, validação, tratamento global de exceções e carregamento
// das variáveis de ambiente do arquivo .env.

using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RetroGames.WebApi.ActionFilters;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;
using RetroGames.WebApi.Exceptions;
using RetroGames.WebApi.Configuration;
using RetroGames.Services.Service;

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

// Registra Repositories e Services
builder.Services.AddRepositorios(connectionString);
builder.Services.AddServicosDeNegocio();

// Configura a sessão por cookie.
builder.Services.AddAutenticacao();

// Configura a política padrão e a política do Administrador.
builder.Services.AddAutorizacao();

// Registra os validadores do projeto
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Registra os Controllers e o filtro de validação
builder.Services.AddControllers(opcoes =>
{
    opcoes.Filters.Add<FluentValidationFilter>();
});

// Configura a resposta para erros de validação do ModelState
builder.Services.Configure<ApiBehaviorOptions>(opcoes =>
{
    opcoes.InvalidModelStateResponseFactory = contexto =>
        new BadRequestObjectResult(new RetroGamesResponseApiModel
        {
            ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
            ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage
        });
});

// Registra o OpenAPI
builder.Services.AddOpenApi();

// Registra o tratamento global de exceções
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

var emailAdmin = app.Configuration["AdminInicial:Email"];
var senhaAdmin = app.Configuration["AdminInicial:Senha"];

if (string.IsNullOrWhiteSpace(emailAdmin) ||
    string.IsNullOrWhiteSpace(senhaAdmin))
{
    throw new InvalidOperationException(
        "Configure AdminInicial__Email e AdminInicial__Senha no arquivo .env.");
}

await using (var escopo = app.Services.CreateAsyncScope())
{
    var autenticacaoService =
        escopo.ServiceProvider.GetRequiredService<IAutenticacaoService>();

    await autenticacaoService.GarantirAdministradorInicialAsync(
        emailAdmin,
        senhaAdmin);
}

// Configura o tratamento global de exceções
app.UseExceptionHandler();

// Configura o Swagger em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.UseSwaggerUI(opcoes =>
    {
        opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();