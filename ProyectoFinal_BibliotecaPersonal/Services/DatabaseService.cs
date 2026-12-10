using Android.Media;
using Microsoft.Win32;
using ProyectoFinal_BibliotecaPersonal.Models;
using SQLite;
using System.Linq;


namespace ProyectoFinal_BibliotecaPersonal.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection database;

        public DatabaseService()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "books.db3");

            database = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await database.CreateTableAsync<Book>();
        }

        // CREATE
        public async Task<int> SaveBookAsync(Book book)
        {
            if (book.Id != 0)
            {
                // Update
                return await database.UpdateAsync(book);
            }
            else
            {
                // Insert
                return await database.InsertAsync(book);
            }
        }

        // READ
        public async Task<List<Book>> GetBooksAsync()
        {
            return await database.Table<Book>().ToListAsync();
        }
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await database.Table<Book>()
            .Where(c => c.Id == id)
            .FirstOrDefaultAsync();
        }

        // FILTRAR POR GÉNERO
        public async Task<List<Book>> GetBooksByGenreAsync(string genre)
        {
            return await database.Table<Book>()
                .Where(b => b.Genre == genre)
                .ToListAsync();
        }

        // LIBROS LEÍDOS
        public async Task<List<Book>> GetReadBooksAsync()
        {
            return await database.Table<Book>()
                .Where(b => b.IsRead == true)
                .ToListAsync();
        }

        // LIBROS PENDIENTES
        public async Task<List<Book>> GetUnreadBooksAsync()
        {
            return await database.Table<Book>()
                .Where(b => b.IsRead == false)
                .ToListAsync();
        }

        // ACTUALIZAR ESTADO DE LECTURA
        public async Task<int> UpdateReadStatusAsync(int bookId, bool isRead)
        {
            var book = await GetBookByIdAsync(bookId);

            if (book == null)
                return 0;

            book.IsRead = isRead;

            return await database.UpdateAsync(book);
        }

        // ESTADÍSTICAS DE LA BIBLIOTECA
        public async Task<LibraryStatistics> GetStatisticsAsync()
        {
            var books = await GetBooksAsync();

            return new LibraryStatistics
            {
                TotalBooks = books.Count,

                ReadBooks = books.Count(b => b.IsRead),

                UnreadBooks = books.Count(b => !b.IsRead),

                AverageRating = books
                    .Where(b => b.Rating > 0)
                    .Select(b => b.Rating)
                    .DefaultIfEmpty(0)
                    .Average(),

                // Total de páginas de los libros leídos
                TotalPagesRead = books
                    .Where(b => b.IsRead)
                    .Sum(b => Math.Max(0, b.Pages)),

                // Distribución de libros por género
                BooksByGenre = books
                    .GroupBy(
                        b => string.IsNullOrWhiteSpace(b.Genre)
                            ? "Sin categoría"
                            : b.Genre.Trim(),
                        StringComparer.OrdinalIgnoreCase)
                    .Select(group => new GenreStatistic
                    {
                        Genre = group.Key,
                        Count = group.Count()
                    })
                    .OrderByDescending(g => g.Count)
                    .ThenBy(g => g.Genre)
                    .ToList()
            };
        }

        // COMPROBAR SI UN LIBRO YA EXISTE
        public async Task<bool> IsBookAlreadySavedAsync(Book book)
        {
            var books = await GetBooksAsync();
            string newIsbn = IsbnValidator.Normalize(book.ISBN);


            return books.Any(existing =>
            {
                // Ignorar el mismo registro que estamos editando
                if (book.Id != 0 && existing.Id == book.Id)
                    return false;

                string existingIsbn =
                        IsbnValidator.Normalize(existing.ISBN);

                // Si ambos tienen ISBN, comparamos el ISBN.
                if (!string.IsNullOrWhiteSpace(newIsbn) &&
                    !string.IsNullOrWhiteSpace(existingIsbn))
                {
                    return string.Equals(
                        existingIsbn,
                        newIsbn,
                        StringComparison.OrdinalIgnoreCase);
                }

                // Si alguno no tiene ISBN, usamos título y autor.
                return string.Equals(
                           existing.Title?.Trim(),
                           book.Title?.Trim(),
                           StringComparison.OrdinalIgnoreCase)
                       &&
                       string.Equals(
                           existing.Author?.Trim(),
                           book.Author?.Trim(),
                           StringComparison.OrdinalIgnoreCase);
            });
        }

        // DELETE
        public async Task<int> DeleteBookAsync(Book book)
        {
            return await database.DeleteAsync(book);
        }

        // SEARCH
        public async Task<List<Book>> SearchBooksAsync(string searchText)
        {
            return await database.Table<Book>()
            .Where(c => c.Title.Contains(searchText) ||
                          c.Author.Contains(searchText) ||
                          c.Genre.Contains(searchText) ||
                          c.ISBN.Contains(searchText))
            .ToListAsync();
        }
    }
}
