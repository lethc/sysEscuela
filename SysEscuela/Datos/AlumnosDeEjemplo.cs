using SysEscuela.Modelos;

namespace SysEscuela.Datos;

/// <summary>Personas inventadas para probar el programa.</summary>
public static class AlumnosDeEjemplo
{
    public static IReadOnlyList<Alumno> Lista { get; } =
    [
        new(0, "Valeria", "Quispe Rojas", 11, "900 000 101", "Jr. Las Retamas 120", "valeria@example.com", "Usa lentes; sentarla adelante"),
        new(0, "Mateo", "Álvarez Luna", 12, "900 000 102", "Av. Los Álamos 455", "mateo@example.com", "Delegado del aula"),
        new(0, "Camila", "Ñahui Torres", 11, "900 000 103", "Psje. El Sol 18", "camila@example.com"),
        new(0, "Thiago", "Benites Salas", 12, "900 000 104", "Jr. Progreso 301", "", "Alérgico al maní"),
        new(0, "Lucía", "Huamán Paredes", 10, "900 000 105", "Av. Principal 87", "lucia@example.com"),
        new(0, "Joaquín", "Castro Vidal", 12, "900 000 106", "Calle Los Pinos 9", "joaquin@example.com", "Sale temprano los viernes"),
        new(0, "Antonella", "Mendoza Ríos", 11, "900 000 107", "Jr. Unión 212", "antonella@example.com"),
        new(0, "Sebastián", "Flores Meza", 11, "900 000 108", "Av. Los Héroes 760", "sebastian@example.com"),
        new(0, "Ariana", "Díaz Campos", 10, "900 000 109", "Calle Real 54", "", "Lleva taller de música"),
    ];
}
