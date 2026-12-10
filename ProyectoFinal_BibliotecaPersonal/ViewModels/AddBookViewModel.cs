
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;
using System.Collections.ObjectModel;
using System.Threading;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels
{
    public partial class AddBookViewModel : ObservableObject
    {
        private readonly DatabaseService databaseService;
        private bool isInitialized;

        // Géneros disponibles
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

        // PROPIEDADES DEL FORMULARIO

        [ObservableProperty]
        private string title = string.Empty;

        [ObservableProperty]
        private string author = string.Empty;

        [ObservableProperty]
        private string isbn = string.Empty;

        [ObservableProperty]
        private string yearInput = string.Empty;

        [ObservableProperty]
        private string pagesInput = string.Empty;

        [ObservableProperty]
        private string genre = "Sin categoría";

        [ObservableProperty]
        private string coverUrl = string.Empty;

        [ObservableProperty]
        private string notes = string.Empty;

        [ObservableProperty]
        private bool isRead;

        [ObservableProperty]
        private double rating;

        // ESTADO DE LA INTERFAZ

        [ObservableProperty]
        private bool isSaving;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private string successMessage = string.Empty;

        public AddBookViewModel(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
        }

        // INICIALIZAR FORMULARIO
        public Task LoadAsync()
        {
            if (isInitialized)
                return Task.CompletedTask;

            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            Genre = "Sin categoría";
            IsRead = false;
            Rating = 0;

            YearInput = string.Empty;
            PagesInput = string.Empty;

            isInitialized = true;

            return Task.CompletedTask;
        }

        // GUARDAR LIBRO
        [RelayCommand]
        private async Task SaveBook()
        {
            if (IsSaving)
                return;

            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            // Validar título
            if (string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "El título del libro es obligatorio.";
                return;
            }

            // VALIDAR AUTOR
            if (string.IsNullOrWhiteSpace(Author))
            {
                ErrorMessage = "El autor del libro es obligatorio.";
                return;
            }

            // VALIDAR ISBN
            if (!IsbnValidator.IsValid(Isbn))
            {
                ErrorMessage =
                    "El ISBN debe tener un formato válido (ISBN-10 o ISBN-13).";

                return;
            }

            // VALIDAR CALIFICACIÓN
            if (double.IsNaN(Rating) ||
                double.IsInfinity(Rating) ||
                Rating < 0 ||
                Rating > 5)
            {
                ErrorMessage = "La calificación debe estar entre 1 y 5.";
                return;
            }


            // Validar año
            int year = 0;

            if (!string.IsNullOrWhiteSpace(YearInput) &&
                (!int.TryParse(YearInput, out year) || year < 0))
            {
                ErrorMessage = "Introduce un año válido.";
                return;
            }

            // Validar páginas
            int pages = 0;

            if (!string.IsNullOrWhiteSpace(PagesInput) &&
                (!int.TryParse(PagesInput, out pages) || pages < 0))
            {
                ErrorMessage = "Introduce una cantidad de páginas válida.";
                return;
            }

            // Validar longitud de campos
            if (Title.Trim().Length > 200 ||
                Author.Length > 100 ||
                Isbn.Length > 20 ||
                Genre.Length > 50 ||
                CoverUrl.Length > 500 ||
                Notes.Length > 1000)
            {
                ErrorMessage = "Uno o varios campos superan la longitud permitida.";
                return;
            }

            try
            {
                IsSaving = true;

                var book = new Book
                {
                    Title = Title.Trim(),
                    Author = Author.Trim(),
                    ISBN = IsbnValidator.Normalize(Isbn),
                    Year = year,
                    Genre = string.IsNullOrWhiteSpace(Genre)
                        ? "Sin categoría"
                        : Genre,
                    Pages = pages,
                    CoverUrl = CoverUrl.Trim(),
                    IsRead = IsRead,
                    Rating = Rating <= 0
                            ? 0
                            : Math.Clamp(
                                (int)Math.Round(Rating, MidpointRounding.AwayFromZero),
                                1,
                                5),
                    Notes = Notes.Trim(),
                    DateAdded = DateTime.Now
                };

                // Comprobar duplicados
                bool alreadyExists =
                    await databaseService.IsBookAlreadySavedAsync(book);

                if (alreadyExists)
                {
                    ErrorMessage =
                        "Este libro ya se encuentra en tu biblioteca.";

                    return;
                }

                if (!IsbnValidator.IsValid(Isbn))
                {
                    ErrorMessage =
                        "El ISBN recibido no tiene un formato válido.";

                    return;
                }

                // Guardar en SQLite
                int result = await databaseService.SaveBookAsync(book);

                if (result > 0)
                {
                    SuccessMessage =
                        "¡Libro guardado correctamente!";

                    ClearForm();
                }
                else
                {
                    ErrorMessage = "No se pudo guardar el libro.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"Ocurrió un error al guardar: {ex.Message}";
            }
            finally
            {
                IsSaving = false;
            }
        }

        // LIMPIAR FORMULARIO
        private void ClearForm()
        {
            Title = string.Empty;
            Author = string.Empty;
            Isbn = string.Empty;
            YearInput = string.Empty;
            PagesInput = string.Empty;
            Genre = "Sin categoría";
            CoverUrl = string.Empty;
            Notes = string.Empty;
            IsRead = false;
            Rating = 0;
        }

        // CANCELAR
        [RelayCommand]
        private async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
