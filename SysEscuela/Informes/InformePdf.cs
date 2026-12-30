using System.Globalization;
using SkiaSharp;
using SysEscuela.Modelos;

namespace SysEscuela.Informes;

/// <summary>Escribe la lista de alumnos en un PDF A4 horizontal, con las páginas que hagan falta.</summary>
public static class InformePdf
{
    private const float Ancho = 842, Alto = 595, Margen = 36, Letra = 9, Renglon = 12, Relleno = 5;

    private sealed record Columna(string Titulo, float Ancho, Func<Alumno, int, string> Valor);

    private static readonly Columna[] Columnas =
    [
        new("N.º", 30, (_, numero) => numero.ToString(CultureInfo.InvariantCulture)),
        new("Apellidos y nombres", 160, (a, _) => a.NombreDeLista),
        new("Edad", 36, (a, _) => a.Edad.ToString(CultureInfo.InvariantCulture)),
        new("Teléfono", 84, (a, _) => a.Telefono),
        new("Dirección", 150, (a, _) => a.Direccion),
        new("Email", 150, (a, _) => a.Email),
        new("Observaciones", 160, (a, _) => a.Observaciones),
    ];

    private sealed record Fila(string[][] Celdas, float Alto);

    /// <returns>El número de páginas escritas.</returns>
    public static int Escribir(
        Stream salida, IReadOnlyList<Alumno> alumnos, DateTime fecha, SKTypeface normal, SKTypeface negrita)
    {
        using var letra = new SKFont(normal, Letra);
        using var letraNegrita = new SKFont(negrita, Letra);
        using var letraTitulo = new SKFont(negrita, 18);
        using var tinta = new SKPaint { Color = new SKColor(0x1B, 0x25, 0x3B), IsAntialias = true };
        using var gris = new SKPaint { Color = new SKColor(0x55, 0x60, 0x78), IsAntialias = true };
        using var linea = new SKPaint { Color = new SKColor(0xB9, 0xCB, 0xE6), StrokeWidth = 0.75f };
        using var lineaRoja = new SKPaint { Color = new SKColor(0xD6, 0x45, 0x50), StrokeWidth = 1 };

        var paginas = Repartir(alumnos.Select((a, i) => Medir(a, i + 1, letra)).ToList());

        using var documento = SKDocument.CreatePdf(
            salida, new SKDocumentPdfMetadata { Title = "Informe de alumnos", Creation = fecha });

        for (var n = 0; n < paginas.Count; n++)
        {
            var lienzo = documento.BeginPage(Ancho, Alto);
            var y = Margen + 16;
            lienzo.DrawText("Informe de alumnos", Margen, y, SKTextAlign.Left, letraTitulo, tinta);
            var cuantos = alumnos.Count == 1 ? "1 alumno" : $"{alumnos.Count} alumnos";
            lienzo.DrawText($"{cuantos}, {fecha:dd/MM/yyyy}", Ancho - Margen, y, SKTextAlign.Right, letra, gris);

            y += 18;
            var arriba = y;
            var x = Margen;
            foreach (var columna in Columnas)
            {
                lienzo.DrawText(columna.Titulo, x + Relleno, y + 12, SKTextAlign.Left, letraNegrita, tinta);
                x += columna.Ancho;
            }
            y += 20;
            lienzo.DrawLine(Margen, y, Ancho - Margen, y, linea);

            foreach (var fila in paginas[n])
            {
                x = Margen;
                for (var c = 0; c < Columnas.Length; c++)
                {
                    for (var r = 0; r < fila.Celdas[c].Length; r++)
                        lienzo.DrawText(fila.Celdas[c][r], x + Relleno, y + Relleno + 9 + r * Renglon, SKTextAlign.Left, letra, tinta);
                    x += Columnas[c].Ancho;
                }
                y += fila.Alto;
                lienzo.DrawLine(Margen, y, Ancho - Margen, y, linea);
            }

            var margenRojo = Margen + Columnas[0].Ancho;
            lienzo.DrawLine(margenRojo, arriba, margenRojo, y, lineaRoja);
            lienzo.DrawText($"Página {n + 1} de {paginas.Count}", Ancho - Margen, Alto - 20, SKTextAlign.Right, letra, gris);
            documento.EndPage();
        }

        documento.Close();
        return paginas.Count;
    }

    private static Fila Medir(Alumno alumno, int numero, SKFont letra)
    {
        var celdas = Columnas
            .Select(c => Partir(c.Valor(alumno, numero), c.Ancho - 2 * Relleno, letra))
            .ToArray();
        return new Fila(celdas, celdas.Max(c => c.Length) * Renglon + 2 * Relleno);
    }

    private static List<List<Fila>> Repartir(List<Fila> filas)
    {
        const float disponible = Alto - (Margen + 16 + 18 + 20) - 40;
        var paginas = new List<List<Fila>> { new() };
        var usado = 0f;
        foreach (var fila in filas)
        {
            if (usado + fila.Alto > disponible && paginas[^1].Count > 0)
            {
                paginas.Add([]);
                usado = 0;
            }
            paginas[^1].Add(fila);
            usado += fila.Alto;
        }
        return paginas;
    }

    /// <summary>Parte un texto en renglones que caben en el ancho; corta las palabras demasiado largas.</summary>
    private static string[] Partir(string texto, float ancho, SKFont letra)
    {
        var renglones = new List<string>();
        var actual = "";
        foreach (var palabra in texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var resto = palabra;
            if (actual.Length > 0)
            {
                if (letra.MeasureText($"{actual} {resto}") <= ancho)
                {
                    actual = $"{actual} {resto}";
                    continue;
                }
                renglones.Add(actual);
            }
            while (letra.MeasureText(resto) > ancho)
            {
                var caben = resto.Length - 1;
                while (caben > 1 && letra.MeasureText(resto[..caben]) > ancho) caben--;
                renglones.Add(resto[..caben]);
                resto = resto[caben..];
            }
            actual = resto;
        }
        renglones.Add(actual);
        return renglones.ToArray();
    }
}
