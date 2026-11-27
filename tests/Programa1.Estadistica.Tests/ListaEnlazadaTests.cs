using Xunit;
using Programa1.Estadistica.Dominio;

namespace Programa1.Estadistica.Tests;

public class ListaEnlazadaTests
{
    [Fact]
    public void ListaNueva_DebeEstarVacia()
    {
        ListaEnlazada lista = new ListaEnlazada();

        Assert.True(lista.EstaVacia);
        Assert.Equal(0, lista.Cantidad);
    }

    [Fact]
    public void Agregar_DebeAumentarCantidad()
    {
        ListaEnlazada lista = new ListaEnlazada();

        lista.Agregar(10);
        lista.Agregar(20);
        lista.Agregar(30);

        Assert.Equal(3, lista.Cantidad);
    }

    [Fact]
    public void Lista_DebeConservarOrden()
    {
        ListaEnlazada lista = new ListaEnlazada();

        lista.Agregar(10);
        lista.Agregar(20);
        lista.Agregar(30);

        double[] esperado = { 10, 20, 30 };

        Assert.Equal(esperado, lista);
    }
}