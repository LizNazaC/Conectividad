using Unidad9Conectividad.Views;

namespace Unidad9Conectividad;

public partial class AppShell : Shell
{
	public AppShell(UsuariosPage usuariosPage)
	{
		InitializeComponent();
		UsuariosShellContent.Content = usuariosPage;
	}
}
