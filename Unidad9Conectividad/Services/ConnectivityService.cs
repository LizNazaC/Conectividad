using Microsoft.Maui.Networking;

namespace Unidad9Conectividad.Services;

public sealed class ConnectivityService : IDisposable
{
    public event EventHandler<bool>? ConnectionChanged;

    public bool HasInternetAccess => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

    public ConnectivityService()
    {
        Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
    }

    private void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs args)
    {
        ConnectionChanged?.Invoke(this, args.NetworkAccess == NetworkAccess.Internet);
    }

    public void Dispose()
    {
        Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
    }
}
