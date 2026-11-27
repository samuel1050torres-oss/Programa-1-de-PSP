using System;
using System.IO;
using System.Globalization;
using Xunit;
using Programa1.Estadistica.Dominio;
using Programa1.Estadistica.Infraestructura;

namespace Programa1.Estadistica.Tests;

public class LectorArchivoNumerosTests
{
    [Fact]
    public void LeerLineas_DatosValidos()
    {
        string[] lineas = { "10", "20", "30" };

        ListaEnlazada datos =
            LectorArchivoNumeros.LeerLineas(lineas);

        Assert.Equal(3, datos.Cantidad);
        Assert.Equal(new double[] { 10, 20, 30 }, datos);
    }

    [Fact]
    public void LeerLineas_IgnoraLineasVacias()
    {
        string[] lineas = { "10", "", "20", " ", "30" };

        var datos = LectorArchivoNumeros.LeerLineas(lineas);

        Assert.Equal(3, datos.Cantidad);
    }

    [Fact]
    public void LeerLineas_ArchivoVacio_GeneraError()
    {
        string[] lineas = Array.Empty<string>();

        Assert.Throws<DatosInvalidosException>(
            () => LectorArchivoNumeros.LeerLineas(lineas));
    }

    [Fact]
    public void LeerLineas_DatoInvalido_GeneraError()
    {
        string[] lineas = { "10", "20", "abc" };

        var error = Assert.Throws<DatosInvalidosException>(
            () => LectorArchivoNumeros.LeerLineas(lineas));

        Assert.Equal(3, error.Linea);
        Assert.Contains("abc", error.Message);
    }

    [Fact]
    public void Leer_ArchivoInexistente_GeneraError()
    {
        string ruta = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid() + ".txt");

        Assert.Throws<DatosInvalidosException>(
            () => LectorArchivoNumeros.Leer(ruta));
    }

    [Fact]
    public void LeerLineas_CulturaColombiana_LeeDecimales()
    {
        CultureInfo culturaOriginal = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture =
                new CultureInfo("es-CO");

            string[] lineas = { "15.0", "69.9", "6.5" };

            var datos = LectorArchivoNumeros.LeerLineas(lineas);

            Assert.Equal(
                new double[] { 15.0, 69.9, 6.5 }, datos);
        }
        finally
        {
            CultureInfo.CurrentCulture = culturaOriginal;
        }
    }
}