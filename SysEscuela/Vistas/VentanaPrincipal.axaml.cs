using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;
using SysEscuela.Informes;
using SysEscuela.VistaModelos;

namespace SysEscuela.Vistas;

public partial class VentanaPrincipal : Window
{
    private PrincipalVistaModelo? _vm;

    public VentanaPrincipal()
    {
        InitializeComponent();
        Opened += (_, _) => Enfocar(_vm?.Nombre);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_vm is not null)
        {
            _vm.PedirFoco -= Enfocar;
            _vm.PropertyChanged -= AlCambiar;
        }

        _vm = DataContext as PrincipalVistaModelo;
        if (_vm is null) return;
        _vm.PedirFoco += Enfocar;
        _vm.PropertyChanged += AlCambiar;
    }

    private void AlCambiar(object? emisor, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(PrincipalVistaModelo.HayDialogo)) return;

        // Al abrir una pregunta, el foco va a la respuesta que no borra nada.
        if (_vm!.HayDialogo) Dispatcher.UIThread.Post(() => DialogoCancelar.Focus(), DispatcherPriority.Loaded);
        else Enfocar(_vm.Nombre);
    }

    private void Enfocar(Campo? campo) => Dispatcher.UIThread.Post(() =>
    {
        var caja = Formulario.GetVisualDescendants().OfType<TextBox>().FirstOrDefault(t => t.DataContext == campo);
        caja?.Focus();
        caja?.BringIntoView();
    }, DispatcherPriority.Loaded);

    private async void GenerarInforme(object? emisor, RoutedEventArgs e)
    {
        if (_vm is null) return;
        try
        {
            var archivo = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Guardar el informe",
                SuggestedFileName = $"informe-de-alumnos-{DateTime.Now:yyyy-MM-dd}",
                DefaultExtension = "pdf",
                FileTypeChoices = [FilePickerFileTypes.Pdf],
            });
            if (archivo is null) return;

            // Se prepara en memoria para no dejar un archivo a medias si algo falla.
            using var memoria = new MemoryStream();
            using var normal = CargarLetra("Regular");
            using var negrita = CargarLetra("Bold");
            InformePdf.Escribir(memoria, _vm.Alumnos, DateTime.Now, normal, negrita);
            memoria.Position = 0;
            await using (var salida = await archivo.OpenWriteAsync()) await memoria.CopyToAsync(salida);

            _vm.Avisar($"Informe guardado: {archivo.Name}.");
            await Launcher.LaunchFileAsync(archivo);
        }
        catch (Exception error)
        {
            _vm.Avisar($"No se pudo generar el informe. {error.Message}", esError: true);
        }
    }

    /// <summary>La misma letra de la ventana, para que el informe salga igual en todos los sistemas.</summary>
    public static SKTypeface CargarLetra(string grosor)
    {
        using var datos = AssetLoader.Open(new Uri($"avares://Avalonia.Fonts.Inter/Assets/Inter-{grosor}.ttf"));
        return SKTypeface.FromStream(datos);
    }
}
