using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Model;
using RetroGames.Model.Constantes;
using RetroGames.Repository.Repository;

namespace RetroGames.Services.Service;

public class AutenticacaoService : IAutenticacaoService
{
    private readonly IRepositorySet _repository;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AutenticacaoService(
        IRepositorySet repository,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Usuario?> AutenticarAsync(string email, string senha)
    {
        var usuario = await _repository.Usuario.BuscarPorEmailAsync(email);

        if (usuario is null || !usuario.Ativo)
        {
            return null;
        }

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.SenhaHash,
            senha);

        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return usuario;
    }

    public async Task GarantirAdministradorInicialAsync(string email, string senha)
    {
        if (await _repository.Usuario.ExisteAdministradorAsync())
        {
            return;
        }

        var administrador = new Usuario
        {
            Nome = "Administrador",
            Email = email,
            SenhaHash = string.Empty,
            Ativo = true,
            DataCadastro = DateTime.Now,
            IdPerfil = PerfilIds.Administrador
        };

        administrador.SenhaHash = _passwordHasher.HashPassword(
            administrador,
            senha);

        await _repository.Usuario.InserirAsync(administrador);
    }
}
