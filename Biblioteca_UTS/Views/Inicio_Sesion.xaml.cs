using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public partial class Inicio_Sesion : ContentPage
{
    public Inicio_Sesion(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}