using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using SysEscuela.Datos;
using SysEscuela.Informes;
using SysEscuela.Tests;
using SysEscuela.VistaModelos;
using SysEscuela.Vistas;

[assembly: AvaloniaTestApplication(typeof(AplicacionDePrueba))]

namespace SysEscuela.Tests;

public static class AplicacionDePrueba
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseSkia()
        .WithInterFont()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

/// <summary>Abre la ventana de verdad, sin pantalla, y la usa con el teclado.</summary>
public class VentanaPruebas : ConBaseTemporal
{
    private static VentanaPrincipal Abrir(PrincipalVistaModelo vm)
    {
        var ventana = new VentanaPrincipal { DataContext = vm };
        ventana.Show();
        Dispatcher.UIThread.RunJobs();
        return ventana;
    }

    private static void Tecla(Window ventana, PhysicalKey tecla)
    {
        ventana.KeyPressQwerty(tecla, RawInputModifiers.None);
        ventana.KeyReleaseQwerty(tecla, RawInputModifiers.None);
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Registra_un_alumno_solo_con_el_teclado()
    {
        var vm = new PrincipalVistaModelo(Repositorio);
        var ventana = Abrir(vm);

        ventana.KeyTextInput("Ana");
        Tecla(ventana, PhysicalKey.Tab);
        ventana.KeyTextInput("Ríos");
        Tecla(ventana, PhysicalKey.Tab);
        ventana.KeyTextInput("11");
        Tecla(ventana, PhysicalKey.Enter);

        Assert.Equal("Ríos, Ana", Assert.Single(Repositorio.Listar()).NombreDeLista);
        Assert.Same(vm.Nombre, (ventana.FocusManager!.GetFocusedElement() as TextBox)?.DataContext);
        ventana.Close();
    }

    [AvaloniaFact]
    public void Escape_cierra_la_pregunta_sin_borrar()
    {
        var vm = VistaConEjemplo();
        var ventana = Abrir(vm);
        vm.Seleccion = vm.Renglones[0];
        vm.EliminarCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("DialogoCancelar", (ventana.FocusManager!.GetFocusedElement() as Control)?.Name);

        Tecla(ventana, PhysicalKey.Escape);

        Assert.False(vm.HayDialogo);
        Assert.True(vm.Editando);
        Assert.Equal(9, Repositorio.Listar().Count);
        ventana.Close();
    }

    [AvaloniaFact]
    public void El_informe_reparte_la_lista_en_paginas()
    {
        using var normal = VentanaPrincipal.CargarLetra("Regular");
        using var negrita = VentanaPrincipal.CargarLetra("Bold");
        var muchos = Enumerable.Range(0, 60).Select(i => AlumnosDeEjemplo.Lista[i % 9]).ToList();

        using var uno = new MemoryStream();
        using var varios = new MemoryStream();
        Assert.Equal(1, InformePdf.Escribir(uno, AlumnosDeEjemplo.Lista, DateTime.Now, normal, negrita));
        Assert.True(InformePdf.Escribir(varios, muchos, DateTime.Now, normal, negrita) > 1);
        Assert.Equal("%PDF"u8.ToArray(), uno.ToArray()[..4]);
    }
}
