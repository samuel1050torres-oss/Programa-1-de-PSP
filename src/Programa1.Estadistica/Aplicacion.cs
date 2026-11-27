using System;
using System.IO;
using Programa1.Estadistica.Dominio;
using Programa1.Estadistica.Infraestructura;
using Programa1.Estadistica.Presentacion;

namespace Programa1.Estadistica;

/// <summary>
/// Coordina la ejecución del programa.
/// </summary>
public static class Aplicacion
{
    private const int Exito = 0;
    private const int ErrorDatos = 1;

    /// <summary>
    /// Ejecuta el flujo principal del sistema.
    /// </summary>
    public static int Ejecutar(
        string[] args,
        TextReader entrada,
        TextWriter salida)
    {
        ConsolaUI interfaz = new ConsolaUI(
            entrada, salida);

        interfaz.MostrarEncabezado();

        string ruta = args.Length > 0
            ? args[0]
            : interfaz.PedirRuta();

        try
        {
            ListaEnlazada datos =
                LectorArchivoNumeros.Leer(ruta);

            ResultadoEstadistico resultado =
                CalculadoraEstadistica.Calcular(datos);

            interfaz.MostrarResultado(resultado);

            return Exito;
        }
        catch (Exception ex) when (EsErrorEsperado(ex))
        {
            interfaz.MostrarError(ObtenerMensaje(ex));

            return ErrorDatos;
        }
    }

    private static bool EsErrorEsperado(Exception ex)
    {
        return ex is DatosInvalidosException
            or DatosInsuficientesException
            or IOException
            or UnauthorizedAccessException
            or ArgumentException;
    }

    private static string ObtenerMensaje(Exception ex)
    {
        if (ex is DatosInvalidosException
            or DatosInsuficientesException)
        {
            return ex.Message;
        }

        return "No se pudo leer el archivo. " +
               "Verifique la ruta y los permisos de acceso.";
    }
}