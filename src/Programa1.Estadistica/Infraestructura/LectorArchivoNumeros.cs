using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using Programa1.Estadistica.Dominio;

namespace Programa1.Estadistica.Infraestructura;

/// <summary>
/// Lee números reales desde archivos de texto.
/// </summary>
public static class LectorArchivoNumeros
{
    /// <summary>
    /// Lee los números de un archivo.
    /// </summary>
    public static ListaEnlazada Leer(string ruta)
    {
        if (!File.Exists(ruta))
        {
            throw new DatosInvalidosException(
                "No se encontró el archivo. " +
                "Verifique la ruta ingresada.");
        }

        return LeerLineas(File.ReadLines(ruta));
    }

    /// <summary>
    /// Procesa las líneas del archivo.
    /// </summary>
    public static ListaEnlazada LeerLineas(
        IEnumerable<string> lineas)
    {
        ListaEnlazada datos = new ListaEnlazada();
        int numeroLinea = 0;

        foreach (string linea in lineas)
        {
            numeroLinea++;

            if (string.IsNullOrWhiteSpace(linea))
            {
                continue;
            }

            double valor = Convertir(linea, numeroLinea);

            datos.Agregar(valor);
        }

        if (datos.EstaVacia)
        {
            throw new DatosInvalidosException(
                "El archivo está vacío. " +
                "Agregue números al archivo.");
        }

        return datos;
    }

    /// <summary>
    /// Convierte una línea en un número real.
    /// </summary>
    private static double Convertir(
        string texto,
        int numeroLinea)
    {
        bool esValido = double.TryParse(
            texto,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double valor);

        if (!esValido || !double.IsFinite(valor))
        {
            throw new DatosInvalidosException(
                $"Línea {numeroLinea}: '{texto}' " +
                "no es un número real válido. " +
                "Corrija el valor.",
                numeroLinea);
        }

        return valor;
    }
}