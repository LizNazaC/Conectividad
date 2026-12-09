using System.Text.Json.Serialization;

namespace Unidad9Conectividad.Models;

public sealed class Usuario
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Correo { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Telefono { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    public Direccion? Direccion { get; set; }

    [JsonIgnore]
    public string Ciudad => Direccion?.Ciudad ?? "Ciudad no disponible";
}

public sealed class Direccion
{
    [JsonPropertyName("city")]
    public string Ciudad { get; set; } = string.Empty;
}
