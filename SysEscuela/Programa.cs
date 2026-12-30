using Avalonia;

namespace SysEscuela;

internal static class Programa
{
    [STAThread]
    public static void Main(string[] argumentos) =>
        ConstruirAvalonia().StartWithClassicDesktopLifetime(argumentos);

    // También lo usa la vista previa del editor.
    public static AppBuilder ConstruirAvalonia() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
