using System;

namespace Programa1.Estadistica.Infraestructura;

/// <summary>
/// Excepción generada por datos inválidos.
/// </summary>
public class DatosInvalidosException : Exception
{
    public int Linea { get; }

    public DatosInvalidosException(
        string mensaje,
        int linea = 0)
        : base(mensaje)
    {
        Linea = linea;
    }
}