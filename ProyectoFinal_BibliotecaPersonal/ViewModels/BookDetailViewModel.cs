
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;
using System.Threading;
using System.Collections.ObjectModel;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels
{
    public partial class BookDetailViewModel : ObservableObject, IQueryAttributable
    {
        private readonly BookApiService bookApiService;
        private readonly DatabaseService databaseService;
        private Task pendingLoadTask = Task.CompletedTask;

        // Conservamos el origen de los datos.
        private BookDetail? apiBook;
        private Book? localBook;
        private Book? originalBookSnapshot;


        // Propiedades enlazadas con la interfaz.
        [ObservableProperty]
        private string title = string.Empty;

        [ObservableProperty]
        private string author = string.Empty;

        [ObservableProperty]
        private string isbn = string.Empty;

        [ObservableProperty]
        private int year;

        [ObservableProperty]
        private int pages;

        [ObservableProperty]
        private string genre = string.Empty;

        [ObservableProperty]
        private string categoriesText = string.Empty;

        [ObservableProperty]
        private string description = string.Empty;

        [ObservableProperty]
        private string coverUrl = string.Empty;

        [ObservableProperty]
        private bool isRead;

        [ObservableProperty]
        private int rating;

        [ObservableProperty]
        private bool isLocalBook;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool isAlreadySaved;

        [ObservableProperty]
        private bool showAddButton;

        [ObservableProperty]
        private bool canAddBook;

        [ObservableProperty]
        private string statusMessage = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isEditing;

        [ObservableProperty]
        private bool isDeleted;

        public ObservableCollection<string> Genres { get; } = new()
        {
            "Sin categoría",
            "Fiction",
            "Nonfiction",
            "Fantasy",
            "Science Fiction",
            "Mystery",
            "Romance",
            "Horror",
            "History",
            "Biography",
            "Education",
            "Technology",
            "Juvenile Fiction",
            "Other"
        };

        public BookDetailViewModel(
            BookApiService bookApiService,
            DatabaseService databaseService)
        {
            this.bookApiService = bookApiService;
            this.databaseService = databaseService;
        }

        // RECIBIR PARÁMETROS DE NAVEGACIÓN
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            ErrorMessage = string.Empty;
            StatusMessage = string.Empty;

            if (query.TryGetValue("id", out object? apiId))
            {
                string id = Uri.UnescapeDataString(
                    apiId?.ToString() ?? string.Empty);

                pendingLoadTask = LoadApiBookDetailsAsync(id);
            }
            else if (query.TryGetValue("localId", out object? localId))
            {
                string value = Uri.UnescapeDataString(
                    localId?.ToString() ?? string.Empty);

                if (int.TryParse(value, out int id))
                {
                    pendingLoadTask = LoadLocalBookDetailsAsync(id);
                }
                else
                {
                    ErrorMessage = "El identificador local no es válido.";
                    pendingLoadTask = Task.CompletedTask;
                }
            }
        }

        public Task LoadAsync()
        {
            return pendingLoadTask;
        }

        // CARGAR DETALLES DESDE GOOGLE BOOKS
        private async Task LoadApiBookDetailsAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return;

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                apiBook = await bookApiService.GetBookDetailAsync(id);
                localBook = null;

                Title = apiBook.Title ?? string.Empty;
                Author = apiBook.Author ?? string.Empty;
                Isbn = apiBook.ISBN ?? string.Empty;
                Year = apiBook.PublishedYear;
                Pages = apiBook.PageCount;

                Genre = apiBook.Categories?.FirstOrDefault()
                        ?? "Sin categoría";
                
                EnsureGenreOption(Genre);

                CategoriesText = apiBook.Categories == null
                    ? "Sin categorías"
                    : string.Join(", ", apiBook.Categories);

                Description = apiBook.Description ?? string.Empty;
                CoverUrl = apiBook.CoverUrl ?? string.Empty;

                IsRead = false;
                Rating = 0;
                IsLocalBook = false;

                // Comprobar si ya existe en SQLite.
                var candidate = CreateBookFromCurrentData();

                IsAlreadySaved =
                    await databaseService.IsBookAlreadySavedAsync(candidate);

                StatusMessage = IsAlreadySaved
                    ? "Este libro ya está en tu biblioteca."
                    : string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudieron cargar los detalles: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
                RefreshAddButtonState();
            }
        }

        // CARGAR DETALLES DESDE SQLITE
        private async Task LoadLocalBookDetailsAsync(int id)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                localBook = await databaseService.GetBookByIdAsync(id);

                if (localBook == null)
                {
                    ErrorMessage =
                        "No se encontró el libro en tu biblioteca.";

                    return;
                }

                apiBook = null;

                Title = localBook.Title;
                Author = localBook.Author;
                Isbn = localBook.ISBN;
                Year = localBook.Year;
                Pages = localBook.Pages;
                Genre = localBook.Genre;
                EnsureGenreOption(Genre);
                CategoriesText = localBook.Genre;
                Description = localBook.Notes;
                CoverUrl = localBook.CoverUrl;
                IsRead = localBook.IsRead;
                Rating = localBook.Rating;

                IsLocalBook = true;
                IsAlreadySaved = true;

                StatusMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudieron cargar los datos: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
                RefreshAddButtonState();
            }
        }

        private void EnsureGenreOption(string? genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
                return;

            bool exists = Genres.Any(g =>
                string.Equals(
                    g,
                    genre,
                    StringComparison.OrdinalIgnoreCase));

            if (!exists)
                Genres.Add(genre);
        }

        // AGREGAR LIBRO A SQLITE
        [RelayCommand]
        private async Task AddBook()
        {
            if (apiBook == null || IsLocalBook || IsAlreadySaved)
                return;

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                if (!IsbnValidator.IsValid(Isbn))
                {
                    ErrorMessage =
                        "El ISBN recibido no tiene un formato válido.";

                    return;
                }

                Book book = CreateBookFromCurrentData();

                bool alreadyExists =
                    await databaseService.IsBookAlreadySavedAsync(book);

                if (alreadyExists)
                {
                    IsAlreadySaved = true;
                    StatusMessage =
                        "Este libro ya se encuentra en tu biblioteca.";

                    return;
                }

                await databaseService.SaveBookAsync(book);

                IsAlreadySaved = true;
                StatusMessage =
                    $"¡{book.Title} se agregó a tu biblioteca!";
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudo guardar el libro: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
                RefreshAddButtonState();
            }
        }

        // ACTIVAR MODO EDICIÓN
        [RelayCommand]
        private void StartEditing()
        {
            if (!IsLocalBook || localBook == null)
                return;

            originalBookSnapshot = CloneBook(localBook);

            IsEditing = true;

            ErrorMessage = string.Empty;
            StatusMessage = string.Empty;
        }

        // CANCELAR EDICIÓN
        [RelayCommand]
        private void CancelEditing()
        {
            if (originalBookSnapshot == null)
                return;

            var original = originalBookSnapshot;

            Title = original.Title;
            Author = original.Author;
            Isbn = original.ISBN;
            Year = original.Year;
            Pages = original.Pages;
            Genre = original.Genre;

            EnsureGenreOption(Genre);

            CategoriesText = original.Genre;
            Description = original.Notes;
            CoverUrl = original.CoverUrl;

            IsRead = original.IsRead;
            Rating = original.Rating;

            IsEditing = false;
            originalBookSnapshot = null;

            ErrorMessage = string.Empty;
            StatusMessage = string.Empty;
        }


        [RelayCommand]
        private async Task SaveChanges()
        {
            if (localBook == null || !IsLocalBook || IsLoading)
                return;

            if (string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "El título del libro es obligatorio.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Author))
            {
                ErrorMessage = "El autor es obligatorio.";
                return;
            }

            if (!IsbnValidator.IsValid(Isbn))
            {
                ErrorMessage = "Introduce un ISBN-10 o ISBN-13 válido.";
                return;
            }

            if (Rating < 0 || Rating > 5)
            {
                ErrorMessage = "La calificación debe estar entre 1 y 5.";
                return;
            }

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;
                StatusMessage = string.Empty;

                // Crear una copia para trabajar sin modificar el original.
                Book updatedBook = CloneBook(localBook);

                // Aplicar los cambios sobre la copia.
                updatedBook.Title = LimitText(Title.Trim(), 200);
                updatedBook.Author = LimitText(Author, 100);
                updatedBook.ISBN = IsbnValidator.Normalize(Isbn);
                updatedBook.Year = Year;
                updatedBook.Pages = Pages;

                updatedBook.Genre = LimitText(
                    string.IsNullOrWhiteSpace(Genre)
                        ? "Sin categoría"
                        : Genre,
                    50);

                updatedBook.CoverUrl = LimitText(CoverUrl, 500);
                updatedBook.Notes = LimitText(Description, 1000);

                updatedBook.IsRead = IsRead;
                updatedBook.Rating = Math.Clamp(Rating, 0, 5);

                // Comprobar duplicados.
                bool alreadyExists =
                    await databaseService.IsBookAlreadySavedAsync(updatedBook);

                if (alreadyExists)
                {
                    ErrorMessage =
                        "Ya existe otro libro con esa información.";

                    return;
                }

                // Guardar únicamente después de validar.
                int result =
                    await databaseService.SaveBookAsync(updatedBook);

                if (result > 0)
                {
                    // Actualizar nuestra referencia local.
                    localBook = updatedBook;

                    originalBookSnapshot = null;

                    IsEditing = false;

                    // Sincronizar las propiedades del ViewModel.
                    Year = localBook.Year;
                    Pages = localBook.Pages;
                    Genre = localBook.Genre;
                    EnsureGenreOption(Genre);

                    CategoriesText = localBook.Genre;

                    StatusMessage = "Cambios guardados correctamente.";
                }
                else
                {
                    ErrorMessage = "No se pudo actualizar el libro.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudieron guardar los cambios: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }


        // ELIMINAR LIBRO LOCAL
        [RelayCommand]
        private async Task DeleteLocalBook()
        {
            if (localBook == null || !IsLocalBook)
                return;

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                int result = await databaseService.DeleteBookAsync(localBook);

                if (result > 0)
                {
                    IsDeleted = true;
                    StatusMessage = "Libro eliminado correctamente.";
                }
                else
                {
                    ErrorMessage = "No se encontró el libro para eliminar.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudo eliminar el libro: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // CONSTRUIR MODELO LOCAL
        private Book CreateBookFromCurrentData()
        {
            return new Book
            {
                Title = LimitText(Title, 200),
                Author = LimitText(Author, 100),
                ISBN = LimitText(Isbn, 20),
                Year = Year,
                Genre = LimitText(
                    string.IsNullOrWhiteSpace(Genre)
                        ? "Sin categoría"
                        : Genre,
                    50),
                Pages = Pages,
                CoverUrl = LimitText(CoverUrl, 500),
                IsRead = false,
                Rating = 0,
                Notes = LimitText(Description, 1000),
                DateAdded = DateTime.Now
            };
        }

        private static string LimitText(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value.Length > maxLength
                ? value.Substring(0, maxLength)
                : value;
        }

        // ACTUALIZAR ESTADO DEL BOTÓN DE AGREGAR
        private void RefreshAddButtonState()
        {
            ShowAddButton = !IsLocalBook;

            CanAddBook =
                !IsLocalBook &&
                apiBook != null &&
                !IsAlreadySaved &&
                !IsLoading;
        }

        private static Book CloneBook(Book source)
        {
            return new Book
            {
                Id = source.Id,
                Title = source.Title,
                Author = source.Author,
                ISBN = source.ISBN,
                Year = source.Year,
                Genre = source.Genre,
                Pages = source.Pages,
                CoverUrl = source.CoverUrl,
                IsRead = source.IsRead,
                Rating = source.Rating,
                Notes = source.Notes,
                DateAdded = source.DateAdded
            };
        }


    }
}
