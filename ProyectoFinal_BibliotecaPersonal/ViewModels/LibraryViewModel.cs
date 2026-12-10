using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;
using System.Collections.ObjectModel;
using System.Threading;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels
{
    public partial class LibraryViewModel : ObservableObject
    {
        private readonly DatabaseService databaseService;
        private CancellationTokenSource? searchDebounceCts;

        private bool suppressAutomaticFiltering;



        // LISTA COMPLETA RECUPERADA DE SQLITE
        private List<Book> allBooks = new();

        // COLECCIONES OBSERVABLES
        public ObservableCollection<Book> Books { get; } = new();

        public ObservableCollection<string> Genres { get; } = new()
        {
            "Todos"
        };

        public ObservableCollection<string> ReadFilters { get; } = new()
        {
            "Todos",
            "Leídos",
            "Pendientes"
        };

        // ESTADO DE LA INTERFAZ
        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private string searchQuery = string.Empty;

        [ObservableProperty]
        private string selectedReadFilter = "Todos";

        [ObservableProperty]
        private string selectedGenre = "Todos";

        // PROPIEDADES CALCULADAS
        public int TotalBooks => allBooks.Count;

        public int ReadBooks => allBooks.Count(b => b.IsRead);

        public int UnreadBooks => allBooks.Count(b => !b.IsRead);

        public double ReadPercentage =>
            TotalBooks == 0
                ? 0
                : (double)ReadBooks / TotalBooks * 100;

        public string BooksCountText =>
            HasActiveFilters
                ? $"{Books.Count} de {TotalBooks} libros"
                : TotalBooks == 1
                    ? "1 libro en tu biblioteca"
                    : $"{TotalBooks} libros en tu biblioteca";

        public string EmptyMessage =>
            TotalBooks == 0
                ? "Tu biblioteca está vacía."
                : "No hay libros que coincidan con los filtros.";

        private bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(SearchQuery) ||
            SelectedReadFilter != "Todos" ||
            SelectedGenre != "Todos";

        public LibraryViewModel(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
        }

        // DETECTAR CAMBIOS EN LA BÚSQUEDA
        partial void OnSearchQueryChanged(string value)
        {
            if (suppressAutomaticFiltering)
                return;

            searchDebounceCts?.Cancel();
            searchDebounceCts?.Dispose();

            searchDebounceCts = new CancellationTokenSource();

            _ = ApplySearchAfterDelayAsync(searchDebounceCts.Token);
        }

        // DETECTAR CAMBIOS EN EL FILTRO DE LECTURA
        partial void OnSelectedReadFilterChanged(string value)
        {
            if (suppressAutomaticFiltering)
                return;

            if (string.IsNullOrWhiteSpace(value))
            {
                SelectedReadFilter = "Todos";
                return;
            }

            ApplyFilters();
        }

        // DETECTAR CAMBIOS EN EL FILTRO DE GÉNERO
        partial void OnSelectedGenreChanged(string value)
        {
            if (suppressAutomaticFiltering)
                return;

            if (string.IsNullOrWhiteSpace(value))
            {
                SelectedGenre = "Todos";
                return;
            }

            ApplyFilters();
        }
        // CARGAR LIBROS DESDE SQLITE
        public async Task LoadAsync()
        {
            if (IsLoading)
                return;

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var books = await databaseService.GetBooksAsync();

                allBooks = books;

                UpdateGenreOptions();
                ApplyFilters();
                RefreshStatistics();
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"Error al cargar los libros: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ACTUALIZAR OPCIONES DEL PICKER DE GÉNEROS
        private void UpdateGenreOptions()
        {
            // Conservar el género seleccionado
            string previousGenre = string.IsNullOrWhiteSpace(SelectedGenre)
                ? "Todos"
                : SelectedGenre;

            var availableGenres = allBooks
                .Select(b => string.IsNullOrWhiteSpace(b.Genre)
                    ? "Sin categoría"
                    : b.Genre.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g)
                .ToList();

            availableGenres.Insert(0, "Todos");

            // Evitar reconstruir la colección si no cambió
            bool optionsChanged = !Genres.SequenceEqual(
                availableGenres,
                StringComparer.OrdinalIgnoreCase);

            if (optionsChanged)
            {
                Genres.Clear();

                foreach (var genre in availableGenres)
                {
                    Genres.Add(genre);
                }
            }

            // RESTAURAR SIEMPRE UNA SELECCIÓN VÁLIDA
            SelectedGenre = availableGenres.FirstOrDefault(
                g => string.Equals(
                    g,
                    previousGenre,
                    StringComparison.OrdinalIgnoreCase))
                ?? "Todos";
        }

        // APLICAR TODOS LOS FILTROS
        private void ApplyFilters()
        {
            IEnumerable<Book> filteredBooks = allBooks;

            // BÚSQUEDA POR TÍTULO O AUTOR
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                string query = SearchQuery.Trim();

                filteredBooks = filteredBooks.Where(b =>
                    (b.Title ?? string.Empty).Contains(
                        query,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (b.Author ?? string.Empty).Contains(
                        query,
                        StringComparison.OrdinalIgnoreCase));
            }

            // FILTRO DE LECTURA
            if (SelectedReadFilter == "Leídos")
            {
                filteredBooks = filteredBooks.Where(b => b.IsRead);
            }
            else if (SelectedReadFilter == "Pendientes")
            {
                filteredBooks = filteredBooks.Where(b => !b.IsRead);
            }

            // FILTRO DE GÉNERO
            if (SelectedGenre != "Todos")
            {
                filteredBooks = filteredBooks.Where(b =>
                    string.Equals(
                        string.IsNullOrWhiteSpace(b.Genre)
                            ? "Sin categoría"
                            : b.Genre.Trim(),
                        SelectedGenre,
                        StringComparison.OrdinalIgnoreCase));
            }

            Books.Clear();

            foreach (var book in filteredBooks)
            {
                Books.Add(book);
            }

            OnPropertyChanged(nameof(BooksCountText));
            OnPropertyChanged(nameof(EmptyMessage));
        }

        // BUSCAR LIBROS LOCALMENTE
        [RelayCommand]
        private void SearchLocal()
        {
            searchDebounceCts?.Cancel();

            ApplyFilters();
        }

        // FILTRAR POR GÉNERO
        [RelayCommand]
        private void FilterByGenre(string? genre)
        {
            SelectedGenre = string.IsNullOrWhiteSpace(genre)
                ? "Todos"
                : genre;
        }

        // LIMPIAR TODOS LOS FILTROS
        [RelayCommand]
        private void ClearFilters()
        {
            searchDebounceCts?.Cancel();

            suppressAutomaticFiltering = true;

            try
            {
                SearchQuery = string.Empty;
                SelectedReadFilter = "Todos";
                SelectedGenre = "Todos";
            }
            finally
            {
                suppressAutomaticFiltering = false;
            }

            ApplyFilters();
        }

        // CAMBIAR ESTADO DE LECTURA
        [RelayCommand]
        private async Task ToggleReadStatus(Book? book)
        {
            if (book == null || IsLoading)
                return;

            try
            {
                bool newStatus = !book.IsRead;

                int result = await databaseService.UpdateReadStatusAsync(
                    book.Id,
                    newStatus);

                if (result > 0)
                {
                    await LoadAsync();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"Error al actualizar el libro: {ex.Message}";
            }
        }

        // VER DETALLES DEL LIBRO
        [RelayCommand]
        private async Task ViewDetails(Book? book)
        {
            if (book == null)
                return;

            try
            {
                await Shell.Current.GoToAsync(
                    $"bookdetail?localId={book.Id}");
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudieron abrir los detalles: {ex.Message}";
            }
        }

        // ELIMINAR LIBRO
        [RelayCommand]
        private async Task DeleteBook(Book? book)
        {
            if (book == null || IsLoading)
                return;

            try
            {
                int result = await databaseService.DeleteBookAsync(book);

                if (result > 0)
                {
                    allBooks.Remove(book);

                    UpdateGenreOptions();
                    ApplyFilters();
                    RefreshStatistics();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"Error al eliminar el libro: {ex.Message}";
            }
        }

        // ABRIR FORMULARIO DE REGISTRO
        [RelayCommand]
        private async Task AddBook()
        {
            try
            {
                await Shell.Current.GoToAsync("addbook");
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudo abrir el formulario: {ex.Message}";
            }
        }

        // ACTUALIZAR PROPIEDADES CALCULADAS
        private void RefreshStatistics()
        {
            OnPropertyChanged(nameof(TotalBooks));
            OnPropertyChanged(nameof(ReadBooks));
            OnPropertyChanged(nameof(UnreadBooks));
            OnPropertyChanged(nameof(ReadPercentage));
            OnPropertyChanged(nameof(BooksCountText));
            OnPropertyChanged(nameof(EmptyMessage));
        }

        private async Task ApplySearchAfterDelayAsync(
                CancellationToken cancellationToken)
        {
            try
            {
                // Esperar a que el usuario termine de escribir
                await Task.Delay(250, cancellationToken);

                ApplyFilters();
            }
            catch (OperationCanceledException)
            {
                // Se canceló porque llegó otra pulsación.
            }
        }
    }
}
