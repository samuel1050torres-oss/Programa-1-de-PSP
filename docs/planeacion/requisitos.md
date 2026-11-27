1. Requisitos funcionales (RF)
ID	Nombre	Descripción	Criterio de aceptación
RF-01	Lectura de datos	El sistema deberá leer números reales desde un archivo de texto (.txt), con un número por línea.	El sistema deberá leer correctamente los 10 valores de cada columna del Assignment Kit e ignorar las líneas vacías.
RF-02	Almacenamiento de datos	El sistema deberá almacenar los números leídos en una lista enlazada de implementación propia.	La lista enlazada deberá conservar el orden de los números ingresados y registrar correctamente la cantidad de elementos almacenados.
RF-03	Cálculo de la media	El sistema deberá calcular la media aritmética de los números almacenados.	El sistema deberá obtener una media de 550.60 para la primera columna y 60.32 para la segunda, con una tolerancia de ±0.01.
RF-04	Cálculo de la desviación estándar	El sistema deberá calcular la desviación estándar muestral utilizando la fórmula con denominador n − 1.	El sistema deberá obtener una desviación estándar de 572.03 para la primera columna y 62.26 para la segunda, con una tolerancia de ±0.01.
RF-05	Visualización de resultados	El sistema deberá mostrar la cantidad de datos, la media y la desviación estándar mediante la consola.	La consola deberá mostrar los tres resultados debidamente identificados, presentando la media y la desviación estándar con dos decimales.
RF-06	Validación de datos	El sistema deberá detectar archivos inexistentes, archivos vacíos, valores no numéricos y cantidades insuficientes de datos.	Ante cualquiera de estos errores, el sistema deberá mostrar un mensaje en español y devolver un código de salida 1. Si existe un valor no numérico, deberá indicar la línea correspondiente.
RF-07	Ingreso de la ruta del archivo	El sistema deberá permitir recibir la ruta del archivo como argumento o solicitarla mediante la consola.	El usuario deberá poder ejecutar el programa proporcionando la ruta como argumento. Si no proporciona ninguna ruta, el sistema deberá solicitarla por consola.

Estos requisitos corresponden a la tabla 5 de la página 11 de la guía. Guia_PSP0_Programa1_Modelo.docx

2. Requisitos no funcionales (RNF)
ID	Nombre	Descripción	Criterio de aceptación
RNF-01	Compatibilidad	El sistema deberá desarrollarse como una aplicación de consola en C# utilizando .NET 9.	La aplicación deberá compilarse y ejecutarse correctamente en Windows y Linux mediante el comando dotnet run.
RNF-02	Independencia regional	El sistema deberá interpretar los números decimales independientemente de la configuración regional del equipo.	Con la configuración regional de Colombia (es-CO), el sistema deberá interpretar el valor 15.0 como 15 y no como 150.
RNF-03	Exactitud numérica	El sistema deberá garantizar la precisión de los cálculos matemáticos realizados.	Los resultados obtenidos deberán presentar una diferencia máxima de 0.01 respecto a los resultados esperados del Assignment Kit.
RNF-04	Mantenibilidad	El sistema deberá contar con una arquitectura en capas y cumplir un estándar de codificación.	El código deberá estar organizado por responsabilidades, tener métodos de máximo 30 líneas y compilar sin advertencias.
RNF-05	Usabilidad	El sistema deberá proporcionar mensajes claros, comprensibles y en español.	Cada mensaje de error deberá indicar la causa del problema y la acción que debe realizar el usuario para solucionarlo.
RNF-06	Rendimiento	El sistema deberá procesar grandes cantidades de datos de manera eficiente.	El sistema deberá procesar 100.000 datos en un tiempo inferior a un segundo.
RNF-07	Pruebas automatizadas	El sistema deberá contar con pruebas automatizadas utilizando xUnit.	El proyecto de pruebas deberá cubrir los requisitos RF-01 a RF-06 y los requisitos RNF-02, RNF-03 y RNF-06.
RNF-08	Control de versiones	El desarrollo del sistema deberá gestionarse mediante Git.	El repositorio deberá contar con al menos un commit al finalizar cada una de las seis fases de PSP0.