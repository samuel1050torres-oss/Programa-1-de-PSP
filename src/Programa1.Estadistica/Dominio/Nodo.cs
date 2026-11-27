namespace Programa1.Estadistica.Dominio;

/// <summary>
/// Representa un nodo de la lista enlazada.
/// </summary>
public class Nodo
{
    public double Valor { get; }

    public Nodo? Siguiente { get; set; }

    public Nodo(double valor)
    {
        Valor = valor;
        Siguiente = null;
    }
}