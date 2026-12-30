# SysEscuela

Programa de escritorio para registrar estudiantes. Hecho en C# con Avalonia y SQLite, para Windows, Linux y macOS.

![Se registra un alumno, aparece en su lugar de la lista, se busca a otro escribiendo «nahui» y se elimina después de confirmar](demo.gif)

## Qué hace

- Registra, edita y elimina alumnos: nombre, apellido, edad, teléfono, email, dirección y observaciones.
- Ordena la lista por apellido y numera a cada alumno, como en una lista de clase.
- Busca en todos los datos sin importar mayúsculas ni tildes: «nahui» encuentra a «Ñahui».
- Revisa los datos antes de guardar y pregunta antes de eliminar o de descartar cambios.
- Genera un informe en PDF, listo para imprimir.

![Informe en PDF con la lista de alumnos](informe.png)

Los alumnos de las imágenes son inventados.

## Cómo ejecutarlo

Necesitas el [SDK de .NET](https://dotnet.microsoft.com/download) 10 o posterior.

```bash
git clone https://github.com/lethc/sysEscuela.git
cd sysEscuela
dotnet run --project SysEscuela
```

No hace falta instalar una base de datos: el archivo se crea solo. Si la lista está vacía, el botón «Cargar alumnos de ejemplo» agrega personas inventadas para probar.

Para crear un programa que funcione sin instalar .NET, cambia `win-x64` por tu sistema (`linux-x64`, `osx-arm64`):

```bash
dotnet publish SysEscuela -c Release -r win-x64 --self-contained -o publicado
```

## Dónde se guardan los datos

En el archivo `escuela.db`, dentro de la carpeta de datos del usuario:

| Sistema | Carpeta |
| --- | --- |
| Windows | `%LOCALAPPDATA%\SysEscuela` |
| Linux | `~/.local/share/SysEscuela` |
| macOS | `~/Library/Application Support/SysEscuela` |

Para usar otra carpeta, indícala en la variable de entorno `SYSESCUELA_DATOS`.

El archivo no está cifrado y el programa no pide contraseña: cualquiera que use tu cuenta de la computadora puede ver los datos.

## Pruebas

```bash
dotnet test
```

Son 36: cubren la base de datos, las validaciones, el informe y el uso de la ventana con el teclado.

## Cómo está organizado

| Carpeta | Contenido |
| --- | --- |
| `SysEscuela/Modelos` | El alumno y las reglas de cada campo |
| `SysEscuela/Datos` | La base de datos SQLite y los alumnos de ejemplo |
| `SysEscuela/VistaModelos` | Lo que hace la ventana, sin depender de cómo se ve |
| `SysEscuela/Vistas` | La ventana |
| `SysEscuela/Informes` | El informe en PDF |
| `SysEscuela.Tests` | Las pruebas |

## Versión original

La primera versión, de abril de 2023, usaba Windows Forms y SQL Server y solo funcionaba en Windows. Sigue en el historial de Git.
