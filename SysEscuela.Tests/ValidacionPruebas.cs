using SysEscuela.Modelos;

namespace SysEscuela.Tests;

public class ValidacionPruebas
{
    [Theory]
    [InlineData("1", true)]
    [InlineData(" 12 ", true)]
    [InlineData("120", true)]
    [InlineData("0", false)]
    [InlineData("121", false)]
    [InlineData("-5", false)]
    [InlineData("once", false)]
    [InlineData("11.5", false)]
    [InlineData("", false)]
    public void Edad(string valor, bool sirve) => Assert.Equal(sirve, Validacion.Edad(valor) is null);

    [Theory]
    [InlineData("", true)]
    [InlineData("900 000 001", true)]
    [InlineData("+51 (1) 555-0100", true)]
    [InlineData("12345", false)]
    [InlineData("llamar a mamá", false)]
    public void Telefono(string valor, bool sirve) => Assert.Equal(sirve, Validacion.Telefono(valor) is null);

    [Theory]
    [InlineData("", true)]
    [InlineData("ana@example.com", true)]
    [InlineData("ana", false)]
    [InlineData("ana@casa", false)]
    [InlineData("Ana <ana@example.com>", false)]
    public void Email(string valor, bool sirve) => Assert.Equal(sirve, Validacion.Email(valor) is null);
}
