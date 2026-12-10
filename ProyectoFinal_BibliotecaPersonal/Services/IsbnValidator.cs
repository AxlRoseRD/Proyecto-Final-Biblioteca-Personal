using System.Linq;

namespace ProyectoFinal_BibliotecaPersonal.Services
{
    public static class IsbnValidator
    {
        // NORMALIZAR ISBN
        public static string Normalize(string? isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return string.Empty;

            return new string(
                isbn.Where(c =>
                    !char.IsWhiteSpace(c) && c != '-')
                .ToArray()
            ).ToUpperInvariant();
        }

        // VALIDAR ISBN-10 O ISBN-13
        public static bool IsValid(string? isbn)
        {
            string normalized = Normalize(isbn);

            // ISBN opcional
            if (normalized.Length == 0)
                return true;

            return normalized.Length switch
            {
                10 => ValidateIsbn10(normalized),
                13 => ValidateIsbn13(normalized),
                _ => false
            };
        }

        // VALIDAR ISBN-10
        private static bool ValidateIsbn10(string isbn)
        {
            int sum = 0;

            for (int i = 0; i < 9; i++)
            {
                if (isbn[i] < '0' || isbn[i] > '9')
                    return false;

                sum += (isbn[i] - '0') * (10 - i);
            }

            int checkDigit;

            if (isbn[9] == 'X')
            {
                checkDigit = 10;
            }
            else if (isbn[9] >= '0' && isbn[9] <= '9')
            {
                checkDigit = isbn[9] - '0';
            }
            else
            {
                return false;
            }

            sum += checkDigit;

            return sum % 11 == 0;
        }

        // VALIDAR ISBN-13
        private static bool ValidateIsbn13(string isbn)
        {
            if (!isbn.StartsWith("978") &&
                !isbn.StartsWith("979"))
                        {
                            return false;
                        }

            int sum = 0;

            for (int i = 0; i < 12; i++)
            {
                if (isbn[i] < '0' || isbn[i] > '9')
                    return false;

                int digit = isbn[i] - '0';

                sum += digit * (i % 2 == 0 ? 1 : 3);
            }

            if (isbn[12] < '0' || isbn[12] > '9')
                return false;

            int expectedCheckDigit = (10 - (sum % 10)) % 10;

            return isbn[12] - '0' == expectedCheckDigit;
        }
    }
}
