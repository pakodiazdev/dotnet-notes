# Notas de C#

> **Soy ingeniero de software con más de 20 años de experiencia en PHP y JavaScript, y me estoy poniendo al día con C# y .NET.** Este repo reúne mis notas y los ejercicios de los cursos, libros y laboratorios que estoy utilizando para lograrlo.
>
> Comencé a programar en el 2000 con C/C++ y Visual Basic 6, y por curiosidad llegué al desarrollo web: HTML, CSS, JavaScript, Flash/ActionScript y, en 2003, PHP y MySQL. Empecé a trabajar en la industria en 2005 y he evolucionado con ella: del PHP 4 al PHP moderno con Laravel y Symfony, de JS puro y jQuery a Vue y React, y de XAMPP a Docker, siempre buscando código limpio y buenas prácticas.
>
> En la universidad formalicé mis fundamentos con Java, y en el posgrado (2012–2014) trabajé con C#. Después de más de una década, retomo C# para actualizarme con el ecosistema .NET actual.
>
> Más sobre mí y mi CV en [pakodiaz.dev](https://pakodiaz.dev).

## Índice

- <a id="toc-sintaxis-básica"></a>[Sintaxis básica](#sintaxis-básica)
- <a id="toc-tipos-de-datos"></a>[Tipos de datos](#tipos-de-datos)
  - [Números](#números)
  - [Cadenas de texto](#cadenas-de-texto)
  - [Formato de números](#formato-de-números)
- <a id="toc-entrada-y-salida-de-consola"></a>[Entrada y salida de consola](#entrada-y-salida-de-consola)
- <a id="toc-fechas-con-datetime"></a>[Fechas con DateTime](#fechas-con-datetime)
  - [Convertir texto a `DateTime`](#convertir-texto-a-datetime)
- <a id="toc-conversiones-de-tipos"></a>[Conversiones de tipos](#conversiones-de-tipos)
  - [Conversión implícita](#conversión-implícita)
  - [Cast o conversión explícita](#cast-o-conversión-explícita)
  - [`Convert`](#convert)
  - [`int.Parse()` y `int.TryParse()`](#intparse-y-inttryparse)
- <a id="toc-manejo-de-excepciones"></a>[Manejo de excepciones](#manejo-de-excepciones)
- <a id="toc-métodos"></a>[Métodos](#métodos)
  - [Sobrecarga de métodos](#sobrecarga-de-métodos)
  - [Parámetros opcionales y argumentos con nombre](#parámetros-opcionales-y-argumentos-con-nombre)
  - [Encadenar métodos](#encadenar-métodos)
  - [Acumulador](#acumulador)
- <a id="toc-delegados-funciones-anónimas-y-expresiones-lambda"></a>[Delegados, funciones anónimas y expresiones lambda](#delegados-funciones-anónimas-y-expresiones-lambda)
- <a id="toc-tuplas"></a>[Tuplas](#tuplas)
- <a id="toc-clases-propiedades-y-constructores"></a>[Clases, propiedades y constructores](#clases-propiedades-y-constructores)
  - [Herencia](#herencia)
  - [Getters y setters en propiedades](#getters-y-setters-en-propiedades)
  - [Destructores (finalizadores) y recolector de basura](#destructores-finalizadores-y-recolector-de-basura)
  - [Formas de crear una instancia con `new`](#formas-de-crear-una-instancia-con-new)
- <a id="toc-clases-structs-y-records"></a>[Clases, structs y records](#clases-structs-y-records)
  - [Clase (`class`)](#clase-class)
  - [Estructura (`struct`)](#estructura-struct)
  - [Record (`record`)](#record-record)
- <a id="toc-namespaces-y-directivas-using"></a>[Namespaces y directivas `using`](#namespaces-y-directivas-using)
  - [Namespace con bloque](#namespace-con-bloque)
  - [Importar con alias](#importar-con-alias)
  - [Clases en el namespace global](#clases-en-el-namespace-global)
  - [`using static`](#using-static)
- <a id="toc-miembros-estáticos-y-de-instancia"></a>[Miembros estáticos y de instancia](#miembros-estáticos-y-de-instancia)
- <a id="toc-interfaces"></a>[Interfaces](#interfaces)
- <a id="toc-tipos-de-valor-y-referencia"></a>[Tipos de valor y referencia](#tipos-de-valor-y-referencia)
- <a id="toc-condicionales-if-else-if-y-else"></a>[Condicionales `if`, `else if` y `else`](#condicionales-if-else-if-y-else)
  - [Operador condicional o ternario `?:`](#operador-condicional-o-ternario-)
- <a id="toc-bucles"></a>[Bucles](#bucles)
  - [Controlar las vueltas de un bucle](#controlar-las-vueltas-de-un-bucle)
  - [Bucles infinitos](#bucles-infinitos)
  - [Leer una tecla con `Console.ReadKey`](#leer-una-tecla-con-consolereadkey)
  - [`return` para salir de un método](#return-para-salir-de-un-método)
- <a id="toc-operador-de-coalescencia-nula-"></a>[Operador de coalescencia nula ??](#operador-de-coalescencia-nula-)
- <a id="toc-operadores"></a>[Operadores](#operadores)
  - [Asignación](#asignación)
  - [Incremento y decremento](#incremento-y-decremento)
  - [Relacionales](#relacionales)
  - [Lógicos](#lógicos)
- <a id="toc-array"></a>[Array](#array)
  - [Índices desde el final `^`](#índices-desde-el-final-)
  - [Rangos `..`](#rangos-)
  - [Buscar un elemento y obtener su índice](#buscar-un-elemento-y-obtener-su-índice)
- <a id="toc-listas-listt"></a>[Listas `List<T>`](#listas-listt)
  - [Filtrar elementos con `Where`](#filtrar-elementos-con-where)
  - [Unir elementos con `string.Join`](#unir-elementos-con-stringjoin)
- <a id="toc-diccionarios-dictionarytkey-tvalue"></a>[Diccionarios `Dictionary<TKey, TValue>`](#diccionarios-dictionarytkey-tvalue)
- <a id="toc-genéricos"></a>[Genéricos](#genéricos)
  - [Clases genéricas](#clases-genéricas)
- <a id="toc-constantes"></a>[Constantes](#constantes)
- <a id="toc-instrucción-switch-y-expresión-switch"></a>[Instrucción `switch` y expresión `switch`](#instrucción-switch-y-expresión-switch)
  - [Instrucción `switch`](#instrucción-switch)
  - [Expresión `switch`](#expresión-switch)
  - [Patrones con comparaciones](#patrones-con-comparaciones)
- <a id="toc-pruebas-unitarias-con-xunit"></a>[Pruebas unitarias con xUnit](#pruebas-unitarias-con-xunit)
  - [Crear los proyectos y ligarlos](#crear-los-proyectos-y-ligarlos)
  - [Escribir una prueba](#escribir-una-prueba)
  - [Ejecutar las pruebas](#ejecutar-las-pruebas)
  - [Problema: `dotnet test` se queda colgado en el restore](#problema-dotnet-test-se-queda-colgado-en-el-restore)

## Sintaxis básica

Una directiva `using` permite usar los tipos de un espacio de nombres sin escribir su nombre completo. Por ejemplo, se puede escribir `System.Console.WriteLine("Hola, mundo");` o usar `using System;` para abreviarlo:

```csharp
using System;

Console.WriteLine("Hola, mundo");
```

Con `ImplicitUsings` habilitado, el SDK agrega directivas `using` globales según el tipo de proyecto. En un proyecto de consola incluye `System`, así que se puede escribir directamente:

```csharp
Console.WriteLine("Hola, mundo");
```

C# distingue mayúsculas y minúsculas. Por convención, las clases, los métodos y las propiedades usan `PascalCase`, y las variables locales y los parámetros usan `camelCase`.

```csharp
// Comentario de una línea.

/*
Comentario
de varias líneas.
*/
```

Las directivas `#region` y `#endregion` permiten agrupar y plegar código en el editor. Solo ayudan a organizar visualmente el archivo: no cambian cómo se ejecuta el programa.

```csharp
#region Sección de ejemplos
// Código que se puede plegar o desplegar en VS Code.
#endregion
```

[↑ Volver al índice](#toc-sintaxis-básica)

## Tipos de datos

### Números

```csharp
int integerNumber = 0;             // Entero de 32 bits.
double doubleNumber = 4.1416d;     // Punto flotante con más precisión que float.
float floatingNumber = 274f;       // Punto flotante de precisión simple.
long longNumber = 333_222_100L;    // Entero de 64 bits.
decimal monetaryNumber = 99.99m;   // Adecuado para importes monetarios.
```

Los sufijos `d`, `f`, `L` y `m` indican el tipo del literal. El guion bajo `_` agrupa dígitos para facilitar la lectura. El compilador ignora el `_`, así que se puede poner en cualquier lugar entre dígitos y no valida que agrupe de tres en tres: `5_0000` es `50000`, no `5000`. `decimal` puede representar exactamente valores como `0.1m`.

`int.MaxValue`, `double.MaxValue`, `float.MaxValue`, `long.MaxValue` y `decimal.MaxValue` contienen el valor máximo finito de cada tipo.

Con `var`, el compilador infiere el tipo a partir del valor inicial. El tipo queda fijo y también acepta valores que puedan convertirse implícitamente a él.

```csharp
var integerNumber = 10;            // int
var doubleNumber = 4.1416d;        // double
var floatingNumber = 274f;         // float
var longNumber = 333_222_100L;     // long
var monetaryNumber = 99.99m;       // decimal

integerNumber = 50;
// integerNumber = "diez";         // Error de compilación.
longNumber = integerNumber;        // Conversión implícita de int a long.
```

### Cadenas de texto

`string` es un alias de `System.String`. Los literales de texto se escriben entre comillas dobles. Las cadenas son inmutables. Por ejemplo, `ToUpper()` devuelve el texto en mayúsculas y conserva el contenido de la cadena original.

```csharp
string name = "Francisco";
int length = name.Length;          // 9
string nameUpper = name.ToUpper(); // "FRANCISCO"
```

`Length` cuenta unidades UTF-16. En texto como `"Francisco"`, ese número coincide con la cantidad de caracteres visibles.

**Concatenar** une valores con el operador `+`. **Interpolar** inserta el resultado de expresiones entre llaves en una cadena que empieza con `$`.

```csharp
string name = "Francisco";
string concatenatedString = "Hola " + name;
string interpolatedString = $"Hola {name}";
string message = $"Hola {name.ToUpper()}, {10 + 5}, {name.Length + 2}";
```

`ToString()` devuelve una representación textual del valor. `Console.WriteLine()` tiene sobrecargas que permiten imprimir directamente tipos como `int`.

```csharp
int number = 13;
string numberText = number.ToString();

Console.WriteLine(numberText); // 13
Console.WriteLine(number);     // 13

string concatenatedNumber = "10" + 10;
Console.WriteLine(concatenatedNumber); // 1010, porque + concatena.
```

### Formato de números

En una cadena interpolada, después de `:` se indica el formato del número. La letra es el tipo de formato y el número que le sigue es la cantidad de decimales.

```csharp
double price = 30_000;

WriteLine($"{price:C}");   // $30,000.00  Moneda.
WriteLine($"{price:N2}");  // 30,000.00   Separador de miles y 2 decimales.
WriteLine($"{price:F2}");  // 30000.00    2 decimales fijos, sin separador de miles.
WriteLine($"{price:N0}");  // 30,000      Sin decimales.
```

`ToString()` acepta el mismo formato: `price.ToString("C")`.

Igual que con las fechas, el resultado depende de la cultura actual: el símbolo de moneda y los separadores de miles y decimales cambian. Los ejemplos corresponden a `es-MX`.

> Ojo: para importes de dinero conviene `decimal` en lugar de `double`.

[↑ Volver al índice](#toc-tipos-de-datos)

## Entrada y salida de consola

`Console.Write()` escribe en la línea actual. `Console.WriteLine()` agrega un salto de línea al final.

`Console.Clear()` limpia la consola. Sirve al inicio de un ejercicio para que la salida no se mezcle con lo que se imprimió antes.

`Console.ReadLine()` devuelve un `string?`. Si se presiona Enter sin escribir nada, devuelve una cadena vacía (`""`). Al llegar al final de la entrada, devuelve `null`.

```csharp
Console.Write("Escribe tu nombre: ");
string? input = Console.ReadLine();
string customerName = input ?? "Cliente"; // Valor alternativo si input es null.
Console.WriteLine($"Hola {customerName}");
```

El operador `!` al final de una expresión, como `Console.ReadLine()!`, es el **operador de supresión de null** (*null-forgiving operator*). Le indica al compilador que trate esa expresión como no nullable:

```csharp
string input = Console.ReadLine()!;
```

Este operador solo afecta al análisis de nulabilidad del compilador: no comprueba ni cambia el valor en tiempo de ejecución. Si `ReadLine()` devuelve `null`, `input` seguirá recibiendo `null`. Conviene usarlo solo cuando hay certeza de que el valor no será `null`; de lo contrario, el caso se maneja con una comprobación o con `??`.

[↑ Volver al índice](#toc-entrada-y-salida-de-consola)

## Fechas con DateTime

`DateTime` representa una fecha y hora. `DateTime.Now` y `DateTime.Today` usan la hora local del equipo.

```csharp
DateTime now = DateTime.Now;                   // Fecha y hora actuales.
DateTime today = DateTime.Today;               // Fecha actual a las 00:00.
DateTime weekAgo = now.AddDays(-7);             // Fecha y hora de hace siete días.
DateTime customDate = new DateTime(2025, 3, 2); // 2 de marzo de 2025 a las 00:00.
DayOfWeek weekDay = now.DayOfWeek;              // Día de la semana.
```

`ToString(formato)` permite elegir cómo mostrar una fecha. `dd` es el día, `MM` el mes y `yyyy` el año con un mínimo de cuatro dígitos. En `"dd/MM/yyyy"`, el separador depende de la configuración cultural. Para fijar las diagonales, se escriben entre comillas simples dentro del formato.

```csharp
DateTime day = new DateTime(2026, 8, 10);
string formattedDay = day.ToString("dd'/'MM'/'yyyy");
Console.WriteLine(formattedDay); // 10/08/2026 con el calendario gregoriano.
```

### Convertir texto a `DateTime`

`DateTime.Parse()` analiza una cadena y devuelve un valor `DateTime`. La cultura actual influye en cómo se interpreta el texto: en este ejemplo, `es-MX` permite reconocer el nombre del mes en español.

```csharp
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-MX");

DateTime birthday = DateTime.Parse("02 Marzo 2025");
Console.WriteLine(birthday);
Console.WriteLine($"{birthday:D}");
```

Al mostrar el valor, la cultura también influye en su representación. `D` es el formato estándar de fecha larga; en una cadena interpolada, `:D` aplica ese formato al valor. `DateTime.Parse()` lanza una excepción si no puede interpretar el texto como una fecha válida para la cultura actual.

[↑ Volver al índice](#toc-fechas-con-datetime)

## Conversiones de tipos

Una conversión cambia un valor de un tipo a otro. Según el caso, C# puede realizarla automáticamente, o se puede pedir de forma explícita.

### Conversión implícita

C# convierte automáticamente cuando existe una conversión permitida entre los tipos. Por ejemplo, un `int` se puede convertir a `double`:

```csharp
int number = 42;
double decimalNumber = number;
```

### Cast o conversión explícita

Un cast indica explícitamente el tipo al que queremos convertir. Al convertir un número decimal a entero, se descarta la parte decimal: se trunca hacia cero, no se redondea.

```csharp
double decimalNumber = 40.7;
int integerNumber = (int)decimalNumber; // 40
```

### `Convert`

`Convert` es una clase de .NET con métodos para convertir valores entre tipos. Por ejemplo, `Convert.ToInt32(double)` redondea al entero más cercano. Si el valor queda exactamente a la mitad, redondea al entero par más cercano:

```csharp
int rounded = Convert.ToInt32(50.8); // 51
int midpointToEven = Convert.ToInt32(50.5); // 50
int casted = (int)50.8; // 50: trunca hacia cero.
```

Por eso `Convert.ToInt32` y `(int)` no siempre producen el mismo resultado. `Convert.ToInt32` puede lanzar `OverflowException` si el valor está fuera del rango de `int`.

### `int.Parse()` y `int.TryParse()`

`int.Parse()` convierte una cadena con formato de entero válido a `int`. Si la cadena no tiene un formato válido, lanza `FormatException`; si el número queda fuera del rango de `int`, lanza `OverflowException`.

```csharp
int parsedNumber = int.Parse("123"); // 123
```

Si el texto viene de una entrada del usuario, normalmente conviene `int.TryParse()`: intenta convertirlo y devuelve `true` o `false`, sin lanzar una excepción si no es un entero válido. Si la conversión falla, el valor de salida queda en `0`, así que hay que revisar el `bool` devuelto.

```csharp
string? input = Console.ReadLine();

if (int.TryParse(input, out int inputInt))
{
    Console.WriteLine(inputInt);
}
else
{
    Console.WriteLine("Escribe un número entero válido.");
}
```

Por ejemplo, `"0"` devuelve `true` y `"tres"` devuelve `false`, aunque en ambos casos `inputInt` queda en `0`. Para saber si la conversión tuvo éxito, hay que revisar el valor booleano que devuelve el método.

`"-2"` también se convierte correctamente. Si la cantidad de un pedido debe ser positiva, también hay que comprobar que `inputInt > 0`.

[↑ Volver al índice](#toc-conversiones-de-tipos)

## Manejo de excepciones

Una excepción representa un error que ocurre durante la ejecución. `try` contiene el código que podría producirla y `catch` permite manejar un tipo específico de excepción.

```csharp
string? input = Console.ReadLine();

try
{
    int quantity = int.Parse(input ?? string.Empty);
}
catch (FormatException)
{
    Console.WriteLine("Escribe un número entero válido.");
}
```

Para validar entradas esperadas del usuario, `int.TryParse()` suele ser más directo que usar excepciones: una entrada no numérica es un caso normal que se puede manejar sin lanzar una excepción. Conviene no capturar `Exception` si solo se espera un error concreto, porque se podrían ocultar errores distintos.

[↑ Volver al índice](#toc-manejo-de-excepciones)

## Métodos

Un método agrupa instrucciones que realizan una tarea. Puede recibir datos mediante parámetros y devolver un resultado indicando el tipo antes del nombre. `void` significa que no devuelve ningún valor.

```csharp
static void ShowProduct(string productName)
{
    Console.WriteLine($"Product: {productName}");
}

static int FindProductIndex(string[] products, string productName)
{
    return System.Array.IndexOf(products, productName);
}

ShowProduct("Monitor");
int index = FindProductIndex(["Monitor", "Mouse"], "Mouse"); // 1
```

Separar tareas en métodos, por ejemplo mostrar el inventario y pedir el nombre del producto, ayuda a reutilizar el código y evita que una llamada muestre preguntas que no corresponden a esa operación.

### Sobrecarga de métodos

Se pueden definir varios métodos con el mismo nombre si tienen diferentes listas de parámetros. C# elige cuál ejecutar según la cantidad y los tipos de argumentos:

```csharp
static void ShowMessage()
{
    Console.WriteLine("Este es un automóvil.");
}

static void ShowMessage(string message)
{
    Console.WriteLine(message);
}

ShowMessage();       // Llama al método sin parámetros.
ShowMessage("Hola"); // Llama al método que recibe un string.
```

Cambiar únicamente el tipo de retorno no crea una sobrecarga; los métodos deben diferenciarse por sus parámetros.

### Parámetros opcionales y argumentos con nombre

Un parámetro puede tener un valor por defecto. Si no se manda ese argumento al método, se usa ese valor:

```csharp
static void PrintMultiplicationTable(int number, int tableLimit = 10)
{
    // Imprimir la tabla...
}

PrintMultiplicationTable(5);     // Usa tableLimit = 10.
PrintMultiplicationTable(5, 20); // Usa tableLimit = 20.
```

También se pueden mandar argumentos con nombre. Así queda claro qué valor corresponde a cada parámetro, y el orden se puede cambiar:

```csharp
PrintMultiplicationTable(number: 5, tableLimit: 7);
PrintMultiplicationTable(tableLimit: 7, number: 5);
```

Los argumentos con nombre también funcionan en constructores, incluso con `new(...)`:

```csharp
HogwartsProfessor professor = new(
    subject: "Pociones",
    name: "Severus Snape"
);
```

### Encadenar métodos

Si un método retorna el mismo objeto (`return this`), se pueden encadenar las llamadas:

```csharp
class Inventory
{
    private List<Product> products = [];

    public Inventory AddProduct(Product product)
    {
        products.Add(product);
        return this;
    }
}

inventory
    .AddProduct(laptop)
    .AddProduct(mouse);
```

Es el mismo estilo de los *query builders*, como el de Laravel.

### Acumulador

Un acumulador guarda un resultado que se va actualizando en cada vuelta. En la tabla de factoriales, `pr` guarda el factorial anterior para calcular el siguiente:

```csharp
int pr = 1;

for (int i = 1; i <= number; i++)
{
    int factorial = i * pr;
    pr = factorial;
}
```

[↑ Volver al índice](#toc-métodos)

## Delegados, funciones anónimas y expresiones lambda

Un delegado define el tipo de una operación: qué parámetros recibe y qué valor devuelve. Una variable de ese tipo puede guardar una referencia a un método u otra función y luego invocarla.

`Func<TEntrada, TResultado>` es un delegado genérico incluido en .NET. Sus tipos indican primero los parámetros y al final el tipo que devuelve. Por ejemplo, `Func<int, int>` recibe un `int` y devuelve un `int`:

```csharp
Func<int, int> square = delegate (int number)
{
    return number * number;
};

Console.WriteLine(square(5)); // 25
```

La expresión `delegate (...) { ... }` crea una función anónima: una función sin nombre que se puede asignar al delegado. Una expresión lambda permite escribir una operación similar de forma más concisa:

```csharp
Func<int, int> lambdaSquare = x => x * x;
Console.WriteLine(lambdaSquare(10)); // 100
```

En `x => x * x`, `x` es el parámetro y la expresión a la derecha de `=>` es el resultado. Como hay una sola expresión, no hacen falta llaves ni `return`. En este ejemplo, la lambda expresa la misma operación que la función anónima anterior. En general, las lambdas también pueden capturar variables del contexto, así que no siempre son solo un reemplazo textual.

[↑ Volver al índice](#toc-delegados-funciones-anónimas-y-expresiones-lambda)

## Tuplas

Una tupla agrupa varios valores en una sola variable, sin tener que crear una clase aparte. Se puede acceder a sus elementos por posición con `Item1`, `Item2`, etc.:

```csharp
(int, string) person = (42, "Hola");
Console.WriteLine($"{person.Item1}, {person.Item2}");
```

También se le puede poner nombre a cada elemento para que quede más claro qué representa:

```csharp
(int Number, string Text) person = (42, "Hola");
Console.WriteLine($"{person.Number}, {person.Text}");
```

Los nombres ayudan a leer el código, pero no cambian el tipo ni el valor del elemento. Dos tuplas con los mismos tipos y en el mismo orden son compatibles aunque sus nombres sean distintos.

Un método puede devolver una tupla para entregar varios resultados juntos:

```csharp
static (int Sum, int Sub) Operations(int a, int b)
{
    return (a + b, a - b);
}

var result = Operations(20, 10);
Console.WriteLine($"Suma: {result.Sum}, Resta: {result.Sub}");
```

Los elementos de una tupla se pueden separar en variables con una **deconstrucción**:

```csharp
(int sum, int sub) = Operations(30, 50);
```

Si solo se necesitan algunos elementos, los demás se descartan con `_`:

```csharp
var (sum, _) = Operations(30, 50);
```

También se puede deconstruir sobre variables que ya existen:

```csharp
int sum;
int sub;
(sum, sub) = Operations(30, 50);
```

Las tuplas con los mismos tipos de elementos se pueden comparar elemento por elemento con `==` y `!=`. Los nombres no participan en la comparación:

```csharp
var first = (Number: 5, Text: "Hola");
var second = (Value: 5, Message: "Hola");
bool areEqual = first == second; // true
```

Conviene usar tuplas para agrupar unos pocos valores relacionados de manera puntual o devolver varios resultados sencillos. Si esos datos representan un concepto importante, tienen comportamiento o se usan en varias partes del programa, una clase o un `record` suele dejar más claro qué significan.

[↑ Volver al índice](#toc-tuplas)

## Clases, propiedades y constructores

Una clase define un tipo propio. Cada objeto creado a partir de ella es una **instancia** con sus propios datos. Las propiedades representan su estado, los constructores preparan el objeto al crearlo y los métodos definen acciones que puede realizar.

```csharp
class Vehicle
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int Year { get; set; }

    public Vehicle() { }

    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Este vehículo es un {Brand} {Model} del año {Year}.");
    }
}

Vehicle toyota = new Vehicle("Toyota", "Corolla", 2021);
Vehicle honda = new Vehicle { Brand = "Honda", Model = "Civic", Year = 2019 };

toyota.ShowInfo();
honda.ShowInfo();
```

`Vehicle` es la clase; `toyota` y `honda` son instancias distintas y cada una tiene sus propios valores. El constructor `Vehicle(string, string, int)` recibe los datos al crear el objeto. Como también existe `Vehicle()` sin parámetros, la clase tiene **sobrecarga de constructores**: se pueden definir varios constructores con diferentes listas de parámetros y C# elige cuál llamar según los argumentos.

El inicializador de objeto de `honda` llama al constructor sin parámetros y después asigna las propiedades indicadas. `ShowInfo()` es un método de instancia: se llama desde un objeto y puede usar sus propiedades. Por convención, las propiedades públicas usan `PascalCase`.

### Herencia

La herencia permite crear una clase a partir de otra. La clase de la que se hereda es la **clase base** y las que heredan de ella son **clases derivadas**. Para heredar se usa `:` después del nombre de la clase.

En el ejemplo, `HogwartsStudent` y `HogwartsProfessor` heredan de `Character`, así que las dos tienen `Name` y `Greet()` sin tener que volver a escribirlos, y cada una agrega lo suyo (`House` y `ShowHouse()`, `Subject` y `MySubject()`).

```mermaid
classDiagram
    class Character {
        +string Name
        +Character(string name)
        +Greet() void
    }
    class HogwartsStudent {
        +string House
        +HogwartsStudent(string house, string name)
        +ShowHouse() void
        +Greet() void
    }
    class HogwartsProfessor {
        +string Subject
        +HogwartsProfessor(string subject, string name)
        +MySubject() void
        +Greet() void
    }

    Character <|-- HogwartsStudent
    Character <|-- HogwartsProfessor

    note for Character "Greet() es virtual"
    note for HogwartsStudent "Greet() es override"
    note for HogwartsProfessor "Greet() es override"
```

La flecha con triángulo apunta a la clase base y se lee como "es un": `HogwartsStudent` y `HogwartsProfessor` **son un** `Character`.

#### Constructor primario

Desde C# 12 se pueden poner los parámetros del constructor directamente en la declaración de la clase. A esto se le llama **constructor primario**:

```csharp
class Character(string name)
{
    public string Name { get; set; } = name;
}
```

El parámetro `name` se puede usar en todo el cuerpo de la clase, pero **no es una propiedad**: no existe `character.name`. Por eso se asigna a la propiedad `Name`. Esto es diferente a un `record` posicional, donde los parámetros sí se convierten en propiedades públicas.

Es lo mismo que escribir el constructor de la forma tradicional:

```csharp
class Character
{
    public string Name { get; set; }

    public Character(string name)
    {
        Name = name;
    }
}
```

Si el parámetro ya se asignó a una propiedad, dentro de los métodos hay que usar la propiedad (`Name`) y no el parámetro (`name`). Si se usan los dos, el compilador guarda el valor dos veces y marca la advertencia CS9124.

#### Pasarle datos al constructor de la clase base

Si la clase base pide datos en su constructor, la clase derivada tiene que mandárselos. Con constructor primario se hace así:

```csharp
class HogwartsStudent(string house, string name) : Character(name)
{
    public string House { get; set; } = house;
}
```

`HogwartsStudent` recibe `house` y `name`; se queda con `house` y le pasa `name` a `Character`. Con constructores tradicionales se usa `base(...)`:

```csharp
class HogwartsStudent : Character
{
    public string House { get; set; }

    public HogwartsStudent(string house, string name) : base(name)
    {
        House = house;
    }
}
```

El constructor de la base se ejecuta antes que el cuerpo del constructor de la derivada.

Como `Character` ya no tiene constructor sin parámetros, ya no se puede crear el objeto solo con un inicializador (`new HogwartsStudent { Name = "Harry" }`), porque eso necesita un constructor vacío. Ahora hay que mandar los datos al constructor:

```csharp
var student = new HogwartsStudent(
    house: "Gryffindor",
    name: "Harry Potter"
);
```

#### `virtual`, `override` y `base`

Por defecto, una clase derivada no puede cambiar el comportamiento de un método de la base. Para permitirlo, en la base el método se marca con `virtual`, y en la derivada se redefine con `override`:

```csharp
class Character(string name)
{
    public string Name { get; set; } = name;

    public virtual void Greet()
    {
        Console.WriteLine($"hola, soy {Name}");
    }
}

class HogwartsStudent(string house, string name) : Character(name)
{
    public string House { get; set; } = house;

    public override void Greet()
    {
        Console.WriteLine($"Hola soy {Name} y soy estudiante");
    }
}
```

Si se intenta hacer `override` de un método que no es `virtual`, el compilador marca error.

Dentro del método redefinido se puede llamar a la versión original con `base.Greet()`. Así se reutiliza el saludo de `Character` y se agrega algo más:

```csharp
public override void Greet()
{
    base.Greet();                              // hola, soy Harry Potter
    Console.WriteLine("y soy estudiante");
}
```

#### Polimorfismo

Lo útil de `override` es que se ejecuta la versión de la clase derivada **aunque la variable sea del tipo base**. Así se pueden tener estudiantes y profesores en una sola lista de `Character` y cada uno saluda a su manera:

```csharp
List<Character> characters = [student, professor];

foreach (Character character in characters)
{
    character.Greet();
}
// Hola soy Harry Potter y soy estudiante
// Hola, soy Severus Snape y soy profesor de Pociones
```

Esto es **polimorfismo**: se llama al mismo método (`Greet()`) y cada objeto responde según su tipo real.

Ojo: si en la derivada se escribe un método con el mismo nombre pero **sin** `virtual`/`override`, no se redefine, solo se **oculta**. El compilador avisa (CS0108) y la advertencia se quita con `new`, pero el comportamiento cambia: si la variable es del tipo base, se ejecuta el método de la base.

```csharp
class Character
{
    public void Greet() => Console.WriteLine("Saludo de Character");
}

class HogwartsStudent : Character
{
    public new void Greet() => Console.WriteLine("Saludo de HogwartsStudent");
}

Character character = new HogwartsStudent();
character.Greet(); // Saludo de Character
```

Para que cada clase tenga su propio comportamiento, se usan `virtual` y `override`.

### Getters y setters en propiedades

`get` y `set` son los accesores de una propiedad. `get` permite leer su valor y `set` permite asignarlo. Si una propiedad solo tiene `get`, se puede leer, pero no asignar desde afuera. Su valor puede inicializarse al declararla o desde el constructor:

```csharp
public string Category { get; } = "Vertebrado";
public string Habitat { get; }

public Animal(string habitat)
{
    Habitat = habitat;
}
```

También se pueden escribir los accesores manualmente para validar el valor antes de guardarlo. En el `set`, `value` representa el nuevo valor que se intenta asignar:

```csharp
private int age;

public int Age
{
    get { return age; }
    set
    {
        if (value < 0)
        {
            throw new ArgumentException("La edad no puede ser negativa.");
        }

        age = value;
    }
}
```

Así, la propiedad controla su propio valor: cada asignación a `Age` pasa por la validación y no permite una edad negativa. `age` es un campo privado que guarda el valor; `Age` es la propiedad pública que expone el acceso.

#### Propiedades que no aceptan `null`

En el `.csproj` del proyecto está activada la nulabilidad:

```xml
<Nullable>enable</Nullable>
```

Con esto, el compilador revisa que una propiedad `string` (sin `?`) siempre tenga un valor. Si se declara y no se inicializa, marca la advertencia CS8618 (*Non-nullable property 'House' must contain a non-null value when exiting constructor*):

```csharp
class HogwartsStudent
{
    public string House { get; set; } // CS8618
}
```

Hay tres formas de arreglarlo, según lo que se necesite:

```csharp
// 1. Darle valor desde el constructor: siempre tiene un valor.
class HogwartsStudent(string house)
{
    public string House { get; set; } = house;
}

// 2. Permitir null: luego hay que validarla antes de usarla.
class HogwartsStudent
{
    public string? House { get; set; }
}

// 3. required: obliga a asignarla en el inicializador al crear el objeto.
class HogwartsStudent
{
    public required string House { get; set; }
}

HogwartsStudent student = new() { House = "Gryffindor" }; // Bien.
HogwartsStudent other = new();                            // Error: falta House.
```

Si el dato es obligatorio, prefiero la 1 o la 3 en vez de poner `?` solo para quitar la advertencia.

### Destructores (finalizadores) y recolector de basura

En C#, la sintaxis `~NombreDeLaClase()` declara un **destructor**, también llamado finalizador. Aunque se llama destructor, no se ejecuta de forma determinista al salir del alcance del objeto: el recolector de basura puede ejecutarlo cuando el objeto ya no tiene referencias accesibles, pero no se sabe exactamente cuándo. No se llama directamente ni se ejecuta simplemente porque termine el método donde se creó el objeto.

```csharp
class Car
{
    ~Car()
    {
        Console.WriteLine("Se ejecutó el finalizador.");
    }
}
```

`GC.Collect()` solicita una recolección de basura; `GC.WaitForPendingFinalizers()` espera a que terminen los finalizadores que ya están pendientes. Juntos pueden servir para observar el comportamiento en un ejemplo:

```csharp
GC.Collect();
GC.WaitForPendingFinalizers();
```

Normalmente no se fuerza la recolección: .NET administra cuándo ejecutar el GC. Tampoco conviene usar un destructor para imprimir mensajes o liberar recursos administrados. Para liberar recursos de forma controlada, se implementa `IDisposable` y se usa `using`; los destructores se reservan para casos especiales de recursos no administrados, y muchas veces se puede usar `SafeHandle` en su lugar.

### Formas de crear una instancia con `new`

La forma explícita escribe el tipo después de `new`:

```csharp
Product product = new Product("Monitor", 10, 3000m);
```

Cuando el tipo ya se puede deducir de la declaración de la variable, C# permite omitirlo después de `new`. Esta forma se llama **`new` con tipo de destino** (*target-typed `new`*):

```csharp
Product product = new("Monitor", 10, 3000m);
```

Ambas expresiones crean un `Product` y llaman al mismo constructor. También se puede usar con inicializadores de objeto:

```csharp
Product product = new()
{
    Name = "Monitor",
    Stock = 10,
    Price = 3000m
};
```

El tipo de destino debe poder deducirse del contexto. Por eso `var product = new("Monitor", 10, 3000m);` no compila: `var` necesita que el tipo se deduzca de la expresión, pero `new(...)` necesita que el contexto le indique el tipo. En ese caso se escribe `var product = new Product("Monitor", 10, 3000m);`.

Hay otras sintaxis de inicialización que conviene distinguir:

```csharp
Product product = new Product("Monitor", 10, 3000m); // Constructor explícito.
Product product = new("Monitor", 10, 3000m);         // Constructor, tipo inferido.
User user = new User { Name = "Pedro", Age = 33 };   // Constructor sin parámetros e inicializador.
User user = new() { Name = "Pedro", Age = 33 };      // La misma idea con tipo de destino.
List<string> names = new() { "Ana", "Carlos" };     // Construye una lista y agrega elementos.
string[] namesArray = new[] { "Ana", "Carlos" };     // El tipo del arreglo se infiere de los elementos.
string[] namesShort = ["Ana", "Carlos"];             // Expresión de colección.
```

`new()` abrevia la creación de un objeto cuando el contexto ya determina el tipo. `[]` es una expresión de colección distinta: expresa los elementos de una colección y no es una abreviatura general de `new`. 

[↑ Volver al índice](#toc-clases-propiedades-y-constructores)

## Clases, structs y records

Los tres permiten crear tipos propios para agrupar datos, pero se comportan de manera distinta al asignarlos o compararlos.

### Clase (`class`)

Una clase es un tipo de referencia. Al asignar una variable a otra, se copia la referencia al mismo objeto. Es una buena opción para objetos con identidad propia, estado que cambia o comportamiento, como un usuario o un producto de inventario.

```csharp
class User
{
    public string? Name { get; set; }
    public int Age { get; set; }

    public void Greet()
    {
        Console.WriteLine($"Hola, soy {Name} y tengo {Age} años.");
    }
}

User user = new User { Name = "Pedro", Age = 33 };
user.Greet();
```

### Estructura (`struct`)

Una estructura es un tipo de valor. Al asignarla a otra variable, se copia el valor; cada variable tiene su propia copia. Es adecuada para valores pequeños que se entienden por sus datos, como un punto con coordenadas. En general, conviene diseñar las estructuras para que sean inmutables y evitar cambiar sus datos después de crearlas.

```csharp
struct Point
{
    public int X { get; set; }
    public int Y { get; set; }
}

Point point = new Point { X = 30, Y = 20 };
Console.WriteLine($"Punto ({point.X}, {point.Y})");
```

### Record (`record`)

Un `record` está pensado para representar datos. El compilador genera, entre otras cosas, una representación en texto útil y una comparación basada en los valores de sus miembros. `record` por sí solo declara un tipo de referencia; `record struct` declara un tipo de valor.

```csharp
record CellPhone(string Model, int Year);

CellPhone phone = new("Nokia 225", 2026);
Console.WriteLine(phone);
```

Este `record` posicional declara `Model` y `Year` a partir de sus parámetros. Al imprimirlo, se muestra una representación como `CellPhone { Model = Nokia 225, Year = 2026 }`.

Como guía inicial: se usa `class` para objetos con identidad, comportamiento o estado mutable; `struct` para valores pequeños que se copian como un todo; y `record` para datos donde resulta útil comparar por contenido. No conviene elegir una estructura solo porque parezca una clase más ligera: sus reglas de copia son diferentes.

[↑ Volver al índice](#toc-clases-structs-y-records)

## Namespaces y directivas `using`

Un `namespace` agrupa tipos relacionados y evita conflictos entre nombres. Con la sintaxis *file-scoped*, se escribe al inicio del archivo y termina en punto y coma:

```csharp
namespace HelloApp.Model;

public class Product
{
}
```

La directiva `using` permite usar un tipo de otro namespace sin escribir su nombre completo. En un archivo con *file-scoped namespace* puede colocarse antes o después de la declaración del namespace, pero la posición importa cuando hay nombres repetidos (ver [Clases en el namespace global](#clases-en-el-namespace-global)).

```csharp
using HelloApp.Model;

namespace HelloApp.Inventory;

class InventoryApp
{
    static void ShowProduct()
    {
        Product product = new("Monitor", 10, 3000m);
        Console.WriteLine(product.Name);
    }
}
```

La carpeta ayuda a organizar los archivos, pero no declara automáticamente el namespace: se escribe explícitamente en el código.

### Namespace con bloque

Además de la forma *file-scoped* (`namespace Store;`), un namespace se puede declarar con llaves. Solo lo que queda dentro de las llaves pertenece al namespace:

```csharp
using Store;

partial class Program            // Queda fuera del namespace.
{
    static void HomeWorkProductSale()
    {
        Inventory inventory = new();
    }
}

namespace Store
{
    class Inventory { }
    class Product { }
}
```

Esta forma es útil cuando en el mismo archivo hay clases que deben de quedar fuera del namespace, como `partial class Program`. Con `namespace Store;` todo el archivo quedaría dentro de `Store`, incluido `Program`, y ya no se uniría con las demás partes de `Program`.

### Importar con alias

Si se importan dos namespaces que tienen una clase con el mismo nombre, se causa un conflicto y el compilador marca el error CS0104 (*'Product' is an ambiguous reference*). Para resolverlo se puede importar una de las clases con un alias:

```csharp
using HelloApp.Model;
using StoreProduct = Store.Product;

Product product = new("Monitor", 10, 3000m);       // HelloApp.Model.Product
StoreProduct laptop = new("Laptop", 1_200.99m, 5); // Store.Product
```

El alias solo existe en ese archivo. Otras formas de resolver el conflicto:

- Escribir el nombre completo: `Store.Product`.
- Crear el alias para todo el proyecto con `global using`.

> Ojo: antes de poner un alias es recomendable revisar si de verdad se necesitan los dos `using`. Si uno sobra, al quitarlo se quita el conflicto.

### Clases en el namespace global

Una clase declarada fuera de cualquier namespace queda en el **namespace global**. Si en el proyecto existe un `Product` global, este gana sobre el `Product` que se importa con `using` al inicio del archivo:

```csharp
using HelloApp.Model;           // Antes del namespace: gana el Product global.

namespace HelloApp.Inventory.Screen;
```

En cambio, si el `using` va después del namespace, sí se usa `HelloApp.Model.Product`:

```csharp
namespace HelloApp.Inventory;

using HelloApp.Model;           // Después del namespace: gana HelloApp.Model.Product.
```

Así que la posición del `using` no solo es de estilo: cuando hay nombres repetidos, cambia qué clase se usa. Por eso es recomendable declarar las clases dentro de su propio namespace y no dejarlas en el global.

### `using static`

La directiva `using static` permite usar los miembros estáticos de un tipo sin escribir el nombre del tipo en cada llamada. Por ejemplo, `Console.WriteLine()` se puede escribir como `WriteLine()` si se importa estáticamente `System.Console`:

```csharp
using static System.Console;

WriteLine("Hola");
```

También se puede configurar en el archivo `.csproj` para que aplique a todos los archivos del proyecto:

```xml
<ItemGroup>
  <Using Include="System.Console" Static="true" />
</ItemGroup>
```

Con esta configuración se puede llamar a `WriteLine()` directamente en los archivos C# del proyecto, sin agregar `using static` en cada uno. Esto no es lo mismo que `using System;`: esa directiva permite usar tipos como `Console` sin escribir `System.Console`, mientras que `using static System.Console` permite usar directamente miembros estáticos como `WriteLine`. Si un nombre de miembro se vuelve ambiguo, se escribe el nombre completo del tipo, por ejemplo `Console.WriteLine()`.

[↑ Volver al índice](#toc-namespaces-y-directivas-using)

## Miembros estáticos y de instancia

Un miembro `static` pertenece al tipo, no a un objeto concreto, y se llama usando el nombre de la clase. Un miembro de instancia pertenece a un objeto y se usa a través de ese objeto.

```csharp
BuyProductScreen.Display(product); // Método estático.
Console.WriteLine(product.Name);   // Propiedad de una instancia.
```

Una clase `static` no se instancia y solo puede contener miembros estáticos. El estado estático se comparte entre todas las llamadas; si un método ya recibe un objeto como parámetro, normalmente es preferible pasarlo a los métodos que lo necesitan en vez de guardarlo en una propiedad estática.

[↑ Volver al índice](#toc-miembros-estáticos-y-de-instancia)

## Interfaces

Una interfaz define un contrato: declara operaciones que una clase debe implementar. Por convención, sus nombres comienzan con `I`.

```csharp
public interface IProductRepository
{
    Product? FindByName(string name);
}

public class ProductRepository : IProductRepository
{
    public Product? FindByName(string name)
    {
        // Aquí se implementa la búsqueda.
        return null;
    }
}
```

Los miembros declarados por la interfaz deben coincidir con las implementaciones de la clase. Una interfaz vacía no exige ninguna operación.

[↑ Volver al índice](#toc-interfaces)

## Tipos de valor y referencia

Las variables pueden ser de tipo valor o tipo referencia.

Tipos de valor:
- Se almacenan generalmente en la pila de memoria (`stack`).
- Cada variable tiene su propia copia del dato.
- Son tipos como `int`, `double`, `float`, `bool`, `char`.
- También incluyen estructuras (`struct`) y enumeraciones (`enum`).

Tipo de referencia:
- Son instancias de clases, cadenas, arreglos y objetos como `List<T>`.
- Se almacenan en el montón de memoria (`heap`).
- Varias variables pueden apuntar al mismo objeto.
- Si una variable modifica ese objeto, las demás referencias también lo verán afectado.

```csharp
partial class Program
{
    static void TypeDifference()
    {
        // Tipo de valor
        // - se guarda generalmente en la pila
        // - cada variable tiene su propia copia del dato
        int x = 5;
        int y = x; // se asigna una copia del valor de x
        y = 15; // esto solo modifica y, no x
        Console.WriteLine($"x: {x}, y: {y}"); // salida: x: 5, y: 15

        // Tipo de referencia
        // - se guarda en el heap
        // - varias variables pueden apuntar al mismo objeto
        // - si se modifica el objeto, todas las referencias lo verán actualizado
        Person person1 = new Person { Name = "Francisco" };
        Person person2 = person1; // person2 apunta al mismo objeto que person1
        person2.Name = "Maribel";
        Console.WriteLine($"person1.Name: {person1.Name}"); // salida: Maribel
    }
}

class Person
{
    public string? Name { get; set; }
}
```

[↑ Volver al índice](#toc-tipos-de-valor-y-referencia)

## Condicionales `if`, `else if` y `else`

- `if` ejecuta un bloque si su condición es `true`.
- `else if` evalúa otra condición si las anteriores fueron `false`. Se pueden agregar varios.
- `else` es opcional y se ejecuta si todas las condiciones anteriores fueron `false`.

Las condiciones se evalúan de arriba hacia abajo. Cuando una se cumple, se ejecuta su bloque y se omiten los demás.

```csharp
int number = -5;

if (number > 0)
{
    Console.WriteLine("El número es positivo.");
}
else if (number < 0)
{
    Console.WriteLine("El número es negativo.");
}
else
{
    Console.WriteLine("El número es cero.");
}
```

Con `5`, `-5` y `0` se recorren las tres ramas.

### Operador condicional o ternario `?:`

El operador condicional `?:`, también conocido como **operador ternario** porque tiene tres partes, permite elegir entre dos valores según una condición en una sola expresión:

```csharp
int age = 19;

string message = age >= 18
    ? "Eres mayor de edad"
    : "Eres menor de edad";

Console.WriteLine(message);
```

La condición va antes de `?`; el valor después de `?` se usa si es verdadera, y el valor después de `:` si es falsa. Es equivalente a asignar el resultado con `if` y `else`. Conviene usarlo para decisiones cortas entre dos valores; si cada caso necesita varias instrucciones o la condición se complica, `if` y `else` suele leerse mejor.

[Condicionales en C# · Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/csharp/language-reference/statements/selection-statements)

[↑ Volver al índice](#toc-condicionales-if-else-if-y-else)

## Bucles

Los bucles repiten instrucciones. `while` y `do-while` repiten mientras una condición sea verdadera; `for` es útil cuando se conoce el número de iteraciones o se necesita un índice; `foreach` recorre directamente los elementos de un arreglo o una lista.

```csharp
// while revisa la condición antes de entrar al bloque.
int counter = 1;
while (counter <= 5)
{
    Console.WriteLine($"Iteración: {counter}");
    counter++;
}

// do-while ejecuta el bloque al menos una vez y luego revisa la condición.
int number = 0;
do
{
    Console.WriteLine($"Número: {number}");
    number++;
} while (number < 3);
```

En cada vuelta de `while` o `do-while`, algo debe hacer que la condición pueda cambiar; si nunca cambia, el bucle puede ser infinito. `counter++` aumenta la variable en uno.

`for` reúne en una sola línea la inicialización, la condición y el paso que se ejecuta al terminar cada vuelta:

```csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"Iteración: {i}");
}
```

En este ejemplo, `i` empieza en `0`, el bucle continúa mientras `i < 5` y `i++` aumenta el índice al terminar cada vuelta.

Para recorrer un arreglo por índice, se usa `for`. Así se puede consultar una posición concreta o arreglos relacionados que comparten los mismos índices:

```csharp
string[] fruits = ["Manzana", "Pera", "Piña"];

for (int i = 0; i < fruits.Length; i++)
{
    Console.WriteLine(fruits[i]);
}
```

Si solo se necesita leer cada elemento, `foreach` evita manejar el índice manualmente. Sirve tanto para arreglos como para listas:

```csharp
foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}

List<string> names = ["Pedro", "Luis", "Nancy"];
foreach (string name in names)
{
    Console.WriteLine(name);
}
```

`do-while` es útil para mostrar un menú al menos una vez y repetirlo hasta que el usuario elija salir. `break` termina inmediatamente el bucle actual.

```csharp
bool exit = false;

do
{
    Console.WriteLine("1. Buy product");
    Console.WriteLine("2. Exit");
    if (int.TryParse(Console.ReadLine(), out int option) && option == 2)
    {
        exit = true;
    }
} while (!exit);
```

### Controlar las vueltas de un bucle

`continue` omite el resto del código de la vuelta actual y pasa a la siguiente. Sirve, por ejemplo, para imprimir `Fizz` cuando el número es divisible entre 3 y saltarse las demás comprobaciones de esa vuelta.

```csharp
for (int i = 1; i <= 10; i++)
{
    if (i % 3 == 0)
    {
        Console.WriteLine("Fizz");
        continue;
    }

    Console.WriteLine(i);
}
```

`break` termina el bucle completo. `continue` no lo termina: solo avanza a la próxima vuelta.

### Bucles infinitos

Un bucle infinito repite su bloque sin que una condición llegue a ser falsa. Puede escribirse intencionalmente con `while (true)` o `for (;;)`.

```csharp
while (true)
{
    // Repetir hasta que una condición interna ejecute break o return.
}
```

Conviene usarlo solo cuando hay una salida clara, por ejemplo una tecla para terminar. Si no hay salida, el programa seguirá ejecutando el bucle.

### Leer una tecla con `Console.ReadKey`

`Console.ReadKey()` espera a que se presione una tecla y devuelve información sobre ella. Con `true` evita que la tecla aparezca escrita en la consola; `.Key` permite revisar cuál tecla se presionó.

```csharp
ConsoleKey key = Console.ReadKey(true).Key;

if (key == ConsoleKey.Escape)
{
    Console.WriteLine("Se presionó Escape.");
}
```

Esto sirve para interacciones donde no se necesita escribir una línea completa, como salir de un juego al presionar Escape.

### `return` para salir de un método

`return` termina el método actual inmediatamente. Si el método devuelve un valor, `return` también entrega ese valor; en un método `void`, se puede usar solo para salir antes de llegar al final.

```csharp
static void WaitForEscape()
{
    while (true)
    {
        if (Console.ReadKey(true).Key == ConsoleKey.Escape)
        {
            return; // Sale de WaitForEscape, no solo del while.
        }
    }
}
```

`break` sirve para salir del bucle y continuar con el código que está después; `return`, para terminar el método completo.

[↑ Volver al índice](#toc-bucles)

## Operador de coalescencia nula ??

Se puede permitir que una variable o propiedad contenga `null` además de un valor de su tipo, agregando `?` al final del tipo:

```csharp
// No nulificable, no pueden contener un null
string firstName = "carlos";

// Nulificable, se permite la asignación null
string? lastName = null;

```

Al usar un valor nullable se debe validar antes, para evitar una excepción que rompa el programa:


```csharp
if(lastName != null)
{
    Console.WriteLine($"Apellido: {lastName}");
}
else
{
    Console.WriteLine("Apellido: (no especificado)");
}
```

Para simplificar esta validación se puede usar el operador de coalescencia nula `??`:



```csharp
Console.WriteLine($"Apellido: {lastName ?? "(no especificado)"}");
```
Si lastName es null, se retorna el valor de la derecha; de lo contrario, el valor que contenga la variable.

[↑ Volver al índice](#toc-operador-de-coalescencia-nula-)

## Operadores

Un operador es un carácter o conjunto que indica al sistema hacer una operación dando (retornando) un resultado.
### Aritméticos
  - Suma: +
  - Resta: -
  - Multiplicación: *
  - División: /
  - Módulo (resto): %


### Asignación

  - Asignación: =
  - Suma y asigna: += (`x += 2` equivale a `x = x + 2`)
  - Resta y asigna: -=
  - Multiplica y asigna: *=
  - Divide y asigna: /=
  - Módulo y asigna: %=

### Incremento y decremento

  - Incremento: ++ (`x++` suma 1 a `x`)
  - Decremento: -- (`x--` resta 1 a `x`)

### Relacionales

  - Igual a: ==
  - No igual a: !=
  - Mayor que: >
  - Menor que: <
  - Mayor o igual que: >=
  - Menor o igual que: <=

### Lógicos

  - Y lógico: &&
  - O lógico: ||
  - Negación: !

[↑ Volver al índice](#toc-operadores)

## Array

Son colecciones de elementos del mismo tipo de datos, estos tienen múltiples "casillas" enumeradas mediante un índice a partir de 0 a n-1 de elementos que conformen la colección.

Inicialización (creación) de array
`tipo[] identificador = new tipo[numeroElementos];`
`tipo[] identificador = {elemento1, elemento2.., elementoN};`
Forma simplificada
`tipo[] identificador = [elemento1, elemento2.., elementoN]`

```csharp
// Crea un array de 5 elementos, pero no inicializa los elementos
int [] numbers = new int[5];
// para ello hay que asignar sus valores mediante sus índices
numbers[0] = 10; //el 0 es el índice
numbers[1] = 11;

// Asignación directa
int [] numbersArrayDirecta = new int[] {1,10, 15, 17, 20, 25, 30};
// o forma simplificada
int [] numbersArray = [1,10, 15, 17, 20, 25, 30];
//el primer elemento tiene el índice 0
Console.WriteLine($"Primer elemento {numbersArray[0]}");
Console.WriteLine($"Tercer elemento {numbersArray[2]}");
Console.WriteLine($"El número de elementos es: {numbersArray.Length}");
```

### Índices desde el final `^`

Los índices normales de un arreglo van de `0` a `Length - 1`. El operador `^` permite contar desde el final: `^1` representa el último elemento y `^2`, el penúltimo.

```csharp
int[] numbersArray = [1, 10, 15, 17, 20, 25, 30];

// Último elemento
Console.WriteLine(numbersArray[^1]);
// Penúltimo elemento
Console.WriteLine(numbersArray[^2]);
```

### Rangos `..`

El operador `..` selecciona un rango de índices. El índice inicial se incluye y el índice final se excluye. Si se omite uno de los extremos, el rango comienza al principio o termina al final del arreglo.

```csharp
int[] numbersArray = [1, 10, 15, 17, 20, 25, 30];

int[] firstThree = numbersArray[0..3]; // Índices 0, 1 y 2.
int[] secondToFourth = numbersArray[1..4]; // Índices 1, 2 y 3.
int[] lastTwo = numbersArray[^2..]; // Desde el penúltimo hasta el final.
int[] allExceptLast = numbersArray[..^1]; // Desde el principio hasta antes del último.
```

En estos ejemplos, cada rango crea un nuevo arreglo con los elementos seleccionados.

### Buscar un elemento y obtener su índice

`System.Array.IndexOf(arreglo, valor)` devuelve el índice de la primera coincidencia. Si no encuentra el valor, devuelve `-1`; hay que validar ese resultado antes de usarlo para acceder al arreglo. La búsqueda de cadenas distingue entre mayúsculas y minúsculas.

```csharp
string[] products = ["Monitor", "Mouse", "Keyboard"];
int productIndex = System.Array.IndexOf(products, "Mouse"); // 1

if (productIndex >= 0)
{
    Console.WriteLine($"Producto encontrado: {products[productIndex]}");
}
else
{
    Console.WriteLine("Producto no encontrado.");
}
```

En un inventario con arreglos paralelos, el mismo índice identifica los datos relacionados: `products[productIndex]`, `stock[productIndex]` y `prices[productIndex]` corresponden al mismo producto. Por eso es importante comprobar que el índice sea válido antes de acceder a cualquiera de ellos.

Cuando el arreglo contiene objetos, `System.Array.Find` puede devolver directamente el primer objeto que cumple una condición. Si no encuentra ninguno, devuelve `null`; por eso el resultado se declara como nullable (`Product?`) y se comprueba antes de usarlo.

```csharp
static Product? FindByName(Product[] products, string name)
{
    return System.Array.Find(
        products,
        product => string.Equals(
            product.Name,
            name,
            StringComparison.OrdinalIgnoreCase));
}

Product? product = FindByName(products, "mouse");

if (product is not null)
{
    Console.WriteLine(product.Name);
}
```

`StringComparison.OrdinalIgnoreCase` compara nombres sin distinguir mayúsculas y minúsculas. Una búsqueda que devuelve el objeto es distinta de `Array.FindIndex`, que devuelve su posición o `-1`.

[↑ Volver al índice](#toc-array)

## Listas `List<T>`

`List<T>` es una colección ordenada y de tamaño variable. A diferencia de un arreglo, puede crecer o reducirse mientras se ejecuta el programa. `T` representa el tipo de elementos que guarda la lista.

```csharp
List<string> names = new List<string> { "Ana", "Carlos", "Juan" };

names.Add("Lucia"); // Agrega un elemento al final.
Console.WriteLine($"Total: {names.Count}"); // Cantidad actual de elementos.

foreach (string name in names)
{
    Console.WriteLine(name);
}

names.Remove("Ana"); // Quita la primera coincidencia; devuelve true si la encontró.
bool isPresent = names.Contains("Ana");
```

La colección conserva el orden de sus elementos. Se puede acceder por índice, desde `0`, igual que en un arreglo. `Count` indica cuántos elementos contiene actualmente; `Length` se usa para consultar el tamaño de un arreglo.

### Filtrar elementos con `Where`

`Where` filtra una colección según una condición y devuelve los elementos que la cumplen. La condición puede escribirse con una expresión lambda:

```csharp
List<int> numbers = [1, 2, 3, 4, 5];
var evenNumbers = numbers.Where(number => number % 2 == 0);
```

`Where` no modifica la lista original. Devuelve una secuencia que se evalúa cuando se recorre, por ejemplo, al imprimirla o enumerarla:

```csharp
foreach (int number in evenNumbers)
{
    Console.WriteLine(number);
}
```

### Unir elementos con `string.Join`

`string.Join` junta los elementos de una colección en un solo texto e inserta el separador entre ellos:

```csharp
Console.WriteLine(string.Join(", ", numbers));     // 1, 2, 3, 4, 5
Console.WriteLine(string.Join(", ", evenNumbers)); // 2, 4
```

[↑ Volver al índice](#toc-listas-listt)

## Diccionarios `Dictionary<TKey, TValue>`

`Dictionary<TKey, TValue>` guarda pares de clave y valor. Cada clave debe ser única; se usa la clave para encontrar el valor asociado, en vez de buscarlo por posición.

```csharp
Dictionary<int, string> students = new Dictionary<int, string>
{
    { 1, "Ana" },
    { 2, "Felipe" },
    { 3, "Elena" }
};

Console.WriteLine(students[1]); // Ana

foreach (KeyValuePair<int, string> student in students)
{
    Console.WriteLine($"ID: {student.Key}, Nombre: {student.Value}");
}
```

En el ejemplo, `int` es el tipo de la clave (`TKey`) y `string` el tipo del valor (`TValue`). Si se consulta una clave que no existe con `students[key]`, se lanza `KeyNotFoundException`. Para comprobar y obtener un valor sin provocar esa excepción, se puede usar `TryGetValue`:

```csharp
if (students.TryGetValue(1, out string? studentName))
{
    Console.WriteLine(studentName);
}
else
{
    Console.WriteLine("No existe un estudiante con ese ID.");
}
```

Una lista conviene cuando importa mantener elementos en orden y acceder a ellos por posición; un diccionario, cuando se necesita localizar valores mediante una clave única.

[↑ Volver al índice](#toc-diccionarios-dictionarytkey-tvalue)

## Genéricos

Los genéricos permiten escribir una clase o método que pueda trabajar con distintos tipos, sin tener que duplicar el mismo código para `int`, `string` u otros tipos. El tipo se representa con un parámetro, normalmente `T`.

Por ejemplo, este método recibe un arreglo de cualquier tipo y devuelve cuántos elementos tiene:

```csharp
static int GetArrayLength<T>(T[] array)
{
    return array.Length;
}

string[] names = ["Juan", "Luis", "Diana"];
int[] numbers = [1, 15, 20, 25, 50];

Console.WriteLine(GetArrayLength(names));   // 3
Console.WriteLine(GetArrayLength(numbers)); // 5
```

`<T>` declara el parámetro de tipo del método. Al llamarlo, el compilador deduce `T` del argumento: para `names`, `T` es `string`; para `numbers`, `T` es `int`. También se puede indicar el tipo explícitamente:

```csharp
Console.WriteLine(GetArrayLength<string>(names));
Console.WriteLine(GetArrayLength<int>(numbers));
```

La ventaja es que se escribe una sola implementación y se reutiliza con varios tipos. Si un método necesita operaciones especiales sobre `T`, el compilador no puede asumir que esas operaciones existen; más adelante se pueden usar restricciones (`where`) para indicar qué tipos acepta el genérico.

### Clases genéricas

Una clase también puede recibir un parámetro de tipo. Así puede guardar o procesar distintos tipos de datos sin crear una clase diferente para cada uno.

```csharp
class Box<T>
{
    public T? Content { get; set; }

    public void Show()
    {
        Console.WriteLine($"Contenido: {Content}");
    }
}
```

Al crear el objeto se indica qué tipo tendrá `T`. Por ejemplo, `Box<int>` guarda un entero y `Box<string>` guarda texto:

```csharp
Box<int> numberBox = new Box<int> { Content = 50 };
Box<string> stringBox = new Box<string> { Content = "Hola, mundo" };

numberBox.Show();  // Contenido: 50
stringBox.Show();  // Contenido: Hola, mundo
```

En cada objeto, `T` queda reemplazado por el tipo indicado entre `< >`. `T?` permite que `Content` también tenga el valor `null` cuando el tipo lo admite; con tipos de valor como `int`, para permitir null se usa `int?`.

[↑ Volver al índice](#toc-genéricos)

## Constantes

Una constante es un dato que su valor no se puede cambiar una vez inicializado. Se usa la palabra `const` seguido de una típica declaración `tipo identificador = valor`; la nomenclatura sigue la nomenclatura de nombramiento de propiedades o variables locales según la ubicación de su declaración.

```csharp
partial class Program
{
    const string Mundo = "Hola";
    static void Main(string[] args)
    {
        const string mundo = "Mundo";
        Console.WriteLine(Mundo + " " + mundo + "!");
    }
}
```

Si se intenta modificar un valor de una constante se provocará un error en la compilación.

> En algunos códigos se podrán ver constantes en UPPER_CASE en algunas ocasiones o código viejo, pero esta nomenclatura viene de otros lenguajes; en C# la convención es PascalCase.

[↑ Volver al índice](#toc-constantes)

## Instrucción `switch` y expresión `switch`

La **instrucción `switch`** ejecuta un bloque de código según el caso que coincida. La **expresión `switch`** produce un valor que se puede asignar a una variable o devolver desde un método.

### Instrucción `switch`

Cada `case` define un caso. El bloque `default` es opcional y se ejecuta si ningún caso coincide. En este ejemplo, `break` termina la ejecución del `switch`.

```csharp
int option = 2;

switch (option)
{
    case 1:
        Console.WriteLine("Crear archivo.");
        break;

    case 2:
        Console.WriteLine("Abrir archivo.");
        break;

    case 3:
        Console.WriteLine("Cerrar archivo.");
        break;

    default:
        Console.WriteLine("Opción inválida.");
        break;
}
```

Se pueden agrupar varios `case` para que compartan el mismo bloque.

```csharp
int option = 2;

switch (option)
{
    case 1:
    case 2:
        Console.WriteLine("La opción requiere un nombre de archivo.");
        break;

    case 3:
        Console.WriteLine("La opción no requiere un nombre de archivo.");
        break;

    default:
        Console.WriteLine("Opción inválida.");
        break;
}
```

Siempre debe de existir un break para cada case; de lo contrario, el compilador fallará (incluso para el default), si se requiere duplicar funcionalidad en diferentes casos, es recomendable mover el código a otro método o función.

### Expresión `switch`

Cada rama tiene la forma `patrón => resultado`. Las ramas se evalúan de arriba hacia abajo y la expresión devuelve el resultado de la primera que coincide. El patrón `_` coincide con cualquier valor y se coloca al final para cubrir los casos restantes.

```csharp
int option = 2;

string action = option switch
{
    1 => "Crear archivo",
    2 => "Abrir archivo",
    3 => "Cerrar archivo",
    _ => "Opción inválida"
};

Console.WriteLine(action); // Abrir archivo
```

### Patrones con comparaciones

Se pueden usar patrones como `< 0` o `>= 10` y combinar condiciones con `and`, como en `>= 5 and <= 9`. Si dos patrones pueden coincidir con el mismo valor, se coloca primero el más específico.

```csharp
int number = -5;

string description = number switch
{
    < 0 => "Negativo",
    0 => "Cero",
    _ => "Positivo"
};

Console.WriteLine(description); // Negativo
```

[Instrucción `switch` · Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/csharp/language-reference/statements/selection-statements) · [Expresión `switch` · Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/csharp/language-reference/operators/switch-expression)

[↑ Volver al índice](#toc-instrucción-switch-y-expresión-switch)

## Pruebas unitarias con xUnit

[xUnit](https://xunit.net/) es un framework para escribir pruebas unitarias. Un proyecto de pruebas es un proyecto aparte que referencia al proyecto que se quiere probar.

### Crear los proyectos y ligarlos

```bash
mkdir 02-HolaMundoXunit
cd 02-HolaMundoXunit

dotnet new console -n HolaMundo        # Proyecto con el código a probar.
dotnet new xunit -n HolaMundo.Tests    # Proyecto de pruebas con xUnit.

# Agrega al proyecto de pruebas una referencia al proyecto principal.
dotnet add HolaMundo.Tests/HolaMundo.Tests.csproj reference HolaMundo/HolaMundo.csproj
```

`dotnet add reference` agrega este elemento a `HolaMundo.Tests.csproj`:

```xml
<ItemGroup>
  <ProjectReference Include="../HolaMundo/HolaMundo.csproj" />
</ItemGroup>
```

Opcionalmente, se puede crear una solución para agrupar los dos proyectos. Así se pueden compilar y probar juntos desde la carpeta raíz, y la extensión C# Dev Kit de VS Code los muestra en el explorador de pruebas.

```bash
dotnet new sln -n HolaMundo
dotnet sln add HolaMundo/HolaMundo.csproj HolaMundo.Tests/HolaMundo.Tests.csproj
```

### Escribir una prueba

Para usar una clase desde el proyecto de pruebas, hay que declararla `public`.

```csharp
// HolaMundo/Greeter.cs
namespace HolaMundo;

public static class Greeter
{
    public static string GetMessage()
    {
        return "Hola, mundo";
    }
}
```

El atributo `[Fact]` marca un método como prueba. `Assert.Equal(esperado, actual)` falla si los valores no son iguales.

```csharp
// HolaMundo.Tests/GreeterTests.cs
using HolaMundo;

namespace HolaMundo.Tests;

public class GreeterTests
{
    [Fact]
    public void GetMessage_ReturnsHelloWorld()
    {
        string actual = Greeter.GetMessage();

        Assert.Equal("Hola, mundo", actual);
    }
}
```

### Ejecutar las pruebas

```bash
dotnet test HolaMundo.Tests
```

```
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

Para ver más detalle de lo que hace el comando:

```bash
dotnet test -v detailed                            # Detalle de MSBuild y NuGet. -v diag da todavía más.
dotnet test --logger "console;verbosity=detailed"  # Detalle de cada prueba.
```

### Problema: `dotnet test` se queda colgado en el restore

**Síntoma:** `dotnet test` o `dotnet restore` se quedan detenidos en `Determining projects to restore...` y no muestran ningún error. Con `-v detailed` se ve que el último paso es `Restoring packages for ...HolaMundo.Tests.csproj...`.

**Causa:** NuGet necesita descargar los paquetes de xUnit desde `api.nuget.org`. Si la red anuncia IPv6 pero no lo enruta, el cliente HTTP de .NET espera la conexión IPv6 indefinidamente. Se puede confirmar con `curl`:

```bash
curl -4 -I https://api.nuget.org/v3/index.json   # IPv4: responde.
curl -6 -I https://api.nuget.org/v3/index.json   # IPv6: timeout.
```

**Solución:** desactivar IPv6 para .NET con la variable de entorno `DOTNET_SYSTEM_NET_DISABLEIPV6`.

```bash
DOTNET_SYSTEM_NET_DISABLEIPV6=1 dotnet restore
```

Cuando los paquetes ya están en la caché (`~/.nuget/packages`), `dotnet test` funciona sin la variable. Para que el problema no vuelva a aparecer al instalar paquetes nuevos, se agrega la variable a `~/.zshrc`:

```bash
export DOTNET_SYSTEM_NET_DISABLEIPV6=1
```

También se puede corregir en la red. En macOS: Ajustes del Sistema → Red → la conexión → Detalles → TCP/IP, y cambiar "Configurar IPv6" a "Solo enlace local".

[↑ Volver al índice](#toc-pruebas-unitarias-con-xunit)
