using System;
using System.IO;
using Xunit;

namespace Programa1.Estadistica.Tests;

public class AplicacionTests
{
    [Fact]
    public void Ejecutar_ArchivoValido_MuestraResultados()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllLines(ruta,
                new[] { "2", "4", "6" });

            using var entrada = new StringReader("");
            using var salida = new StringWriter();

            int codigo = Aplicacion.Ejecutar(
                new[] { ruta }, entrada, salida);

            Assert.Equal(0, codigo);
            Assert.Contains("Cantidad de datos : 3",
                salida.ToString());
            Assert.Contains("Media             : 4.00",
                salida.ToString());
            Assert.Contains("Desv. estándar    : 2.00",
                salida.ToString());
        }
        finally
        {
            File.Delete(ruta);
        }
    }

    [Fact]
    public void Ejecutar_ArchivoInexistente_MuestraError()
    {
        using var entrada = new StringReader("");
        using var salida = new StringWriter();

        string ruta = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid() + ".txt");

        int codigo = Aplicacion.Ejecutar(
            new[] { ruta }, entrada, salida);

        Assert.Equal(1, codigo);
        Assert.Contains("ERROR", salida.ToString());
        Assert.Contains("No se encontró el archivo",
            salida.ToString());
    }

    [Fact]
    public void Ejecutar_SinArgumentos_SolicitaRuta()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllLines(ruta,
                new[] { "10", "20", "30" });

            using var entrada = new StringReader(ruta);
            using var salida = new StringWriter();

            int codigo = Aplicacion.Ejecutar(
                Array.Empty<string>(), entrada, salida);

            Assert.Equal(0, codigo);
            Assert.Contains("Ingrese la ruta del archivo",
                salida.ToString());
        }
        finally
        {
            File.Delete(ruta);
        }
    }

    [Fact]
    public void Ejecutar_DatosInsuficientes_MuestraError()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllText(ruta, "10");

            using var entrada = new StringReader("");
            using var salida = new StringWriter();

            int codigo = Aplicacion.Ejecutar(
                new[] { ruta }, entrada, salida);

            Assert.Equal(1, codigo);
            Assert.Contains("ERROR", salida.ToString());
            Assert.Contains("al menos 2 datos",
                salida.ToString());
        }
        finally
        {
            File.Delete(ruta);
        }
    }
}