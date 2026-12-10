using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;
using System.Collections.ObjectModel;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels
{
    public partial class SearchViewModel : ObservableObject
    {
        private readonly BookApiService bookApiService;
        private bool isInitialized;

        public bool CanOpenSelectedBook =>
                    SelectedBook != null && !IsLoading;

        public SearchViewModel(BookApiService bookApiService)
        {
            this.bookApiService = bookApiService;
        }

        [ObservableProperty]
        private string searchQuery = string.Empty;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private BookSearchResult? selectedBook;

        partial void OnSelectedBookChanged(BookSearchResult? value)
        {
            OnPropertyChanged(nameof(CanOpenSelectedBook));

            if (value != null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Libro seleccionado: {value.Title} | ID: {value.Id}");
            }
        }
        partial void OnIsLoadingChanged(bool value)
        {
            OnPropertyChanged(nameof(CanOpenSelectedBook));
        }

        public ObservableCollection<BookSearchResult> SearchResults { get; }
            = new();

        [RelayCommand]
        private async Task SearchBooks()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                ErrorMessage = "Introduce un título o autor para buscar.";
                return;
            }

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                SelectedBook = null;
                SearchResults.Clear();

                var results = await bookApiService.SearchBooksAsync(SearchQuery);

                SearchResults.Clear();

                foreach (var book in results)
                {
                    SearchResults.Add(book);
                }

                if (SearchResults.Count == 0)
                {
                    ErrorMessage = "No se encontraron libros.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al buscar libros: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task OpenSelectedBook()
        {
            if (SelectedBook == null || IsLoading)
                return;

            try
            {
                string bookId = Uri.EscapeDataString(SelectedBook.Id);

                await Shell.Current.GoToAsync($"bookdetail?id={bookId}");
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudieron abrir los detalles: {ex.Message}";
            }
        }

        public Task LoadAsync()
        {
            if (isInitialized)
                return Task.CompletedTask;

            SearchQuery = string.Empty;
            SelectedBook = null;
            SearchResults.Clear();
            ErrorMessage = string.Empty;

            isInitialized = true;

            return Task.CompletedTask;
        }
    }
}
