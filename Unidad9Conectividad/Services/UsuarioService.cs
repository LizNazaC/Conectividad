using System.Net;
using System.Net.Http.Json;
using Unidad9Conectividad.Models;

namespace Unidad9Conectividad.Services;

public sealed class UsuarioService(HttpClient httpClient, ConnectivityService connectivityService)
{
    private static readonly Uri UsuariosUri = new("https://jsonplaceholder.typicode.com/users");

    public async Task<IReadOnlyList<Usuario>> ObtenerUsuariosAsync(CancellationToken cancellationToken = default)
    {
        if (!connectivityService.HasInternetAccess)
        {
            throw new SinConexionException();
        }

        using var response = await httpClient.GetAsync(UsuariosUri, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new UsuarioApiException(response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<List<Usuario>>(cancellationToken: cancellationToken)
            ?? [];
    }
}

public sealed class SinConexionException : Exception
{
}

public sealed class UsuarioApiException(HttpStatusCode statusCode) : Exception
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
