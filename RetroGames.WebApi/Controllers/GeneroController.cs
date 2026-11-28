using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Service;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeneroController : ControllerBase
{
    private readonly IGeneroService _generoService;

    public GeneroController(IGeneroService generoService)
    {
        _generoService = generoService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var generos = await _generoService.ListarAsync();

        var dados = generos
            .Select(genero => genero.ParaResponse())
            .ToList();

        return Ok(new RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = dados
        });
    }
}