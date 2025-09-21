using System;
using System.Globalization;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Digite um texto:");
        string texto = Console.ReadLine();

        int buracos = ContarBuracos(texto);

        Console.WriteLine($"O texto possui {buracos} buracos.");
    }
    static int ContarBuracos(string texto)
    {
        var buracosPorLetra = new Dictionary<char, int>
        {
            {'A', 1}, {'D', 1}, {'O', 1}, {'P', 1}, {'Q', 1}, {'R', 1},
            {'a', 1}, {'d', 1}, {'o', 1}, {'p', 1}, {'q', 1},
            {'e', 1}, {'g', 1},
            {'B', 2}, {'b', 2}
        };

        string textoNormalizado = RemoverAcentos(texto);
        int totalBuracos = textoNormalizado
            .Where(c => buracosPorLetra.ContainsKey(c))
            .Sum(c => buracosPorLetra[c]);

        return totalBuracos;
    }

    static string RemoverAcentos(string texto)
    {
        string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
        return new string(textoNormalizado
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray());
    }
}