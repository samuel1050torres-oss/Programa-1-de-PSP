using System.IO;
using System.Globalization;
using Programa1.Estadistica.Dominio;

namespace Programa1.Estadistica.Presentacion;

/// <summary>
/// Gestiona la interacción con el usuario.
/// </summary>
public class ConsolaUI
{
    private readonly TextReader entrada;
    private readonly TextWriter salida;

    public ConsolaUI(
        TextReader entrada,
        TextWriter salida)
    {
        this.entrada = entrada;
        this.salida = salida;
    }

    /// <summary>
    /// Muestra el encabezado del programa.
    /// </summary>
    public void MostrarEncabezado()
    {
        salida.WriteLine(
            "==================================");

        salida.WriteLine(" PSP0 - PROGRAMA 1");

        salida.WriteLine(
            " Media y desviación estándar");

        salida.WriteLine(
            "==================================");

        salida.WriteLine();
    }

    /// <summary>
    /// Solicita la ruta del archivo.
    /// </summary>
    public string PedirRuta()
    {
        salida.WriteLine(
            "Ingrese la ruta del archivo:");

        return entrada.ReadLine()?.Trim() ?? "";
    }

    /// <summary>
    /// Muestra los resultados estadísticos.
    /// </summary>
    public void MostrarResultado(
        ResultadoEstadistico resultado)
    {
        salida.WriteLine();

        salida.WriteLine(
            $"Cantidad de datos : {resultado.Cantidad}");

        salida.WriteLine(
            "Media             : " +
            resultado.Media.ToString(
                "F2", CultureInfo.InvariantCulture));

        salida.WriteLine(
            "Desv. estándar    : " +
            resultado.DesviacionEstandar.ToString(
                "F2", CultureInfo.InvariantCulture));

        salida.WriteLine();

        salida.WriteLine(
            "Proceso finalizado correctamente.");
    }

    /// <summary>
    /// Muestra un mensaje de error.
    /// </summary>
    public void MostrarError(string mensaje)
    {
        salida.WriteLine();
        salida.WriteLine($"ERROR: {mensaje}");
    }
}