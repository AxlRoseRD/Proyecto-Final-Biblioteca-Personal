using ProyectoFinal_BibliotecaPersonal.Configuration;
using ProyectoFinal_BibliotecaPersonal.Models;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using static Android.App.DownloadManager;


namespace ProyectoFinal_BibliotecaPersonal.Services
{
    public class BookApiService
    {
        private readonly HttpClient httpClient;
        
        private const string API_URL = "https://www.googleapis.com/books/v1/volumes";
        
        public BookApiService()
        {
            httpClient = new HttpClient();
        }

        public async Task<BookDetail> GetBookDetailAsync(string bookId)
        {
            if (string.IsNullOrWhiteSpace(bookId))
                throw new ArgumentException("El ID del libro es obligatorio.");

            //string url = $"{API_URL}/{Uri.EscapeDataString(bookId)}";
            string url = $"{API_URL}/{Uri.EscapeDataString(bookId)}?key={ApiSettings.GoogleBooksApiKey}";

            HttpResponseMessage response = await httpClient.GetAsync(url);

            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Error {(int)response.StatusCode}: {json}");
            }

            using JsonDocument document = JsonDocument.Parse(json);

            JsonElement volumeInfo = document.RootElement.GetProperty("volumeInfo");

            string title = volumeInfo.TryGetProperty("title", out var titleElement)
                ? titleElement.GetString() ?? "Sin título"
                : "Sin título";

            string author = "Desconocido";

            if (volumeInfo.TryGetProperty("authors", out var authors))
            {
                author = string.Join(", ",
                    authors.EnumerateArray().Select(a => a.GetString()));
            }

            string isbn = "";

            if (volumeInfo.TryGetProperty("industryIdentifiers", out var identifiers))
            {
                foreach (var identifier in identifiers.EnumerateArray())
                {
                    string type = identifier.GetProperty("type").GetString() ?? "";

                    if (type == "ISBN_13" || (type == "ISBN_10" && isbn == ""))
                    {
                        isbn = identifier.GetProperty("identifier").GetString() ?? "";
                    }

                    if (type == "ISBN_13")
                        break;
                }
            }

            int year = 0;

            if (volumeInfo.TryGetProperty("publishedDate", out var dateElement))
            {
                string date = dateElement.GetString() ?? "";

                if (date.Length >= 4)
                    int.TryParse(date.Substring(0, 4), out year);
            }

            int pages = volumeInfo.TryGetProperty("pageCount", out var pagesElement)
                ? pagesElement.GetInt32()
                : 0;

            string description = volumeInfo.TryGetProperty("description", out var descriptionElement)
                ? descriptionElement.GetString() ?? ""
                : "";

            string cover = "";

            if (volumeInfo.TryGetProperty("imageLinks", out var imageLinks) &&
                imageLinks.TryGetProperty("thumbnail", out var coverElement))
            {
                cover = coverElement.GetString() ?? "";
            }

            List<string> categories = new();

            if (volumeInfo.TryGetProperty("categories", out var categoryElement))
            {
                categories = categoryElement.EnumerateArray()
                    .Select(c => c.GetString() ?? "")
                    .ToList();
            }

            return new BookDetail
            {
                Title = title,
                Author = author,
                ISBN = isbn,
                PublishedYear = year,
                PageCount = pages,
                Description = description,
                //CoverUrl = cover,
                CoverUrl = NormalizeImageUrl(cover),
                Categories = categories
            };
        }

        public async Task<List<BookSearchResult>> SearchBooksAsync(string query)
        {
            var books = new List<BookSearchResult>();

            if (string.IsNullOrWhiteSpace(query))
                return books;

            //string url = $"{API_URL}?q={Uri.EscapeDataString(query)}";
            string url = $"{API_URL}?q={Uri.EscapeDataString(query)}&key={ApiSettings.GoogleBooksApiKey}";

            HttpResponseMessage response = await httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            using JsonDocument document = JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty("items", out JsonElement items))
                return books;

            foreach (JsonElement item in items.EnumerateArray())
            {
                JsonElement volumeInfo = item.GetProperty("volumeInfo");

                string title = volumeInfo.TryGetProperty("title", out var titleElement)
                    ? titleElement.GetString() ?? "Sin título"
                    : "Sin título";

                string author = "Desconocido";

                if (volumeInfo.TryGetProperty("authors", out var authors))
                {
                    author = string.Join(", ",
                        authors.EnumerateArray().Select(a => a.GetString()));
                }

                string thumbnail = "";

                if (volumeInfo.TryGetProperty("imageLinks", out var imageLinks) &&
                imageLinks.TryGetProperty("thumbnail", out var thumbnailElement))
                {
                    thumbnail = thumbnailElement.GetString() ?? "";

                    // Convertir HTTP a HTTPS
                    /*thumbnail = thumbnail.Replace(
                        "http://",
                        "https://",
                        StringComparison.OrdinalIgnoreCase);*/
                    thumbnail = NormalizeImageUrl(thumbnailElement.GetString());
                }

                books.Add(new BookSearchResult
                {
                    Id = item.GetProperty("id").GetString() ?? "",
                    Title = title,
                    Author = author,
                    ThumbnailUrl = thumbnail
                });
            }

            return books;
        }

        private static string NormalizeImageUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return string.Empty;

            return url.Replace(
                "http://",
                "https://",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
