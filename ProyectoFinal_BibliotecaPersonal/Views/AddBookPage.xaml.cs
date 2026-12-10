using ProyectoFinal_BibliotecaPersonal.ViewModels;
using System.ComponentModel;

namespace ProyectoFinal_BibliotecaPersonal.Views;

public partial class AddBookPage : ContentPage
{
    private readonly AddBookViewModel viewModel;

    public AddBookPage(AddBookViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        BindingContext = viewModel;

        viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadAsync();
    }

    private async void OnViewModelPropertyChanged(
    object? sender,
    PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(AddBookViewModel.SuccessMessage))
            return;

        string message = viewModel.SuccessMessage;

        if (string.IsNullOrWhiteSpace(message))
            return;

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await DisplayAlert(
                "Libro guardado",
                message,
                "Aceptar");
        });
    }

    protected override void OnDisappearing()
    {
        viewModel.PropertyChanged -= OnViewModelPropertyChanged;

        base.OnDisappearing();
    }
}