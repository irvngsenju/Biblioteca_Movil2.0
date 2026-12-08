using Biblioteca_UTS.Services;
using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public partial class Catalogo : ContentPage
{
    private readonly CatalogoViewModel _viewModel;
    public Catalogo(CatalogoViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;

    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarLibrosAsync();
    }
}