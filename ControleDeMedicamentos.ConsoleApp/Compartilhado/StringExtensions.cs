using System.Globalization;

namespace ControleDeMedicamentos.ConsoleApp.Compartilhado;

public static class StringExtensions
{
    public static string ColorirString(this string texto, string corHex)
    {
        if (corHex.StartsWith('#'))
            corHex = corHex.TrimStart('#');

        int r = Convert.ToInt32(corHex[..2], 16);
        int g = Convert.ToInt32(corHex[2..4], 16);
        int b = Convert.ToInt32(corHex[4..6], 16);

        return $"\x1b[38;2;{r};{g};{b}m{texto}\x1b[0m";
    }

    public static string Capitalizar(this string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return texto;

        return char.ToUpper(texto[0], CultureInfo.CurrentCulture) + texto[1..];
    }
}

