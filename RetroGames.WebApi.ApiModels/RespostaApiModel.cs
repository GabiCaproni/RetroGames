using System.Text.Json.Serialization;

namespace RetroGames.WebApi.ApiModels;

public class RetroGamesResponseApiModel
{
    public int ResponseCode { get; set; }

    public string? ErrorMessage { get; set; }
}

public class RetroGamesResponseApiModel<T>
{
    public int ResponseCode { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }

    public string? ErrorMessage { get; set; }
}