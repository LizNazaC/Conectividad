using CommunityToolkit.Maui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Unidad9Conectividad.Services;
using Unidad9Conectividad.ViewModels;
using Unidad9Conectividad.Views;

namespace Unidad9Conectividad;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton(_ => new HttpClient { Timeout = TimeSpan.FromSeconds(15) });
		builder.Services.AddSingleton<ConnectivityService>();
		builder.Services.AddSingleton<UsuarioService>();
		builder.Services.AddSingleton<UsuariosViewModel>();
		builder.Services.AddSingleton<UsuariosPage>();
		builder.Services.AddSingleton<AppShell>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
