## Cuestiones UT3

- 1. De .cshtml a HTML. Explica qué le pasa a Surplus.cshtml desde que haces dotnet build hasta que el navegador recibe el HTML. Compila con dotnet build

- p:EmitCompilerGeneratedFiles=true, busca la clase generada para Status.cshtml y copia un WriteLiteral y un Write:

Tuve que hacer dotnet clean por qué no me generaba nada.

ASP.NET Core procesa los archivos .cshtml mediante el compilador Razor. Este transforma el código Razor y el HTML en código C#. Ese código después se compila y se incorpora a los archivos DLL de la aplicación. Cuando un usuario entra a la página, el servidor ejecuta ese código y genera el HTML final, que se envía al navegador para mostrarlo. [URL 🔗](http://asp.net)

¿de qué parte de tu .cshtml sale cada uno?

- El WriteLiteral para html y Write para valores dinámicos.

¿Por qué no hay ningún .cshtml dentro del contenedor? Por qué Razor los transforma en DLL y los compila antes de ejecutar la aplicación.

- 2. Tecnologías. Escribe la línea Precio de excedente: ... de tu página como se escribiría en PHP y en ASP clásico, y compárala con la tuya en Razor: ¿cómo marca cada una dónde empieza y dónde acaba el código?

En PHP utilizaremos <?= codigo ?> para introducir una expresión PHP dentro del HTML. En ASP utilizaremos <%= código %>.


## ¿Qué has ganado al pasar de los MapGet de UT2 a Razor Pages?

Hemos ganado organización y separación del código por lo que ganamos facilidad de mantenimiento y modificación de la aplicación.

Compara tu Program.cs de antes y de ahora.

Ahora delegamos parte del trabajo de los endpoints a Razor, aprovechó que no tengo limpio el proyecto para enseñar que lo comentado es lo de antes, ahora no hace falta meter el html como un string.

- 3. Etiquetas de código. Copia de tu proyecto un ejemplo de cada: expresión implícita, expresión explícita, bloque @{ }, @@ y comentario @* *@, junto con el HTML que genera cada uno (código fuente de la página).


## Expresión implícita

## ¿Por qué info@novaharvest.es no necesita @@ y

Porque en una dirección de correo la arroba está dentro de un texto y Razor la reconoce como parte del contenido.

- 4. Sintaxis. Haz estos dos cambios en Surplus.cshtml (y deshazlos después): escribe @Model.SurplusPrize en lugar de @Model.SurplusPrice, y escribe @Model.Surplus.PricePerKg * 0.7m en alguna línea. Copia lo que ocurre en cada caso (el error de dotnet build o el HTML generado). ¿Por qué el primero no compila y el segundo sí, aunque el resultado esté mal? ¿Cómo se corrige el segundo?

## @novaharvest sí?

No entiendo la parte de la multiplicación, no se si la propiedad tiene que estar bien o mal escrita, lo pongo como sale en el enunciado


No compila por que no tiene esa propiedad Prize

*El segundo compila porque si esta bien escrito, no entiendo a que se refiere la pregunta*

- 5. Efectos en el documento. Compara cómo se ve la nota del productor en pantalla y en el código fuente de /surplus. ¿Qué ha hecho Razor y por qué? Copia el elemento de los días y el botón en los escenarios A, C y D, y explica por qué a veces el atributo class o disabled no aparece.

Supongo que se refiere al html que se presenta en el navegador, básicamente Razor ha transformado el código usando caracteres especiales como las arrobas en entidades HTML. Sirve para transformar código “dinámico” en c# en estático para el navegador.

¿Qué podría pasar si usaras @Html.Raw y la nota la escribiera un usuario malintencionado?

Podría ejecutar código malicioso en el navegador por lo que podría hacer un ataque XSS.


Copia el elemento de los días y el botón en los escenarios A, C y D, y explica por qué a veces el atributo class o disabled no aparece.

El de los días ni idea de cual es, lo de los escenarios tampoco.

Lo de los escenario será esto supongo, en vez de hacerlo con un if en el html lo he hecho en código y mandó el string que toque, para hacerlo más fácil por si me toca modificarlo otra vez.

Pues no aparece disabled por el if ternario que pone el Disabled

- 6. Directivas. Haz una tabla con cada directiva o fichero especial de tu proyecto (@page, @page "/ticket", @model, @using, @namespace, @inject, _ViewStart.cshtml y Layout = null) y el comportamiento por defecto que cambia.

| Directiva o fichero | Para qué sirve | Qué comportamiento |
| --- | --- | --- |
|   |   | cambia |
| @page | Convierte un archivo .cshtml | Permite acceder a la página |
|   | en una página Razor | mediante una URL |
|   | accesible mediante una ruta |   |
| @page “/ticket” | Define expresamente la | Establece la URL concreta |
|   | ruta /ticket | de la página |
| @model | Indica qué clase PageModel | Permite acceder a las |
|   | utiliza la página | propiedades y métodos del |
|   |   | modelo mediante @Model |
| @using | Importa espacios de | Evita tener que escribir el |
|   | nombres de C# | nombre completo de las |
|   |   | clases. |


| @namespace | Define el espacio de | Cambia el namespace que |
| --- | --- | --- |
|   | nombres de las páginas | Razor asigna a las clases |
|   | Razor | generadas |
| @inject | Permite inyectar servicios | Permite utilizar servicios sin |
|   | de ASP.NET Core en la | tener que crearlos |
|   | pagina | manualmente. |
| _ViewStart.cshtml | Ejecuta código Razor al | Permite establecer |
|   | iniciar la representación de | configuraciones como |
|   | las páginas de una carpeta | Layout |
|   | y sus subcarpetas |   |
| Layout = null | Indica que la página no | Evita que se aplique el |
|   | utiliza una plantilla general | Layout predeterminado |

## Quita @namespace de _ViewImports.cshtml: copia el error y explícalo. ¿Por qué /reservations/ticket da 404?

- 7. Tipos y operadores. Haz una tabla con cada dato que calcula SurplusModel: su tipo de C#, los operadores que usa y por qué ese tipo.

| Dato | Tipo C# | Operadores | Por que se utiliza |
| --- | --- | --- | --- |
| Product | string |   | Para guardar el |
|   |   |   | nombre del producto |
| Producer | string |   | Para guardar el |
|   |   |   | nombre del |
|   |   |   | productor |
| Village | string |   | Para guardar el |
|   |   |   | pueblo |
| HarvestDate | Datetime |   | Para guardar la |
|   |   |   | fecha de recogida |
| AvailableKg | int | - / | Para los kilos |
|   |   |   | disponibles |


| ReservedKg | int | - | / | Para los kilos |
| --- | --- | --- | --- | --- |
|   |   |   |   | reservados |
| PricePerKg | decimal | * / |   | Para los precios con |
|   |   |   |   | decimales |
| Note | string? |   |   | Opcional para una |
|   |   |   |   | nota del cliente |

## ¿Por qué RemainingKg / BoxKg da cajas completas?

Porque es una división entre números enteros y retorna un entero

## ¿Qué pasaría si los kilos fueran decimal?

Pues retornaría un decimal porque son decimal

## ¿Qué escribe Razor si muestras directamente un bool?

True

## ¿Y un null?

Vacío ya que Razor no puede transformar un null

8. Cultura. Quita UseRequestLocalization("es-ES") (y vuelve a ponerlo al terminar). Copia lo que muestran los precios de / surplus y la fecha de / con Docker y con dotnet run. Explica las diferencias y por qué esa línea las elimina.


## Excedente destacado

## Cereza Picota

Productor: Huerta Los Castaños (Cabezuela del Valle)

Cosecha: 27/11/2026

Consumir antes del: 04/12/2006

Días consumirlo: 5 para

Precio original: 320 €/ kg

Precio de excedente: 224 € /kg

Kilos disponibles: 343

68 cajas de 5 ke y 3 ke sueltos

Valor del excedente: 499.52 €

Estado: Disponible

Nota del productor: Recoger antes de las 14:00

Ex

NovaHarvest - IES Valle del Jerte - 2026 - Entorno: bda4c4287745

## Excedente destacado

## Cereza Picota

Productor: Huerta Los Castaños (Cabezuela del Valle

Cosecha: 27/11/2026

Consumir antes dl: 04/12/2026

Días para consumirlo: 5

Precio original: 3,20 €

Precio de excedente: 2.24 €/kg

Kilos disponibles: 343

168 cajas de 5 ke y 3 ke sueltos

Valor del excedente: 499,52 €

Estado: Disponible

Nota del productor: Recoger antes de las 14:00

NovaHarvest - IES Valle del Jerte - 2026 - Entorno: Seb8f122ab76

En este caso solo cambian los puntos por las comas de los precios, pero las fechas también pueden cambiar de orden, en este caso no al tenerlas acortadas.

Al poner esa linea se pone el formato de España que cambia esas cosas, en otros países cambiaría el orden de la fecha de dd/mm/aaaa a aaaa/mm/dd


- 9. Ámbito. Cambia temporalmente el contador de /status por una variable local en un @{ } de la página y recarga varias veces: ¿qué ves y por qué? Con SiteStats,

```
Now. HH:mm:ss");
visitas
OnGet()
D Now. HH:mm:ss");
ts.Visits++;
Visits «Visits;
visitas++;
```

Fecha hora: 29/11/2026 17:10:01 y

Servidor: DESKTOP-SEC49RE

Visitas desde el

arranque: 1

Pagina generada por ASP.NET Core (Kestrel) con Razor Pages

Si guarda la variable en el mismo Model cada vez que lo recargas o entras en la página lo vuelve a crear así que no mantiene valores. Esto es muy repetitivo, parece que estoy haciendo el proyecto varias veces, una y otra y otra vez ….

SiteStats no está en pages, es un model por lo que mantiene los datos.


## ¿qué ve otro navegador, y qué pasa tras docker compose restart backend?

Vería lo mismo y si le haces docker compose restart también ya que si reinicias el backend también lo haría la variable.

## ¿Por qué el layout no puede leer una variable declarada en Status.cshtml, y cómo le llega entonces el título?

Porque es una variable que no pertenece a layout y no tiene acceso directo a las variables locales de otra página.

ViewData es una propiedad compartida y el layout simplemente recupera el valor;

## 10. PageModel. ¿Qué has puesto en SurplusModel y qué en Surplus.cshtml, y por qué? Cita un cálculo concreto. Si cargas / surplus tres veces, ¿cuántos objetos SurplusModel se crean y cuánto vive cada uno? ¿Y el contador de SiteStats?

En el Model la lógica, preparación de datos y valores necesarios. En el cshtml todo lo que sea visual, ningún cálculo Si cargo 3 veces se cargarán 3 objetos ya que cada vez que carga se crean nuevos, viven lo justo para que se mande el html.

SiteStats como ya dije más arriba se queda en memoria.
