# Propuesta de mejora del proceso (PIP)

## Proyecto
Programa 1 – Media y desviación estándar.

## Metodología
PSP0.

## PIP-01: Verificación de la estructura del proyecto

**Problema identificado:**

Durante la ejecución del programa se presentó un error al intentar leer los archivos de texto, debido a que la carpeta de datos se encontraba dentro del proyecto de código fuente y no en la raíz del repositorio.

**Causa:**

No se verificó la ubicación de los archivos de datos antes de ejecutar el programa.

**Solución aplicada:**

Se corrigió la ubicación de la carpeta de datos para que coincidiera con la estructura definida durante el diseño.

**Propuesta de mejora:**

Implementar una lista de verificación de la estructura de carpetas y archivos antes de iniciar la fase de compilación y pruebas.

**Meta:**

Verificar el 100 % de las rutas y archivos requeridos antes de ejecutar el programa, evitando errores relacionados con su ubicación.

**Beneficio esperado:**

Reducir el tiempo dedicado a corregir problemas de configuración y organización de archivos en futuros proyectos.