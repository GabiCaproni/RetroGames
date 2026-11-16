using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Plataforma;

public class AlterarPlataformaRequestValidator
    : AbstractValidator<AlterarPlataformaRequestApiModel>
{
    public AlterarPlataformaRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .WithMessage("O nome da plataforma é obrigatório.");

        RuleFor(x => x.Fabricante)
            .NotEmpty()
            .WithMessage("O fabricante é obrigatório.");

        RuleFor(x => x.AnoLancamento)
            .GreaterThan(0)
            .WithMessage("O ano de lançamento deve ser maior que zero.");
    }
}
