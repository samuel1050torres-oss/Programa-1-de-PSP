using System.Collections;
using System.Collections.Generic;

namespace Programa1.Estadistica.Dominio;

/// <summary>
/// Lista enlazada de números reales.
/// </summary>
public class ListaEnlazada : IEnumerable<double>
{
    private Nodo? primero;
    private Nodo? ultimo;

    public int Cantidad { get; private set; }

    public bool EstaVacia => Cantidad == 0;

    /// <summary>
    /// Agrega un número al final de la lista.
    /// </summary>
    public void Agregar(double valor)
    {
        Nodo nuevoNodo = new Nodo(valor);

        if (ultimo == null)
        {
            primero = nuevoNodo;
        }
        else
        {
            ultimo.Siguiente = nuevoNodo;
        }

        ultimo = nuevoNodo;
        Cantidad++;
    }

    /// <summary>
    /// Permite recorrer los valores de la lista.
    /// </summary>
    public IEnumerator<double> GetEnumerator()
    {
        Nodo? actual = primero;

        while (actual != null)
        {
            yield return actual.Valor;
            actual = actual.Siguiente;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}