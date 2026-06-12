# ServiciosWeb.S09

Proyecto de ejemplo para la práctica de estructuras condicionales.

Instrucciones básicas:

1. Abrir una terminal en la carpeta `sem9-10\ServiciosWeb.S09`.
2. Ejecutar:

```powershell
dotnet restore
dotnet run
```

3. Abrir en el navegador `https://localhost:PUERTO/index.html` (usar el puerto indicado por `dotnet run`).

---

## Práctica Semana 10 - Bucles 

### III. Cómo ejecutar

Desde PowerShell, en la carpeta del proyecto:

```powershell
dotnet restore
dotnet run
```

Abrir en el navegador: `https://localhost:PUERTO/indexS10.html` (usar el puerto mostrado por `dotnet run`).

`PREGUNTAS = sem9-10`
### IV. Preguntas 
`PREGUNTAS = sem9`
1. ¿Qué estructura repetitiva uso en cada endpoint? ¿Por qué?

- **tabla-multiplicar:** Se utilizó `for` porque se conoce exactamente la cantidad de repeticiones (del 1 al 12 para generar la tabla).
- **sumar-numeros:** Se utilizó `for` porque se necesita recorrer los números desde 1 hasta `n` para realizar la suma.
- **numeros-pares:** Se utilizó `for` porque se conoce el rango de números a recorrer y se puede incrementar de 2 en 2.
- **factorial:** Se utilizó `for` porque se debe multiplicar todos los números desde 1 hasta `n`.
- **validar-acceso:** Se utilizó `do while` porque el proceso debe ejecutarse al menos una vez antes de validar si el acceso fue concedido.
- **lista-productos:** Se utilizó `foreach` porque permite recorrer fácilmente una colección o lista de productos.
- **fibonacci:** Se utilizó `for` porque se conoce la cantidad de términos que se desea generar.

2. ¿Para qué sirve `IActionResult` y `Ok()`?

- `IActionResult` es el tipo de retorno utilizado en los controladores de ASP.NET Core para devolver diferentes respuestas HTTP, como `Ok()`, `NotFound()`, `BadRequest()` o `Unauthorized()`.
- `Ok()` devuelve una respuesta HTTP 200 (Éxito), indicando que la solicitud fue procesada correctamente y puede incluir datos como resultado.

3. ¿Cómo se consume una API desde JavaScript?

- Una API se consume mediante la función `fetch()`, que permite realizar solicitudes HTTP a una URL y obtener la respuesta.
- Generalmente se procesa la respuesta en formato JSON utilizando `response.json()` y luego se muestran los datos en la página web.


`PREGUNTAS = sem10`
1. ¿Qué diferencia hay entre `while` y `do while`?

- `while(cond)` verifica la condición antes de ejecutar el bloque. Si la condición es falsa desde el inicio, el bloque no se ejecuta ni una sola vez.
- `do { ... } while(cond);` ejecuta el bloque al menos una vez y luego verifica la condición para repetir.

2. ¿Cuándo usar `for` en lugar de `while`?

- Usar `for` cuando conoces de antemano cuántas repeticiones necesitas (por ejemplo, 10 iteraciones). `for` pone la variable de control, la condición y el incremento en una sola línea, lo que facilita la lectura.

3. ¿Para qué sirve `foreach`?

- `foreach` sirve para recorrer colecciones (listas, arreglos) sin necesidad de usar índices. Es más seguro y claro cuando no necesitas modificar el índice.

4. ¿Qué pasa si la condición de un `while` nunca es falsa?

- Se crea un bucle infinito y la aplicación quedará bloqueada realizando esa tarea hasta que se detenga manualmente o ocurra un fallo. Siempre hay que asegurar que la condición cambie en algún momento.

5. ¿Qué dificultades tuvo al implementar los bucles?

- Respuesta orientada a principiantes: al principio puede confundir cuándo detener el bucle (condición), manejar el tamaño de números (por ejemplo el factorial crece rápido) y elegir el bucle más claro para cada situación.

-