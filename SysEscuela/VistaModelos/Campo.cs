using CommunityToolkit.Mvvm.ComponentModel;

namespace SysEscuela.VistaModelos;

/// <summary>Un campo del formulario: su texto, su límite y el error que se muestra debajo.</summary>
public sealed partial class Campo(string etiqueta, int maximo, Func<string, string?>? regla = null) : ObservableObject
{
    [ObservableProperty]
    public partial string Valor { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string? Error { get; set; }

    public string Etiqueta { get; } = etiqueta;
    public int Maximo { get; } = maximo;
    public bool TieneError => Error is not null;
    public string Limpio => Valor.Trim();

    public bool Validar()
    {
        Error = regla?.Invoke(Valor);
        return Error is null;
    }

    // El error desaparece en cuanto se corrige, pero no aparece mientras se escribe.
    partial void OnValorChanged(string value)
    {
        if (Error is not null) Validar();
    }
}
