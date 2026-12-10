
using ProyectoFinal_BibliotecaPersonal.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal.Views;

public partial class BookDetailPage : ContentPage
{
    private readonly BookDetailViewModel viewModel;

    public BookDetailPage(BookDetailViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadAsync();
    }

    // CONFIRMAR Y ELIMINAR LIBRO
    private async void OnDeleteBookClicked(
        object sender,
        EventArgs e)
    {
        if (!viewModel.IsLocalBook)
            return;

        bool confirm = await DisplayAlert(
            "Confirmar eliminación",
            $"¿Deseas eliminar \"{viewModel.Title}\" de tu biblioteca?",
            "Eliminar",
            "Cancelar");

        if (!confirm)
            return;

        await viewModel.DeleteLocalBookCommand.ExecuteAsync(null);

        if (viewModel.IsDeleted)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
