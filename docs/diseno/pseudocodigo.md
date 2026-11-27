INICIO

    Mostrar encabezado del programa

    SI existe argumento de entrada ENTONCES
        ruta ← argumento de entrada
    SINO
        Solicitar ruta del archivo
        Leer ruta
    FIN SI

    Intentar
        datos ← LeerArchivo(ruta)

        SI datos.Cantidad < 2 ENTONCES
            Generar error de datos insuficientes
        FIN SI

        media ← Media(datos)
        desviacion ← DesviacionEstandar(datos)

        Mostrar cantidad de datos
        Mostrar media con dos decimales
        Mostrar desviacion con dos decimales

        RETORNAR 0

    Capturar error
        Mostrar mensaje de error
        RETORNAR 1
    FIN Intentar

FIN

FUNCIÓN LeerArchivo(ruta)

    SI el archivo no existe ENTONCES
        Generar error de archivo inexistente
    FIN SI

    Crear lista enlazada
    numeroLinea ← 0

    PARA CADA linea EN archivo

        numeroLinea ← numeroLinea + 1

        SI linea no está vacía ENTONCES

            SI linea es un número real válido ENTONCES
                valor ← Convertir linea a real
                Agregar valor a la lista
            SINO
                Generar error indicando numeroLinea
            FIN SI

        FIN SI

    FIN PARA

    SI lista está vacía ENTONCES
        Generar error de archivo vacío
    FIN SI

    RETORNAR lista

FIN FUNCIÓN

PROCEDIMIENTO Agregar(valor)

    nuevoNodo ← Crear Nodo(valor)
    nuevoNodo.Siguiente ← NULO

    SI ultimo es NULO ENTONCES
        primero ← nuevoNodo
    SINO
        ultimo.Siguiente ← nuevoNodo
    FIN SI

    ultimo ← nuevoNodo
    cantidad ← cantidad + 1

FIN PROCEDIMIENTO

FUNCIÓN Media(datos)

    SI datos.Cantidad = 0 ENTONCES
        Generar error de datos insuficientes
    FIN SI

    suma ← 0.0

    PARA CADA valor EN datos
        suma ← suma + valor
    FIN PARA

    media ← suma / datos.Cantidad

    RETORNAR media

FIN FUNCIÓN

FUNCIÓN DesviacionEstandar(datos)

    SI datos.Cantidad < 2 ENTONCES
        Generar error de datos insuficientes
    FIN SI

    media ← Media(datos)
    sumaCuadrados ← 0.0

    PARA CADA valor EN datos

        diferencia ← valor - media

        sumaCuadrados ← sumaCuadrados
                         + diferencia^2

    FIN PARA

    desviacion ← RAIZ(
        sumaCuadrados / (datos.Cantidad - 1)
    )

    RETORNAR desviacion

FIN FUNCIÓN