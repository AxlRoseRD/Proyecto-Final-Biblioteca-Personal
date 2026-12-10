
using Microsoft.Maui.Graphics;
using ProyectoFinal_BibliotecaPersonal.Models;

namespace ProyectoFinal_BibliotecaPersonal.Drawables
{
    public class GenreDistributionDrawable : IDrawable
    {
        public List<GenreStatistic> Genres { get; set; } = new();

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            Color primary = GetThemeColor(
                "PrimaryLight", "PrimaryDark", Colors.SaddleBrown);

            Color secondary = GetThemeColor(
                "SecondaryLight", "SecondaryDark", Colors.Chocolate);

            Color textColor = primary;

            Color surface = GetThemeColor(
                "SurfaceLight", "SurfaceDark", Colors.Bisque);

            var genres = Genres
                .Where(g => g.Count > 0)
                .OrderByDescending(g => g.Count)
                .Take(7)
                .ToList();

            if (genres.Count == 0)
            {
                canvas.FontColor = textColor;
                canvas.FontSize = 13;

                canvas.DrawString(
                    "Todavía no hay datos por género.",
                    10, 10,
                    dirtyRect.Width - 20,
                    40,
                    HorizontalAlignment.Center,
                    VerticalAlignment.Center);

                return;
            }

            float labelWidth = Math.Min(
                135,
                dirtyRect.Width * 0.35f);

            float countWidth = 30;

            float barAreaWidth = Math.Max(
                0,
                dirtyRect.Width - labelWidth - countWidth - 20);

            float topMargin = 8;

            float rowHeight =
                (dirtyRect.Height - topMargin * 2) / genres.Count;

            float barHeight = Math.Min(18, rowHeight * 0.45f);

            int maxCount = Math.Max(
                1,
                genres.Max(g => g.Count));

            for (int i = 0; i < genres.Count; i++)
            {
                var genre = genres[i];

                float rowY = topMargin + i * rowHeight;

                // Nombre del género
                canvas.FontColor = textColor;
                canvas.FontSize = 11;

                string genreName = genre.Genre;

                if (genreName.Length > 17)
                    genreName = genreName.Substring(0, 14) + "...";

                canvas.DrawString(
                    genreName,
                    0,
                    rowY,
                    labelWidth,
                    rowHeight,
                    HorizontalAlignment.Left,
                    VerticalAlignment.Center);

                // Fondo de la barra
                float barX = labelWidth + 5;
                float barY = rowY + (rowHeight - barHeight) / 2;

                canvas.FillColor = surface;

                canvas.FillRectangle(
                    barX,
                    barY,
                    barAreaWidth,
                    barHeight);

                // Barra proporcional
                float valueWidth =
                    barAreaWidth * genre.Count / maxCount;

                canvas.FillColor = i == 0
                    ? primary
                    : secondary;

                if (valueWidth > 0)
                {
                    canvas.FillRectangle(
                        barX,
                        barY,
                        valueWidth,
                        barHeight);
                }

                // Cantidad de libros
                canvas.FontColor = textColor;

                canvas.DrawString(
                    genre.Count.ToString(),
                    barX + barAreaWidth + 5,
                    rowY,
                    countWidth,
                    rowHeight,
                    HorizontalAlignment.Center,
                    VerticalAlignment.Center);
            }
        }

        private static Color GetThemeColor(
            string lightKey,
            string darkKey,
            Color fallback)
        {
            var app = Application.Current;

            if (app == null)
                return fallback;

            string key = app.RequestedTheme == AppTheme.Dark
                ? darkKey
                : lightKey;

            return app.Resources.TryGetValue(key, out var value)
                   && value is Color color
                ? color
                : fallback;
        }
    }
}
