using System.Globalization;
using Microsoft.Data.Sqlite;
using SysEscuela.Modelos;

namespace SysEscuela.Datos;

/// <summary>Guarda los alumnos en un archivo SQLite, que se crea solo la primera vez.</summary>
public sealed class RepositorioAlumnos
{
    private readonly string _conexion;

    public string Archivo { get; }

    /// <summary>No toca el disco: el archivo se crea al hacer la primera operación.</summary>
    public RepositorioAlumnos(string archivo)
    {
        Archivo = Path.GetFullPath(archivo);
        _conexion = new SqliteConnectionStringBuilder { DataSource = Archivo, Pooling = false }.ToString();
    }

    /// <summary>
    /// La carpeta de datos del usuario en cada sistema. La variable SYSESCUELA_DATOS permite usar otra.
    /// </summary>
    public static string ArchivoPredeterminado()
    {
        var carpeta = Environment.GetEnvironmentVariable("SYSESCUELA_DATOS");
        if (string.IsNullOrWhiteSpace(carpeta))
        {
            carpeta = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData,
                    Environment.SpecialFolderOption.Create),
                "SysEscuela");
        }

        return Path.Combine(carpeta, "escuela.db");
    }

    /// <summary>Todos los alumnos, en orden alfabético por apellido y nombre.</summary>
    public IReadOnlyList<Alumno> Listar()
    {
        using var conexion = Abrir();
        using var orden = conexion.CreateCommand();
        orden.CommandText =
            "SELECT id, nombre, apellido, edad, telefono, direccion, email, observaciones FROM Alumno";
        using var filas = orden.ExecuteReader();

        var alumnos = new List<Alumno>();
        while (filas.Read())
        {
            alumnos.Add(new Alumno(
                filas.GetInt64(0), filas.GetString(1), filas.GetString(2), filas.GetInt32(3),
                filas.GetString(4), filas.GetString(5), filas.GetString(6), filas.GetString(7)));
        }

        // SQLite no ordena bien las tildes ni la ñ, así que se ordena aquí.
        var comparador = StringComparer.Create(CultureInfo.GetCultureInfo("es"), ignoreCase: true);
        return alumnos
            .OrderBy(a => a.Apellido, comparador)
            .ThenBy(a => a.Nombre, comparador)
            .ThenBy(a => a.Id)
            .ToList();
    }

    /// <summary>Agrega el alumno y lo devuelve con su Id.</summary>
    public Alumno Agregar(Alumno alumno)
    {
        using var conexion = Abrir();
        return Agregar(conexion, null, alumno);
    }

    /// <summary>Agrega varios alumnos: o entran todos, o no entra ninguno.</summary>
    public void AgregarVarios(IEnumerable<Alumno> alumnos)
    {
        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction();
        foreach (var alumno in alumnos) Agregar(conexion, transaccion, alumno);
        transaccion.Commit();
    }

    /// <summary>Devuelve false si el alumno ya no existe.</summary>
    public bool Actualizar(Alumno alumno)
    {
        using var conexion = Abrir();
        using var orden = conexion.CreateCommand();
        orden.CommandText = """
            UPDATE Alumno
            SET nombre = @nombre, apellido = @apellido, edad = @edad, telefono = @telefono,
                direccion = @direccion, email = @email, observaciones = @observaciones
            WHERE id = @id
            """;
        orden.Parameters.AddWithValue("@id", alumno.Id);
        PonerDatos(orden, alumno);
        return orden.ExecuteNonQuery() == 1;
    }

    /// <summary>Devuelve false si el alumno ya no existe.</summary>
    public bool Eliminar(long id)
    {
        using var conexion = Abrir();
        using var orden = conexion.CreateCommand();
        orden.CommandText = "DELETE FROM Alumno WHERE id = @id";
        orden.Parameters.AddWithValue("@id", id);
        return orden.ExecuteNonQuery() == 1;
    }

    private static Alumno Agregar(SqliteConnection conexion, SqliteTransaction? transaccion, Alumno alumno)
    {
        using var orden = conexion.CreateCommand();
        orden.Transaction = transaccion;
        orden.CommandText = """
            INSERT INTO Alumno (nombre, apellido, edad, telefono, direccion, email, observaciones)
            VALUES (@nombre, @apellido, @edad, @telefono, @direccion, @email, @observaciones)
            RETURNING id
            """;
        PonerDatos(orden, alumno);
        return alumno with { Id = (long)orden.ExecuteScalar()! };
    }

    private static void PonerDatos(SqliteCommand orden, Alumno alumno)
    {
        orden.Parameters.AddWithValue("@nombre", alumno.Nombre);
        orden.Parameters.AddWithValue("@apellido", alumno.Apellido);
        orden.Parameters.AddWithValue("@edad", alumno.Edad);
        orden.Parameters.AddWithValue("@telefono", alumno.Telefono);
        orden.Parameters.AddWithValue("@direccion", alumno.Direccion);
        orden.Parameters.AddWithValue("@email", alumno.Email);
        orden.Parameters.AddWithValue("@observaciones", alumno.Observaciones);
    }

    private SqliteConnection Abrir()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Archivo)!);
        var conexion = new SqliteConnection(_conexion);
        try
        {
            conexion.Open();
            using var orden = conexion.CreateCommand();
            orden.CommandText = """
                CREATE TABLE IF NOT EXISTS Alumno (
                    id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre        TEXT    NOT NULL,
                    apellido      TEXT    NOT NULL,
                    edad          INTEGER NOT NULL,
                    telefono      TEXT    NOT NULL DEFAULT '',
                    direccion     TEXT    NOT NULL DEFAULT '',
                    email         TEXT    NOT NULL DEFAULT '',
                    observaciones TEXT    NOT NULL DEFAULT ''
                )
                """;
            orden.ExecuteNonQuery();
            return conexion;
        }
        catch
        {
            conexion.Dispose();
            throw;
        }
    }
}
