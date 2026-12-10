using Microsoft.Maui.Graphics;

namespace ProyectoFinal_BibliotecaPersonal.Drawables
{
    public class ReadingProgressDrawable : IDrawable
    {
        public int ReadBooks { get; set; }

        public int UnreadBooks { get; set; }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float x = 10;
            float y = 18;
            float width = Math.Max(0, dirtyRect.Width - 20);
            float barHeight = 28;

            if (width <= 0)
                return;

            Color primary = GetThemeColor(
                "PrimaryLight", "PrimaryDark", Colors.SaddleBrown);

            Color secondary = GetThemeColor(
                "SecondaryLight", "SecondaryDark", Colors.Chocolate);

            Color surface = GetThemeColor(
                "SurfaceLight", "SurfaceDark", Colors.Bisque);

            Color textColor = GetThemeColor(
                "PrimaryLight", "PrimaryDark", Colors.SaddleBrown);

            int total = ReadBooks + UnreadBooks;

            if (total == 0)
            {
                canvas.FontColor = textColor;
                canvas.FontSize = 13;

                canvas.DrawString(
                    "Todavía no hay libros registrados.",
                    x, y, width, 45,
                    HorizontalAlignment.Center,
                    VerticalAlignment.Center);

                return;
            }

            // Fondo de la barra
            canvas.FillColor = surface;
            canvas.FillRectangle(x, y, width, barHeight);

            // Proporción de libros leídos
            float readWidth = width * ReadBooks / total;

            // Barra de libros leídos
            canvas.FillColor = primary;

            if (readWidth > 0)
                canvas.FillRectangle(x, y, readWidth, barHeight);

            // Barra de libros pendientes
            canvas.FillColor = secondary;

            float unreadWidth = width - readWidth;

            if (unreadWidth > 0)
            {
                canvas.FillRectangle(
                    x + readWidth,
                    y,
                    unreadWidth,
                    barHeight);
            }

            // Leyenda
            canvas.FontColor = textColor;
            canvas.FontSize = 12;

            canvas.DrawString(
                $"Leídos: {ReadBooks}",
                x,
                y + 43,
                width / 2,
                22,
                HorizontalAlignment.Left,
                VerticalAlignment.Center);

            canvas.DrawString(
                $"Pendientes: {UnreadBooks}",
                x + width / 2,
                y + 43,
                width / 2,
                22,
                HorizontalAlignment.Right,
                VerticalAlignment.Center);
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
