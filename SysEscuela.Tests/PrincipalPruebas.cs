using SysEscuela.Datos;
using SysEscuela.VistaModelos;

namespace SysEscuela.Tests;

public class PrincipalPruebas : ConBaseTemporal
{
    private static Renglon Buscar(PrincipalVistaModelo vm, string nombre) =>
        vm.Renglones.Single(r => r.Alumno.Nombre == nombre);

    [Fact]
    public void No_guarda_si_faltan_datos_y_marca_cada_campo()
    {
        var vm = new PrincipalVistaModelo(Repositorio);
        Campo? foco = null;
        vm.PedirFoco += c => foco = c;
        vm.Email.Valor = "mal";

        vm.GuardarCommand.Execute(null);

        Assert.Equal([vm.Nombre, vm.Apellido, vm.Edad, vm.Email], vm.Campos.Where(c => c.TieneError));
        Assert.Same(vm.Nombre, foco);
        Assert.True(vm.MensajeEsError);
        Assert.Empty(Repositorio.Listar());
    }

    [Fact]
    public void Guarda_sin_espacios_sobrantes_y_vacia_el_formulario()
    {
        var vm = new PrincipalVistaModelo(Repositorio);
        vm.Nombre.Valor = "  Ana ";
        vm.Apellido.Valor = "Ríos";
        vm.Edad.Valor = "11";

        vm.GuardarCommand.Execute(null);

        Assert.Equal("Ríos, Ana", Assert.Single(vm.Renglones).Alumno.NombreDeLista);
        Assert.All(vm.Campos, c => Assert.Equal("", c.Valor));
        Assert.Equal("1 alumno", vm.Cuenta);
    }

    [Fact]
    public void Edita_al_alumno_elegido()
    {
        var vm = VistaConEjemplo();
        vm.Seleccion = Buscar(vm, "Mateo");
        Assert.Equal("Editar alumno", vm.TituloFormulario);
        vm.Edad.Valor = "13";

        vm.GuardarCommand.Execute(null);

        Assert.Equal(13, Buscar(vm, "Mateo").Alumno.Edad);
        Assert.Equal(9, vm.Renglones.Count);
        Assert.False(vm.Editando);
        Assert.Null(vm.Seleccion);
    }

    [Fact]
    public void Eliminar_pregunta_antes()
    {
        var vm = VistaConEjemplo();
        vm.Seleccion = Buscar(vm, "Mateo");

        vm.EliminarCommand.Execute(null);
        vm.Dialogo!.Cancelar.Execute(null);
        Assert.Equal(9, Repositorio.Listar().Count);

        vm.EliminarCommand.Execute(null);
        vm.Dialogo!.Aceptar.Execute(null);
        Assert.Equal(8, Repositorio.Listar().Count);
        Assert.DoesNotContain(vm.Renglones, r => r.Alumno.Nombre == "Mateo");
        Assert.False(vm.HayDialogo);
    }

    [Fact]
    public void Cambiar_de_alumno_no_pierde_cambios_sin_preguntar()
    {
        var vm = VistaConEjemplo();
        vm.Seleccion = Buscar(vm, "Mateo");
        vm.Edad.Valor = "13";

        vm.Seleccion = Buscar(vm, "Camila");
        vm.Dialogo!.Cancelar.Execute(null);
        Assert.Equal(("13", "Mateo"), (vm.Edad.Valor, vm.Seleccion!.Alumno.Nombre));

        vm.Seleccion = Buscar(vm, "Camila");
        vm.Dialogo!.Aceptar.Execute(null);
        Assert.Equal(("11", "Camila"), (vm.Edad.Valor, vm.Nombre.Valor));
    }

    [Fact]
    public void Busca_sin_tildes_y_conserva_el_numero_de_orden()
    {
        var vm = VistaConEjemplo();

        vm.Busqueda = "nahui camila";
        var camila = Assert.Single(vm.Renglones);
        Assert.Equal(8, camila.Numero);
        Assert.Equal("1 de 9 alumnos", vm.Cuenta);

        vm.Busqueda = "nadie";
        Assert.True(vm.SinResultados);
    }

    [Fact]
    public void Buscar_mientras_se_edita_no_toca_el_formulario()
    {
        var vm = VistaConEjemplo();
        vm.Seleccion = Buscar(vm, "Mateo");
        vm.Edad.Valor = "13";

        vm.Busqueda = "camila";
        vm.Busqueda = "";

        Assert.Equal("13", vm.Edad.Valor);
        Assert.Equal("Mateo", vm.Seleccion!.Alumno.Nombre);
        Assert.False(vm.HayDialogo);
    }

    [Fact]
    public void Explica_el_problema_si_el_archivo_esta_danado()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Archivo)!);
        File.WriteAllText(Archivo, "esto no es una base de datos, solo texto suelto");

        var vm = new PrincipalVistaModelo(new RepositorioAlumnos(Archivo));

        Assert.True(vm.MensajeEsError);
        Assert.StartsWith("No se pudo leer los datos.", vm.Mensaje);
    }
}
