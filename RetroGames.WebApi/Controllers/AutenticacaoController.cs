using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Model.Constantes;
using RetroGames.Services.Service;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Constants;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoService _autenticacaoService;

    public AutenticacaoController(
        IAutenticacaoService autenticacaoService)
    {
        _autenticacaoService = autenticacaoService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] AutenticarRequestApiModel request)
    {
        var usuario = await _autenticacaoService.AutenticarAsync(
            request.Email,
            request.Senha);

        if (usuario is null)
        {
            return Unauthorized(new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.CREDENCIAIS_INVALIDAS.Code,
                ErrorMessage = ResponseCodes.CREDENCIAIS_INVALIDAS.DefaultMessage
            });
        }

        var perfil = usuario.IdPerfil == PerfilIds.Administrador
            ? "Administrador"
            : "Cliente";

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, perfil)
        };

        var identidade = new ClaimsIdentity(
            claims,
            "Cookies");

        var principal = new ClaimsPrincipal(identidade);

        await HttpContext.SignInAsync(
            principal);

        return Ok(new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = new UsuarioAutenticadoResponseApiModel
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email
            }
        });
    }
}