using CommunityToolkit.Mvvm.Input;

namespace SysEscuela.VistaModelos;

/// <summary>Una pregunta que hay que responder antes de seguir.</summary>
public sealed class Dialogo(string titulo, string texto, string aceptar, string cancelar, Action alAceptar, Action alCancelar)
{
    public string Titulo { get; } = titulo;
    public string Texto { get; } = texto;
    public string TextoAceptar { get; } = aceptar;
    public string TextoCancelar { get; } = cancelar;
    public IRelayCommand Aceptar { get; } = new RelayCommand(alAceptar);
    public IRelayCommand Cancelar { get; } = new RelayCommand(alCancelar);
}
