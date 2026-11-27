# Resumen del plan del proyecto (PPS)

## 1. Información general

| Campo | Información |
|---|---|
| Aprendiz | Samuel Torres Acero |
| Institución | SENA |
| Programa de formación | Análisis y Desarrollo de Software |
| Proyecto | Programa 1 – Media y desviación estándar |
| Metodología | PSP0 |
| Lenguaje de programación | C# |
| Framework | .NET 9 |
| Entorno de desarrollo | Visual Studio Code |
| Herramienta de pruebas | xUnit |

## 2. Objetivo

Desarrollar una aplicación de consola que permita leer números reales desde archivos de texto, almacenarlos mediante una lista enlazada de implementación propia y calcular la media aritmética y la desviación estándar muestral, aplicando la metodología PSP0.

## 3. Resumen de tiempos

| Fase | Estimado (min) | Real (min) | Diferencia (min) | Variación |
|---|---:|---:|---:|---:|
| Planeación | 30 | 20 | -10 | -33,33 % |
| Diseño | 50 | 60 | +10 | +20,00 % |
| Código | 90 | 86 | -4 | -4,44 % |
| Compilación | 15 | 21 | +6 | +40,00 % |
| Pruebas | 60 | 25 | -35 | -58,33 % |
| Postmortem | 25 | 20 | -5 | -20,00 % |
| Subtotal | 270 | 232 | -38 | -14,07 % |
| Contingencia | 30 | — | — | — |
| **Total** | **300** | **232** | **-68** | **-22,67 %** |

## 4. Análisis de tiempos

El tiempo total estimado para el desarrollo del proyecto fue de 300 minutos, incluyendo 30 minutos de contingencia. El tiempo real empleado fue de 232 minutos, equivalente a 3 horas y 52 minutos.

Se obtuvo una reducción de 68 minutos frente al tiempo total planificado, correspondiente al 22,67 %.

La fase de Diseño superó la estimación en 10 minutos y la fase de Compilación en 6 minutos. Estas fases representan oportunidades de mejora para futuras estimaciones.

La fase de Pruebas presentó el mayor ahorro de tiempo, con una reducción de 35 minutos respecto a lo estimado.

## 5. Resumen del tamaño del software

| Indicador | Resultado |
|---|---:|
| Líneas de código del programa principal (LOC) | 226 |
| Clases del programa principal | 10 |
| Clases de pruebas automatizadas | 5 |
| Requisitos funcionales definidos | 7 |
| Requisitos no funcionales definidos | 8 |

El software fue desarrollado utilizando una arquitectura en capas, separando las responsabilidades de dominio, infraestructura, presentación y aplicación.

El conteo de líneas de código corresponde al programa principal, excluyendo archivos generados, líneas vacías, comentarios y llaves aisladas según el método de conteo utilizado.

## 6. Resumen de defectos registrados

| Fase | Defectos registrados |
|---|---:|
| Planeación | 0 |
| Diseño | 0 |
| Código | 0 |
| Compilación | 0 |
| Pruebas | 0 |
| Postmortem | 0 |
| **Total** | **0** |

Durante el desarrollo no se registraron defectos en PSP Tracker.

Se presentó una dificultad relacionada con la ubicación de los archivos de datos, la cual fue solucionada reorganizando la estructura del proyecto. Esta situación se incluyó en la propuesta de mejora del proceso (PIP).

## 7. Resultados de las pruebas

| Indicador | Resultado |
|---|---:|
| Pruebas automatizadas aprobadas | 21 |
| Herramienta utilizada | xUnit |
| Pruebas manuales | Realizadas |
| Evidencias de ejecución | Capturadas |

Las pruebas permitieron evaluar el almacenamiento de datos, el cálculo de la media aritmética, la desviación estándar muestral, la lectura de archivos, las validaciones y el rendimiento del sistema.

Los resultados obtenidos se encuentran documentados en la fase de Pruebas.

## 8. Indicadores del proceso

| Indicador | Resultado |
|---|---:|
| Tiempo total estimado | 300 minutos |
| Tiempo total real | 232 minutos |
| Ahorro de tiempo | 68 minutos |
| Variación frente al plan | -22,67 % |
| Productividad global | 58,45 LOC/hora |
| Densidad de defectos registrados | 0 defectos/KLOC |
| Sincronización con PSP Monitor | Pendiente |

## 9. Lecciones aprendidas

- La planeación permite organizar las actividades antes de iniciar el desarrollo.
- El diseño mediante diagramas UML facilita la implementación de las clases.
- La arquitectura en capas permite distribuir adecuadamente las responsabilidades del software.
- Las pruebas automatizadas facilitan la verificación de los resultados.
- Es importante comprobar la ubicación de los archivos antes de ejecutar el programa.
- El registro de tiempos permite identificar diferencias entre las estimaciones y el trabajo realizado.

## 10. Oportunidades de mejora

- Mejorar la estimación de tiempo de las fases de Diseño y Compilación.
- Implementar una lista de verificación de la estructura del proyecto.
- Verificar las rutas de los archivos antes de realizar las pruebas.
- Mantener actualizado el registro de tiempos y defectos en PSP Tracker.
- Utilizar los resultados de este proyecto como referencia para futuras estimaciones.

## 11. Conclusión

El desarrollo del Programa 1 permitió aplicar las seis fases de la metodología PSP0, fortaleciendo las habilidades de planeación, diseño, programación, compilación, pruebas y evaluación del proceso de desarrollo.

Se obtuvo una aplicación de consola organizada mediante una arquitectura en capas, con 226 líneas de código y 21 pruebas automatizadas aprobadas.

El proyecto presentó una reducción del 22,67 % respecto al tiempo total estimado. Los resultados obtenidos permiten identificar oportunidades de mejora y establecer una referencia para futuros proyectos de software.

Queda pendiente realizar y verificar la sincronización final con PSP Monitor.

## 12. Evidencias

![Conteo de líneas de código](evidencias/conteo_loc.png)

![Registro de tiempos PSP Tracker](evidencias/psp_tracker.png)

![Sincronización PSP Monitor](evidencias/psp_monitor.png)
