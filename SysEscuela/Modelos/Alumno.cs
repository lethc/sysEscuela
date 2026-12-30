namespace SysEscuela.Modelos;

/// <summary>Un alumno del registro. Id vale 0 mientras no se ha guardado.</summary>
public sealed record Alumno(
    long Id,
    string Nombre,
    string Apellido,
    int Edad,
    string Telefono = "",
    string Direccion = "",
    string Email = "",
    string Observaciones = "")
{
    /// <summary>Como en una lista de clase: primero el apellido.</summary>
    public string NombreDeLista => $"{Apellido}, {Nombre}";
}
