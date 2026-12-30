using SysEscuela.Datos;
using SysEscuela.Modelos;

namespace SysEscuela.Tests;

public class RepositorioPruebas : ConBaseTemporal
{
    private static readonly Alumno Ana = new(0, "Ana", "Ríos", 11, "900 000 001", "Jr. Uno 1", "ana@example.com", "Nota");

    [Fact]
    public void Crea_el_archivo_y_empieza_vacio()
    {
        Assert.Empty(Repositorio.Listar());
        Assert.True(File.Exists(Archivo));
    }

    [Fact]
    public void Lo_guardado_sigue_ahi_al_volver_a_abrir()
    {
        var guardada = Repositorio.Agregar(Ana);

        Assert.True(guardada.Id > 0);
        Assert.Equal([guardada], new RepositorioAlumnos(Archivo).Listar());
    }

    [Fact]
    public void Actualiza_solo_al_alumno_indicado()
    {
        var ana = Repositorio.Agregar(Ana);
        var otra = Repositorio.Agregar(Ana with { Apellido = "Zapata" });

        Assert.True(Repositorio.Actualizar(ana with { Edad = 12 }));
        Assert.Equal([ana with { Edad = 12 }, otra], Repositorio.Listar());
    }

    [Fact]
    public void Elimina_y_avisa_si_ya_no_existia()
    {
        var ana = Repositorio.Agregar(Ana);

        Assert.True(Repositorio.Eliminar(ana.Id));
        Assert.False(Repositorio.Eliminar(ana.Id));
        Assert.False(Repositorio.Actualizar(ana));
    }

    [Fact]
    public void Ordena_por_apellido_con_tildes_y_enie()
    {
        foreach (var apellido in new[] { "Ñahui", "Zea", "Álvarez", "Navarro", "Benites", "Oré" })
            Repositorio.Agregar(Ana with { Apellido = apellido });

        Assert.Equal(["Álvarez", "Benites", "Navarro", "Ñahui", "Oré", "Zea"], Repositorio.Listar().Select(a => a.Apellido));
    }

    [Fact]
    public void Guarda_comillas_como_texto_normal()
    {
        const string raro = "'); DROP TABLE Alumno; --";
        Repositorio.Agregar(Ana with { Observaciones = raro });

        Assert.Equal(raro, Assert.Single(Repositorio.Listar()).Observaciones);
    }
}
