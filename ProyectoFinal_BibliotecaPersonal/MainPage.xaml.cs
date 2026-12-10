using ProyectoFinal_BibliotecaPersonal.Services;

namespace ProyectoFinal_BibliotecaPersonal
{
    public partial class MainPage : ContentPage
    {
        private readonly BookApiService apiService = new BookApiService();
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private async void OnTestApiClicked(object sender, EventArgs e)
        {
            try
            {
                var results = await apiService.SearchBooksAsync("Harry Potter");


                if (results.Count > 0)
                {
                    var detail = await apiService.GetBookDetailAsync(results[0].Id);

                    System.Diagnostics.Debug.WriteLine("===== DETALLES DEL LIBRO =====");
                    System.Diagnostics.Debug.WriteLine($"Título: {detail.Title}");
                    System.Diagnostics.Debug.WriteLine($"Autor: {detail.Author}");
                    System.Diagnostics.Debug.WriteLine($"ISBN: {detail.ISBN}");
                    System.Diagnostics.Debug.WriteLine($"Año: {detail.PublishedYear}");
                    System.Diagnostics.Debug.WriteLine($"Páginas: {detail.PageCount}");
                    System.Diagnostics.Debug.WriteLine($"Descripción: {detail.Description}");
                    System.Diagnostics.Debug.WriteLine($"Portada: {detail.CoverUrl}");

                    foreach (var category in detail.Categories)
                    {
                        System.Diagnostics.Debug.WriteLine($"Categoría: {category}");
                    }
                }

                /*foreach (var book in results)
                {
                    System.Diagnostics.Debug.WriteLine($"Título: {book.Title}");
                    System.Diagnostics.Debug.WriteLine($"Autor: {book.Author}");
                    System.Diagnostics.Debug.WriteLine($"ID: {book.Id}");
                    System.Diagnostics.Debug.WriteLine("-------------------------");
                }*/

                await DisplayAlert(
                    "Prueba completada",
                    $"Se encontraron {results.Count} libros.",
                    "Aceptar");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Aceptar");
            }
        }
    }
}
