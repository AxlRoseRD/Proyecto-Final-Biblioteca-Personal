using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;
using System.Collections.ObjectModel;
using ProyectoFinal_BibliotecaPersonal.Drawables;
using System.Linq;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly DatabaseService databaseService;

        // COLECCIÓN DE GÉNEROS
        public ObservableCollection<GenreStatistic> BooksByGenre { get; }
            = new();

        // ESTADÍSTICAS
        [ObservableProperty]
        private int totalBooks;

        [ObservableProperty]
        private int readBooks;

        [ObservableProperty]
        private int unreadBooks;

        [ObservableProperty]
        private int totalPagesRead;

        [ObservableProperty]
        private double averageRating;

        // ESTADO DE LA INTERFAZ
        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private ReadingProgressDrawable readingProgressChart = new();

        [ObservableProperty]
        private GenreDistributionDrawable genreDistributionChart = new();

        public StatisticsViewModel(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
        }

        // PROPIEDADES CALCULADAS

        public double ReadPercentage =>
            TotalBooks == 0
                ? 0
                : (double)ReadBooks / TotalBooks * 100;

        public double UnreadPercentage =>
            TotalBooks == 0
                ? 0
                : (double)UnreadBooks / TotalBooks * 100;

        public string AverageRatingText =>
            AverageRating > 0
                ? $"{AverageRating:F1} / 5"
                : "Sin calificaciones";

        public string PagesReadText =>
            $"{TotalPagesRead:N0} páginas";

        // CARGAR ESTADÍSTICAS
        public async Task LoadAsync()
        {
            if (IsLoading)
                return;

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var statistics =
                    await databaseService.GetStatisticsAsync();

                TotalBooks = statistics.TotalBooks;
                ReadBooks = statistics.ReadBooks;
                UnreadBooks = statistics.UnreadBooks;
                TotalPagesRead = statistics.TotalPagesRead;
                AverageRating = statistics.AverageRating;

                BooksByGenre.Clear();

                foreach (var genre in statistics.BooksByGenre)
                {
                    BooksByGenre.Add(genre);
                }

                // Actualizar gráfico de lectura
                ReadingProgressChart = new ReadingProgressDrawable
                {
                    ReadBooks = ReadBooks,
                    UnreadBooks = UnreadBooks
                };

                // Actualizar gráfico de géneros
                GenreDistributionChart = new GenreDistributionDrawable
                {
                    Genres = BooksByGenre.ToList()
                };

                // Actualizar propiedades calculadas
                RefreshCalculatedProperties();
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"No se pudieron cargar las estadísticas: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ACTUALIZAR ESTADÍSTICAS
        [RelayCommand]
        private async Task RefreshStatistics()
        {
            await LoadAsync();
        }

        // NOTIFICAR CAMBIOS EN PROPIEDADES CALCULADAS
        private void RefreshCalculatedProperties()
        {
            OnPropertyChanged(nameof(ReadPercentage));
            OnPropertyChanged(nameof(UnreadPercentage));
            OnPropertyChanged(nameof(AverageRatingText));
            OnPropertyChanged(nameof(PagesReadText));
        }
    }
}
