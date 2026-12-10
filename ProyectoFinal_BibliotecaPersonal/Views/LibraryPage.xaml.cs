
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;
using ProyectoFinal_BibliotecaPersonal.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal.Views;

public partial class LibraryPage : ContentPage
{
    private readonly LibraryViewModel viewModel;

    public LibraryPage(DatabaseService databaseService)
    {
        InitializeComponent();

        viewModel = new LibraryViewModel(databaseService);

        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadAsync();
    }

    private async void OnDeleteBookClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not Book selectedBook)
            return;

        bool confirm = await DisplayAlert(
            "Confirmar eliminación",
            $"¿Estás seguro de que deseas eliminar \"{selectedBook.Title}\"?",
            "Eliminar",
            "Cancelar");

        if (!confirm)
            return;

        await viewModel.DeleteBookCommand.ExecuteAsync(selectedBook);
    }
}
