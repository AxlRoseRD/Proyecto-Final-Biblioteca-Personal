using System.Collections.Generic;

namespace ProyectoFinal_BibliotecaPersonal.Models
{
    public class LibraryStatistics
    {
        public int TotalBooks { get; set; }

        public int ReadBooks { get; set; }

        public int UnreadBooks { get; set; }

        public double AverageRating { get; set; }

        public int TotalPagesRead { get; set; }

        public List<GenreStatistic> BooksByGenre { get; set; } = new();
    }
}