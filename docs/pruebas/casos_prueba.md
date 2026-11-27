# Casos de prueba – Programa 1 PSP0

## Objetivo

Verificar el correcto funcionamiento del programa de cálculo de media aritmética y desviación estándar muestral, garantizando el cumplimiento de los requisitos funcionales y no funcionales establecidos durante la fase de planeación.

## Matriz de casos de prueba

| ID | Caso de prueba | Datos de entrada | Resultado esperado | Requisito |
|---|---|---|---|---|
| CP-01 | Lista nueva | Lista sin elementos | Cantidad igual a 0 | RF-02 |
| CP-02 | Agregar elementos | 10, 20, 30 | Cantidad igual a 3 | RF-02 |
| CP-03 | Orden de elementos | 10, 20, 30 | Conservar el orden original | RF-02 |
| CP-04 | Cálculo de media | 2, 4, 6 | Media igual a 4.00 | RF-03 |
| CP-05 | Cálculo de desviación | 2, 4, 6 | Desviación igual a 2.00 | RF-04 |
| CP-06 | Cálculo columna 1 | Datos del Assignment Kit | Media 550.60 y desviación 572.03 | RF-03, RF-04 |
| CP-07 | Cálculo columna 2 | Datos del Assignment Kit | Media 60.32 y desviación 62.26 | RF-03, RF-04 |
| CP-08 | Media sin datos | Lista vacía | Excepción de datos insuficientes | RF-06 |
| CP-09 | Desviación con un dato | 10 | Excepción de datos insuficientes | RF-06 |
| CP-10 | Lectura de datos válidos | 10, 20, 30 | Tres números almacenados | RF-01 |
| CP-11 | Lectura con líneas vacías | Números y líneas vacías | Ignorar las líneas vacías | RF-01 |
| CP-12 | Archivo vacío | Sin datos | Excepción de datos inválidos | RF-06 |
| CP-13 | Dato no numérico | 10, 20, abc | Error indicando la línea 3 | RF-06 |
| CP-14 | Archivo inexistente | Ruta inexistente | Excepción de datos inválidos | RF-06 |
| CP-15 | Configuración regional | 15.0, 69.9, 6.5 | Interpretación correcta de decimales | RNF-02 |
| CP-16 | Ejecución exitosa | Archivo con 2, 4, 6 | Resultados en consola y código 0 | RF-05 |
| CP-17 | Ejecución con ruta incorrecta | Archivo inexistente | Mensaje de error y código 1 | RF-06 |
| CP-18 | Ejecución sin argumentos | Ruta ingresada por consola | Solicitud de ruta y código 0 | RF-07 |
| CP-19 | Ejecución con un dato | Archivo con un número | Mensaje de error y código 1 | RF-06 |
| CP-20 | Rendimiento | 100.000 números | Procesamiento inferior a 1 segundo | RNF-06 |

## Herramientas utilizadas

- Visual Studio Code.
- C#.
- .NET 9.
- xUnit.
- Terminal PowerShell.
- PSP Tracker.

## Criterios de aprobación

- Todas las pruebas automatizadas deben aprobarse.
- Los resultados matemáticos deben cumplir la tolerancia de ±0.01.
- Los mensajes de error deben presentarse en español.
- El procesamiento de 100.000 datos debe realizarse en menos de un segundo.
- Los defectos encontrados deben registrarse en PSP Tracker.