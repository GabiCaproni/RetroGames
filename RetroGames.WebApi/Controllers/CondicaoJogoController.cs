using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Service;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CondicaoJogoController : ControllerBase
{
    private readonly ICondicaoJogoService _condicaoJogoService;

    public CondicaoJogoController(
        ICondicaoJogoService condicaoJogoService)
    {
        _condicaoJogoService = condicaoJogoService;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var condicoes = await _condicaoJogoService.ListarAsync();

        return Ok(new RetroGamesResponseApiModel<object>
        {
            ResponseCode = 0,
            Data = condicoes
        });
    }
}