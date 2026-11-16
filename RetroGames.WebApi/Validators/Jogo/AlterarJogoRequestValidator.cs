using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Jogo;

public class AlterarJogoRequestValidator
    : AbstractValidator<AlterarJogoRequestApiModel>
{
    public AlterarJogoRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .WithMessage("O nome do jogo é obrigatório.");

        RuleFor(x => x.AnoLancamento)
            .InclusiveBetween(1970, 2100)
            .WithMessage("O ano de lançamento deve estar entre 1970 e 2100.");

        RuleFor(x => x.Preco)
            .GreaterThan(0)
            .WithMessage("O preço deve ser maior que zero.");

        RuleFor(x => x.Estoque)
            .GreaterThanOrEqualTo(0)
            .WithMessage("O estoque não pode ser negativo.");

        RuleFor(x => x.IdPlataforma)
            .GreaterThan(0)
            .WithMessage("A plataforma é obrigatória.");

        RuleFor(x => x.IdCondicaoJogo)
            .GreaterThan(0)
            .WithMessage("A condição do jogo é obrigatória.");

        RuleFor(x => x.IdsGeneros)
            .NotEmpty()
            .WithMessage("O jogo deve possuir pelo menos um gênero.");
    }
}
