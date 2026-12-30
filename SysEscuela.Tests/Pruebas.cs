using SysEscuela.Datos;
using SysEscuela.VistaModelos;

namespace SysEscuela.Tests;

/// <summary>Cada prueba usa su propia base de datos, en una carpeta temporal que se borra al terminar.</summary>
public abstract class ConBaseTemporal : IDisposable
{
    private readonly DirectoryInfo _carpeta = Directory.CreateTempSubdirectory("sysescuela-");

    protected string Archivo => Path.Combine(_carpeta.FullName, "datos", "escuela.db");
    protected RepositorioAlumnos Repositorio => field ??= new RepositorioAlumnos(Archivo);

    protected PrincipalVistaModelo VistaConEjemplo()
    {
        Repositorio.AgregarVarios(AlumnosDeEjemplo.Lista);
        return new PrincipalVistaModelo(Repositorio);
    }

    public void Dispose()
    {
        _carpeta.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }
}
