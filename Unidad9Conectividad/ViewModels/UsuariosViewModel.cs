using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui.ApplicationModel;
using Unidad9Conectividad.Models;
using Unidad9Conectividad.Services;

namespace Unidad9Conectividad.ViewModels;

public sealed class UsuariosViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly UsuarioService _usuarioService;
    private readonly ConnectivityService _connectivityService;
    private readonly SemaphoreSlim _requestLock = new(1, 1);
    private bool _isLoading;
    private bool _isDisconnected;
    private bool _hasLoadedSuccessfully;
    private string? _errorMessage;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Usuario> Usuarios { get; } = [];
    public ICommand ActualizarCommand { get; }
    public ICommand ReintentarCommand { get; }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                ((Command)ActualizarCommand).ChangeCanExecute();
                ((Command)ReintentarCommand).ChangeCanExecute();
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
    }

    public bool IsDisconnected
    {
        get => _isDisconnected;
        private set => SetProperty(ref _isDisconnected, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                OnPropertyChanged(nameof(HasError));
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool IsEmpty => !IsLoading && !HasError && Usuarios.Count == 0;

    public UsuariosViewModel(UsuarioService usuarioService, ConnectivityService connectivityService)
    {
        _usuarioService = usuarioService;
        _connectivityService = connectivityService;
        ActualizarCommand = new Command(async () => await CargarUsuariosAsync(), () => !IsLoading);
        ReintentarCommand = new Command(async () => await CargarUsuariosAsync(), () => !IsLoading && HasError);
        IsDisconnected = !_connectivityService.HasInternetAccess;
        _connectivityService.ConnectionChanged += OnConnectionChanged;
    }

    public async Task CargarUsuariosAsync()
    {
        if (!await _requestLock.WaitAsync(0))
        {
            return;
        }

        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var usuarios = await _usuarioService.ObtenerUsuariosAsync();
            Usuarios.Clear();
            foreach (var usuario in usuarios)
            {
                Usuarios.Add(usuario);
            }

            OnPropertyChanged(nameof(IsEmpty));
            var mensaje = _hasLoadedSuccessfully ? "Datos actualizados" : "Usuarios cargados correctamente";
            _hasLoadedSuccessfully = true;
            await MostrarToastAsync(mensaje);
        }
        catch (SinConexionException)
        {
            ErrorMessage = "No hay conexión a internet. Comprueba tu conexión e inténtalo de nuevo.";
            await MostrarToastAsync("Sin conexión a internet");
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "El servidor tardó demasiado en responder. Inténtalo de nuevo.";
            await MostrarToastAsync("Tiempo de espera agotado");
        }
        catch (UsuarioApiException exception)
        {
            ErrorMessage = ObtenerMensajeHttp(exception.StatusCode);
            await MostrarToastAsync("No se pudo completar la consulta");
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "No fue posible comunicarse con el servidor. Comprueba tu conexión e inténtalo de nuevo.";
            await MostrarToastAsync("Error de comunicación con el servidor");
        }
        catch (Exception)
        {
            ErrorMessage = "Ocurrió un error inesperado al consultar los usuarios.";
            await MostrarToastAsync("No se pudieron cargar los usuarios");
        }
        finally
        {
            IsLoading = false;
            _requestLock.Release();
        }
    }

    private static string ObtenerMensajeHttp(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.BadRequest => "La solicitud no es válida (error 400).",
        HttpStatusCode.Unauthorized => "El servidor requiere autorización (error 401).",
        HttpStatusCode.Forbidden => "El servidor ha denegado el acceso (error 403).",
        HttpStatusCode.NotFound => "No se encontró el recurso solicitado (error 404).",
        HttpStatusCode.InternalServerError => "El servidor encontró un problema (error 500).",
        _ => $"El servidor respondió con un error HTTP {(int)statusCode}."
    };

    private void OnConnectionChanged(object? sender, bool hasInternet)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            var wasDisconnected = IsDisconnected;
            IsDisconnected = !hasInternet;
            if (hasInternet && wasDisconnected)
            {
                await MostrarToastAsync("Se ha recuperado la conexión");
            }
        });
    }

    private static Task MostrarToastAsync(string mensaje) =>
        Toast.Make(mensaje, ToastDuration.Short).Show();

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public void Dispose()
    {
        _connectivityService.ConnectionChanged -= OnConnectionChanged;
        _requestLock.Dispose();
    }
}
