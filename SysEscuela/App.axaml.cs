using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SysEscuela.Datos;
using SysEscuela.Vistas;
using SysEscuela.VistaModelos;

namespace SysEscuela;

public class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime escritorio)
        {
            var repositorio = new RepositorioAlumnos(RepositorioAlumnos.ArchivoPredeterminado());
            escritorio.MainWindow = new VentanaPrincipal { DataContext = new PrincipalVistaModelo(repositorio) };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
