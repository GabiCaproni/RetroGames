using RetroGames.Model.Model;

namespace RetroGames.Services.ServiceModel;

public class JogoDetalheServiceModel
{
    public Jogo Jogo { get; set; } = null!;

    public string NomePlataforma { get; set; } = string.Empty;

    public string DescricaoCondicao { get; set; } = string.Empty;

    public List<Genero> Generos { get; set; } = new();
}