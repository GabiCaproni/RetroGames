using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Service;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController : ControllerBase
{
    private readonly IJogoService _jogoService;

    public JogoController(IJogoService jogoService)
    {
        _jogoService = jogoService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] ListarJogoRequestApiModel request)
    {
        var parametros = request.ParaParametrosService();

        var (jogos, total) = await _jogoService.ListarAsync(
            parametros.Busca,
            parametros.IdPlataforma,
            parametros.IdGenero,
            parametros.IncluirInativos,
            parametros.Pagina,
            parametros.TamanhoPagina);

        var pagina = new PaginaResponseApiModel<ListarJogoResponseApiModel>
        {
            Itens = jogos
                .Select(jogo => jogo.ParaListarResponse())
                .ToList(),
            Pagina = parametros.Pagina,
            TamanhoPagina = parametros.TamanhoPagina,
            TotalItens = total,
            TotalPaginas = (int)Math.Ceiling(
                total / (double)parametros.TamanhoPagina)
        };

        return Ok(new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = pagina
        });
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ListarPorId(int id)
    {
        var jogo = await _jogoService.BuscarPorIdAsync(id);

        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = jogo.ParaDetalheResponse()
        });
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPost]
    public async Task<IActionResult> Inserir(
        [FromBody] InserirJogoRequestApiModel request)
    {
        var jogo = request.ParaEntidade();

        var jogoInserido = await _jogoService.InserirAsync(
            jogo,
            request.IdsGeneros);

        var detalhes = await _jogoService.BuscarPorIdAsync(
            jogoInserido.Id);

        return CreatedAtAction(
            nameof(ListarPorId),
            new { id = jogoInserido.Id },
            new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = detalhes.ParaDetalheResponse()
            });
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(
        int id,
        [FromBody] AlterarJogoRequestApiModel request)
    {
        var jogo = request.ParaEntidade(id);

        await _jogoService.AlterarAsync(
            jogo,
            request.IdsGeneros);

        var detalhes = await _jogoService.BuscarPorIdAsync(id);

        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = detalhes.ParaDetalheResponse()
        });
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desativar(int id)
    {
        await _jogoService.DesativarAsync(id);

        return Ok(new RetroGamesResponseApiModel
        {
            ResponseCode = ResponseCodes.SUCESSO
        });
    }
}