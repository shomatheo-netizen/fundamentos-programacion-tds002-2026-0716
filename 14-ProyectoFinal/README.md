# Inventario de un colmado

Aplicación de consola para registrar productos por código, consultar el inventario y controlar las entradas y salidas. El resumen muestra las unidades por categoría, el valor estimado del inventario y los productos con cinco unidades o menos.

El inventario comienza vacío y los datos se mantienen en memoria durante la ejecución. Los precios se ingresan en pesos dominicanos y aceptan punto o coma decimal.

## Cómo ejecutarlo

Ejecuta el comando desde la raíz del repositorio con el SDK de .NET 10 instalado.

```powershell
dotnet run --project .\14-ProyectoFinal
```

## Demostración de cinco minutos

| Tiempo | Qué mostrar |
| --- | --- |
| 0:00–0:45 | Explica cómo el inventario identifica productos por código. Ejecuta el programa. |
| 0:45–1:45 | Con la opción 1 registra AT01, Arroz, categoría 1, precio 35 y 12 unidades. Registra BE02, Agua, categoría 2, precio 25 y 8 unidades. Muestra la tabla con la opción 2. |
| 1:45–2:45 | Con la opción 4 agrega 5 unidades a BE02. Con la opción 5 intenta retirar 20 unidades de AT01 y muestra el rechazo. Luego retira 8 unidades de AT01. |
| 2:45–3:30 | Busca AT01 con la opción 3. Con la opción 6 muestra el resumen. Debe indicar 17 unidades, RD$ 465.00 de valor y 4 unidades de arroz. |
| 3:30–5:00 | Abre el código. Explica el do-while del menú, el while de la búsqueda, el for que imprime las categorías, la lista de productos y el arreglo de totales por categoría. Muestra dónde se validan las existencias antes de modificarlas. |

## Capturas de una ejecución

Las imágenes reproducen la salida capturada del programa y las entradas usadas en la prueba.

**Registro de un producto**

![Registro del arroz con código AT01](capturas/01-registro.png)

**Inventario tras un ingreso y un retiro**

![Tabla con cuatro unidades de arroz y trece de agua](capturas/02-inventario.png)

**Resumen y alerta de existencias bajas**

![Resumen de diecisiete unidades y alerta de existencias bajas de arroz](capturas/03-resumen.png)
