using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.Sqlite;
using SysEscuela.Datos;
using SysEscuela.Modelos;

namespace SysEscuela.VistaModelos;

/// <summary>Un renglón de la lista, con el número de orden del alumno en toda la lista.</summary>
public sealed record Renglon(int Numero, Alumno Alumno);

public sealed partial class PrincipalVistaModelo : ObservableObject
{
    private readonly RepositorioAlumnos _repositorio;
    private List<Renglon> _todos = [];
    private Alumno? _enEdicion;
    private bool _reconstruyendo;

    public PrincipalVistaModelo(RepositorioAlumnos repositorio)
    {
        _repositorio = repositorio;
        Campos = [Nombre, Apellido, Edad, Telefono, Email, Direccion, Observaciones];
        Intentar("leer los datos", Recargar);
    }

    public Campo Nombre { get; } = new("Nombre", 50, v => Validacion.Obligatorio(v, "Escribe el nombre."));
    public Campo Apellido { get; } = new("Apellido", 50, v => Validacion.Obligatorio(v, "Escribe el apellido."));
    public Campo Edad { get; } = new("Edad", 3, Validacion.Edad);
    public Campo Telefono { get; } = new("Teléfono (opcional)", 20, Validacion.Telefono);
    public Campo Email { get; } = new("Email (opcional)", 150, Validacion.Email);
    public Campo Direccion { get; } = new("Dirección (opcional)", 150);
    public Campo Observaciones { get; } = new("Observaciones (opcional)", 300);
    public IReadOnlyList<Campo> Campos { get; }

    public ObservableCollection<Renglon> Renglones { get; } = [];
    public IReadOnlyList<Alumno> Alumnos => _todos.Select(r => r.Alumno).ToList();

    [ObservableProperty] public partial string Busqueda { get; set; } = "";
    [ObservableProperty] public partial Renglon? Seleccion { get; set; }
    [ObservableProperty] public partial string Mensaje { get; set; } = "";
    [ObservableProperty] public partial bool MensajeEsError { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayDialogo))]
    public partial Dialogo? Dialogo { get; set; }

    public bool HayDialogo => Dialogo is not null;
    public bool Editando => _enEdicion is not null;
    public string TituloFormulario => Editando ? "Editar alumno" : "Nuevo alumno";
    public string TextoGuardar => Editando ? "Guardar cambios" : "Guardar alumno";
    public string TextoCancelar => Editando ? "Cancelar" : "Limpiar";
    public bool HayAlumnos => _todos.Count > 0;
    public bool SinAlumnos => !HayAlumnos;
    public bool SinResultados => HayAlumnos && Renglones.Count == 0;

    public string Cuenta
    {
        get
        {
            var total = _todos.Count == 1 ? "1 alumno" : $"{_todos.Count} alumnos";
            return Renglones.Count == _todos.Count ? total : $"{Renglones.Count} de {total}";
        }
    }

    /// <summary>Avisa a la ventana de qué campo debe recibir el foco.</summary>
    public event Action<Campo>? PedirFoco;

    private Alumno Escrito => new(
        _enEdicion?.Id ?? 0, Nombre.Limpio, Apellido.Limpio,
        int.TryParse(Edad.Limpio, out var edad) ? edad : 0,
        Telefono.Limpio, Direccion.Limpio, Email.Limpio, Observaciones.Limpio);

    private bool HayCambios => _enEdicion is null
        ? Campos.Any(c => c.Limpio.Length > 0)
        : Escrito != _enEdicion;

    [RelayCommand]
    private void Guardar()
    {
        // Se validan todos, para mostrar todos los errores a la vez.
        var malos = Campos.Where(c => !c.Validar()).ToList();
        if (malos.Count > 0)
        {
            Avisar(malos.Count == 1 ? "Revisa el campo marcado." : $"Revisa los {malos.Count} campos marcados.", esError: true);
            PedirFoco?.Invoke(malos[0]);
            return;
        }

        var alumno = Escrito;
        var editando = Editando;
        Intentar("guardar el alumno", () =>
        {
            if (editando)
            {
                if (!_repositorio.Actualizar(alumno))
                {
                    Recargar();
                    Avisar("Ese alumno ya no está en la lista.", esError: true);
                    return;
                }
            }
            else
            {
                _repositorio.Agregar(alumno);
            }

            // Se quita la búsqueda para que el alumno guardado quede a la vista.
            Busqueda = "";
            Recargar();
            Vaciar();
            Avisar(editando ? $"Cambios guardados: {alumno.NombreDeLista}." : $"Alumno guardado: {alumno.NombreDeLista}.");
            PedirFoco?.Invoke(Nombre);
        });
    }

    [RelayCommand]
    private void Nuevo() => SiSePuedeDescartar(() =>
    {
        Vaciar();
        Avisar("");
        PedirFoco?.Invoke(Nombre);
    }, () => { });

    [RelayCommand]
    private void Eliminar()
    {
        if (_enEdicion is not { } alumno) return;
        Dialogo = new Dialogo(
            "¿Eliminar a este alumno?",
            $"Se borrarán los datos de {alumno.Nombre} {alumno.Apellido}. No se puede deshacer.",
            "Eliminar", "Cancelar",
            () =>
            {
                Dialogo = null;
                Intentar("eliminar el alumno", () =>
                {
                    _repositorio.Eliminar(alumno.Id);
                    Recargar();
                    Vaciar();
                    Avisar($"Alumno eliminado: {alumno.NombreDeLista}.");
                });
            },
            () => Dialogo = null);
    }

    [RelayCommand]
    private void CargarEjemplo() => Intentar("cargar los alumnos de ejemplo", () =>
    {
        _repositorio.AgregarVarios(AlumnosDeEjemplo.Lista);
        Recargar();
        Avisar($"Se agregaron {AlumnosDeEjemplo.Lista.Count} alumnos inventados.");
    });

    [RelayCommand]
    private void QuitarBusqueda() => Busqueda = "";

    public void Avisar(string texto, bool esError = false)
    {
        MensajeEsError = esError;
        Mensaje = texto;
    }

    /// <summary>Hace algo que usa el disco y, si falla, lo explica en vez de cerrar el programa.</summary>
    public void Intentar(string que, Action accion)
    {
        try
        {
            accion();
        }
        catch (Exception e) when (e is SqliteException or IOException or UnauthorizedAccessException)
        {
            Avisar($"No se pudo {que}. {e.Message}", esError: true);
        }
    }

    partial void OnBusquedaChanged(string value) => Filtrar();

    partial void OnSeleccionChanged(Renglon? oldValue, Renglon? newValue)
    {
        if (_reconstruyendo || newValue is null || newValue.Alumno.Id == _enEdicion?.Id) return;
        SiSePuedeDescartar(() => Abrir(newValue.Alumno), DevolverSeleccion);
    }

    private void SiSePuedeDescartar(Action seguir, Action volver)
    {
        if (!HayCambios)
        {
            seguir();
            return;
        }

        Dialogo = new Dialogo(
            "¿Descartar lo que escribiste?",
            "El formulario tiene datos sin guardar.",
            "Descartar", "Seguir editando",
            () => { Dialogo = null; seguir(); },
            () => { Dialogo = null; volver(); });
    }

    private void Abrir(Alumno alumno)
    {
        _enEdicion = alumno;
        Nombre.Valor = alumno.Nombre;
        Apellido.Valor = alumno.Apellido;
        Edad.Valor = alumno.Edad.ToString(CultureInfo.InvariantCulture);
        Telefono.Valor = alumno.Telefono;
        Direccion.Valor = alumno.Direccion;
        Email.Valor = alumno.Email;
        Observaciones.Valor = alumno.Observaciones;
        foreach (var campo in Campos) campo.Error = null;
        Avisar("");
        AvisarFormulario();
    }

    private void Vaciar()
    {
        _enEdicion = null;
        foreach (var campo in Campos)
        {
            campo.Error = null;
            campo.Valor = "";
        }
        DevolverSeleccion();
        AvisarFormulario();
    }

    /// <summary>La fila marcada vuelve a ser la del alumno que está en el formulario.</summary>
    private void DevolverSeleccion() =>
        Seleccion = _enEdicion is null ? null : Renglones.FirstOrDefault(r => r.Alumno.Id == _enEdicion.Id);

    private void AvisarFormulario()
    {
        OnPropertyChanged(nameof(Editando));
        OnPropertyChanged(nameof(TituloFormulario));
        OnPropertyChanged(nameof(TextoGuardar));
        OnPropertyChanged(nameof(TextoCancelar));
    }

    private void Recargar()
    {
        _todos = _repositorio.Listar().Select((a, i) => new Renglon(i + 1, a)).ToList();
        if (_todos.Count == 0) Busqueda = ""; // sin alumnos, el buscador no se ve
        Filtrar();
        OnPropertyChanged(nameof(HayAlumnos));
        OnPropertyChanged(nameof(SinAlumnos));
    }

    private void Filtrar()
    {
        var palabras = Busqueda.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        _reconstruyendo = true;
        Renglones.Clear();
        foreach (var renglon in _todos.Where(r => palabras.All(p => Contiene(r.Alumno, p)))) Renglones.Add(renglon);
        DevolverSeleccion();
        _reconstruyendo = false;
        OnPropertyChanged(nameof(Cuenta));
        OnPropertyChanged(nameof(SinResultados));
    }

    /// <summary>Busca sin distinguir mayúsculas ni tildes.</summary>
    private static bool Contiene(Alumno a, string palabra) =>
        new[] { a.Nombre, a.Apellido, a.Telefono, a.Direccion, a.Email, a.Observaciones }.Any(texto =>
            CultureInfo.InvariantCulture.CompareInfo.IndexOf(
                texto, palabra, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0);
}
