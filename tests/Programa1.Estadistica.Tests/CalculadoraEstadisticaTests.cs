using Xunit;
using Programa1.Estadistica.Dominio;

namespace Programa1.Estadistica.Tests;

public class CalculadoraEstadisticaTests
{
    private ListaEnlazada CrearLista(params double[] valores)
    {
        ListaEnlazada lista = new ListaEnlazada();

        foreach (double valor in valores)
        {
            lista.Agregar(valor);
        }

        return lista;
    }

    [Fact]
    public void Media_DebeSerCorrecta()
    {
        var datos = CrearLista(2, 4, 6);

        double resultado = CalculadoraEstadistica.Media(datos);

        Assert.Equal(4.0, resultado, 2);
    }

    [Fact]
    public void Desviacion_DebeSerCorrecta()
    {
        var datos = CrearLista(2, 4, 6);

        double resultado =
            CalculadoraEstadistica.DesviacionEstandar(datos);

        Assert.Equal(2.0, resultado, 2);
    }

    [Fact]
    public void Columna1_ResultadosCorrectos()
    {
        var datos = CrearLista(
            160, 591, 114, 229, 230,
            270, 128, 1657, 624, 1503);

        var resultado = CalculadoraEstadistica.Calcular(datos);

        Assert.Equal(10, resultado.Cantidad);
        Assert.InRange(resultado.Media, 550.59, 550.61);
        Assert.InRange(resultado.DesviacionEstandar,
            572.02, 572.04);
    }

    [Fact]
    public void Columna2_ResultadosCorrectos()
    {
        var datos = CrearLista(
            15.0, 69.9, 6.5, 22.4, 28.4,
            65.9, 19.4, 198.7, 38.8, 138.2);

        var resultado = CalculadoraEstadistica.Calcular(datos);

        Assert.Equal(10, resultado.Cantidad);
        Assert.InRange(resultado.Media, 60.31, 60.33);
        Assert.InRange(resultado.DesviacionEstandar,
            62.25, 62.27);
    }

    [Fact]
    public void Media_ListaVacia_GeneraError()
    {
        var datos = new ListaEnlazada();

        Assert.Throws<DatosInsuficientesException>(
            () => CalculadoraEstadistica.Media(datos));
    }

    [Fact]
    public void Desviacion_UnSoloDato_GeneraError()
    {
        var datos = CrearLista(10);

        Assert.Throws<DatosInsuficientesException>(
            () => CalculadoraEstadistica.DesviacionEstandar(datos));
    }
}