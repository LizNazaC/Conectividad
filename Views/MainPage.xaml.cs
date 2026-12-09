using Conectividad.ViewModels;

namespace Conectividad.Views;

public partial class MainPage : ContentPage
{
    public MainPage(UsuariosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
