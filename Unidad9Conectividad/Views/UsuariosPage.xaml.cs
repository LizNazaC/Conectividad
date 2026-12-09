using Unidad9Conectividad.ViewModels;

namespace Unidad9Conectividad.Views;

public partial class UsuariosPage : ContentPage
{
    private readonly UsuariosViewModel _viewModel;
    private bool _initialLoadStarted;

    public UsuariosPage(UsuariosViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!_initialLoadStarted)
        {
            _initialLoadStarted = true;
            _ = _viewModel.CargarUsuariosAsync();
        }
    }
}
