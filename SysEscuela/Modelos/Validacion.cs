using System.Net.Mail;

namespace SysEscuela.Modelos;

/// <summary>Reglas de cada campo. Devuelven el mensaje de error, o null si el valor sirve.</summary>
public static class Validacion
{
    public const int EdadMinima = 1;
    public const int EdadMaxima = 120;

    public static string? Obligatorio(string valor, string mensaje) =>
        string.IsNullOrWhiteSpace(valor) ? mensaje : null;

    public static string? Edad(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return "Escribe la edad.";
        return int.TryParse(valor.Trim(), out var edad) && edad is >= EdadMinima and <= EdadMaxima
            ? null
            : $"Escribe un número entre {EdadMinima} y {EdadMaxima}.";
    }

    public static string? Telefono(string valor)
    {
        valor = valor.Trim();
        if (valor.Length == 0) return null;
        var soloPermitidos = valor.All(c => char.IsAsciiDigit(c) || c is ' ' or '+' or '-' or '(' or ')');
        return soloPermitidos && valor.Count(char.IsAsciiDigit) >= 6
            ? null
            : "Escribe al menos 6 números, sin letras.";
    }

    public static string? Email(string valor)
    {
        valor = valor.Trim();
        if (valor.Length == 0) return null;
        return MailAddress.TryCreate(valor, out var correo)
               && correo.Address == valor
               && correo.Host.Contains('.')
            ? null
            : "Escribe un correo como nombre@ejemplo.com.";
    }
}
