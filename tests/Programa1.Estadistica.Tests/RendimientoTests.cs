using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Globalization;
using Xunit;
using Programa1.Estadistica.Dominio;
using Programa1.Estadistica.Infraestructura;

namespace Programa1.Estadistica.Tests;

public class RendimientoTests
{
    [Fact]
    public void Procesar100000Datos_MenosDeUnSegundo()
    {
        const int cantidad = 100000;

        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllLines(ruta,
                Enumerable.Range(1, cantidad)
                    .Select(n => n.ToString(
                        CultureInfo.InvariantCulture)));

            Stopwatch cronometro = Stopwatch.StartNew();

            ListaEnlazada datos =
                LectorArchivoNumeros.Leer(ruta);

            var resultado =
                CalculadoraEstadistica.Calcular(datos);

            cronometro.Stop();

            Assert.Equal(cantidad, resultado.Cantidad);
            Assert.Equal(50000.5, resultado.Media, 2);

            Assert.True(
                cronometro.ElapsedMilliseconds < 1000,
                $"Tiempo empleado: " +
                $"{cronometro.ElapsedMilliseconds} ms");
        }
        finally
        {
            File.Delete(ruta);
        }
    }
}