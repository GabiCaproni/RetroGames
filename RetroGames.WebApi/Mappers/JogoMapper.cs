using RetroGames.WebApi.ApiModels;
using RetroGames.Model.Model;
using RetroGames.Services.ServiceModel;

namespace RetroGames.WebApi.Mappers;

public static class JogoMapper
{
    // Converte os dados de cadastro da API para a entidade Jogo.
    public static Jogo ParaEntidade(
        this InserirJogoRequestApiModel request)
    {
        return new Jogo
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            AnoLancamento = request.AnoLancamento,
            Preco = request.Preco,
            Estoque = request.Estoque,
            IdPlataforma = request.IdPlataforma,
            IdCondicaoJogo = request.IdCondicaoJogo
        };
    }

    // Converte os dados de alteração da API para a entidade Jogo.
    public static Jogo ParaEntidade(
        this AlterarJogoRequestApiModel request,
        int id)
    {
        return new Jogo
        {
            Id = id,
            Nome = request.Nome,
            Descricao = request.Descricao,
            AnoLancamento = request.AnoLancamento,
            Preco = request.Preco,
            Estoque = request.Estoque,
            IdPlataforma = request.IdPlataforma,
            IdCondicaoJogo = request.IdCondicaoJogo
        };
    }

    // Converte os parâmetros da API para os parâmetros do Service.
    public static (
        string? Busca,
        int? IdPlataforma,
        int? IdGenero,
        bool IncluirInativos,
        int Pagina,
        int TamanhoPagina
    ) ParaParametrosService(this ListarJogoRequestApiModel request)
    {
        return (
            request.Busca,
            request.IdPlataforma,
            request.IdGenero,
            request.IncluirInativos,
            request.Pagina,
            request.TamanhoPagina
        );
    }

    // Converte os dados do jogo para a resposta de listagem.
    public static ListarJogoResponseApiModel ParaListarResponse(
        this JogoDetalheServiceModel detalhe)
    {
        return new ListarJogoResponseApiModel
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            Ano = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            NomePlataforma = detalhe.NomePlataforma,
            DescricaoCondicao = detalhe.DescricaoCondicao,
            Generos = detalhe.Generos
                .Select(genero => genero.Nome)
                .ToList()
        };
    }

    // Converte os dados do jogo para a resposta de detalhes.
    public static ListarPorIdJogoResponseApiModel ParaDetalheResponse(
        this JogoDetalheServiceModel detalhe)
    {
        return new ListarPorIdJogoResponseApiModel
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            Descricao = detalhe.Jogo.Descricao,
            Ano = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            IdPlataforma = detalhe.Jogo.IdPlataforma,
            NomePlataforma = detalhe.NomePlataforma,
            IdCondicaoJogo = detalhe.Jogo.IdCondicaoJogo,
            DescricaoCondicao = detalhe.DescricaoCondicao,
            Generos = detalhe.Generos
                .Select(genero => new ListarGeneroResponseApiModel
                {
                    Id = genero.Id,
                    Nome = genero.Nome
                })
                .ToList()
        };
    }
}