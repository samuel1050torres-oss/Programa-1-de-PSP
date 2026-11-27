using System;

namespace Programa1.Estadistica;

/// <summary>
/// Punto de entrada del programa.
/// </summary>
public static class Program
{
    public static int Main(string[] args)
    {
        return Aplicacion.Ejecutar(
            args,
            Console.In,
            Console.Out);
    }
}