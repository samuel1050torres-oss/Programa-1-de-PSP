using System;

namespace Programa1.Estadistica.Dominio;

/// <summary>
/// Realiza los cálculos estadísticos.
/// </summary>
public static class CalculadoraEstadistica
{
    public const int MinimoParaDesviacion = 2;

    /// <summary>
    /// Calcula la media aritmética.
    /// </summary>
    public static double Media(ListaEnlazada datos)
    {
        if (datos.EstaVacia)
        {
            throw new DatosInsuficientesException(
                "No existen datos para calcular la media. " +
                "Agregue números al archivo.");
        }

        double suma = 0.0;

        foreach (double valor in datos)
        {
            suma += valor;
        }

        return suma / datos.Cantidad;
    }

    /// <summary>
    /// Calcula la desviación estándar muestral.
    /// </summary>
    public static double DesviacionEstandar(
        ListaEnlazada datos)
    {
        if (datos.Cantidad < MinimoParaDesviacion)
        {
            throw new DatosInsuficientesException(
                "Se necesitan al menos 2 datos. " +
                "Agregue más números al archivo.");
        }

        double media = Media(datos);
        double sumaCuadrados = 0.0;

        foreach (double valor in datos)
        {
            double diferencia = valor - media;

            sumaCuadrados += diferencia * diferencia;
        }

        return Math.Sqrt(
            sumaCuadrados / (datos.Cantidad - 1));
    }

    /// <summary>
    /// Obtiene todos los resultados estadísticos.
    /// </summary>
    public static ResultadoEstadistico Calcular(
        ListaEnlazada datos)
    {
        double media = Media(datos);

        double desviacion = DesviacionEstandar(datos);

        return new ResultadoEstadistico(
            datos.Cantidad,
            media,
            desviacion);
    }
}