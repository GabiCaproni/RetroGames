using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Service;
using RetroGames.WebApi.ApiModels;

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

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var generos = await _generoService.ListarAsync();

        return Ok(new RetroGamesResponseApiModel<object>
        {
            ResponseCode = 0,
            Data = generos
        });
    }
}