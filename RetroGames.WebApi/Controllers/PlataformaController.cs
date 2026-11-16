using RetroGames.Model.Model;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Service;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlataformaController : ControllerBase
{
    private readonly IPlataformaService _plataformaService;

    public PlataformaController(IPlataformaService plataformaService)
    {
        _plataformaService = plataformaService;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var plataformas = await _plataformaService.ListarAsync();

        var dados = plataformas
            .Select(plataforma => plataforma.ParaResponse())
            .ToList();

        return Ok(new RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = dados
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ListarPorId(int id)
    {
        var plataforma = await _plataformaService.BuscarPorIdAsync(id);

        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = plataforma.ParaResponse()
        });
    }
[HttpPost]
public async Task<IActionResult> Inserir(
    [FromBody] InserirPlataformaRequestApiModel request)
{
    var plataforma = request.ParaEntidade();

    var plataformaInserida = await _plataformaService.InserirAsync(
        plataforma);

    return CreatedAtAction(
        nameof(ListarPorId),
        new { id = plataformaInserida.Id },
        new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = plataformaInserida.ParaResponse()
        });
}

[HttpPut("{id:int}")]
public async Task<IActionResult> Alterar(
    int id,
    [FromBody] AlterarPlataformaRequestApiModel request)
{
    var plataforma = request.ParaEntidade(id);

    var plataformaAlterada = await _plataformaService.AlterarAsync(
        plataforma);

    return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>
    {
        ResponseCode = ResponseCodes.SUCESSO,
        Data = plataformaAlterada.ParaResponse()
    });
}

[HttpDelete("{id:int}")]
public async Task<IActionResult> Excluir(int id)
{
    await _plataformaService.ExcluirAsync(id);

    return Ok(new RetroGamesResponseApiModel
    {
        ResponseCode = ResponseCodes.SUCESSO
    });
}

}
