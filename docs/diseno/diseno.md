# Diseño del Programa 1 – PSP0

## 1. Objetivo del diseño

Diseñar una aplicación de consola en C# que permita leer números reales desde archivos de texto, almacenarlos en una lista enlazada propia y calcular su media aritmética y desviación estándar muestral.

## 2. Arquitectura del sistema

El sistema utilizará una arquitectura en capas que permitirá separar las responsabilidades de cada componente, facilitando el mantenimiento, la reutilización del código y la ejecución de pruebas automatizadas.

Las capas del sistema serán:

- **Presentación:** responsable de la interacción con el usuario mediante la consola.
- **Aplicación:** responsable de coordinar la lectura de datos, los cálculos y la presentación de resultados.
- **Infraestructura:** responsable de leer los archivos de texto y validar su contenido.
- **Dominio:** responsable del almacenamiento mediante una lista enlazada y de los cálculos estadísticos.

## 3. Diseño de clases

El sistema estará compuesto por las clases Nodo, ListaEnlazada, CalculadoraEstadistica, ResultadoEstadistico, LectorArchivoNumeros, ConsolaUI, Aplicacion y Program.

También contará con las clases DatosInvalidosException y DatosInsuficientesException para gestionar los errores esperados durante la ejecución.

## 4. Diseño de la interfaz

La aplicación contará con una interfaz de consola que permitirá ingresar la ruta del archivo, visualizar la cantidad de datos procesados, la media aritmética y la desviación estándar.

Los resultados estadísticos se mostrarán con dos decimales y los mensajes de error estarán escritos en español.

## 5. Diseño de datos

El sistema utilizará archivos de texto plano (.txt), en los cuales cada línea contendrá un número real. Las líneas vacías serán ignoradas y los números decimales utilizarán el punto como separador.

Los datos serán almacenados temporalmente en una lista enlazada de implementación propia.

## 6. Base de datos

El sistema no requiere una base de datos, debido a que los datos se obtienen directamente de archivos de texto y se almacenan temporalmente en memoria durante la ejecución.

La implementación de una base de datos agregaría complejidad innecesaria y no aportaría al cumplimiento de los requisitos establecidos.

## 7. Manejo de errores

El sistema deberá controlar las siguientes situaciones:

- Archivo inexistente.
- Archivo vacío.
- Valores no numéricos.
- Cantidad insuficiente de datos.
- Formato numérico incorrecto.

En caso de error, el sistema mostrará un mensaje descriptivo que permita al usuario identificar y solucionar el problema.