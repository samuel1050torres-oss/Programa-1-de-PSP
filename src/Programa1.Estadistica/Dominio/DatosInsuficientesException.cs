using System;

namespace Programa1.Estadistica.Dominio;

/// <summary>
/// Excepción generada cuando no hay suficientes datos.
/// </summary>
public class DatosInsuficientesException : Exception
{
    public DatosInsuficientesException(string mensaje)
        : base(mensaje)
    {
    }
}