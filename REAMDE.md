# Notas de C#

## Sintaxis básica

Una directiva `using` permite usar los tipos de un espacio de nombres sin escribir su nombre completo. Por ejemplo, puedes escribir `System.Console.WriteLine("Hola, mundo");` o usar `using System;` para abreviarlo:

```csharp
using System;

Console.WriteLine("Hola, mundo");
```

Con `ImplicitUsings` habilitado, el SDK agrega directivas `using` globales según el tipo de proyecto. En un proyecto de consola incluye `System`, así que puedes escribir directamente:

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

## Tipos de datos

### Números

```csharp
int integerNumber = 0;             // Entero de 32 bits.
double doubleNumber = 4.1416d;     // Punto flotante con más precisión que float.
float floatingNumber = 274f;       // Punto flotante de precisión simple.
long longNumber = 333_222_100L;    // Entero de 64 bits.
decimal monetaryNumber = 99.99m;   // Adecuado para importes monetarios.
```

Los sufijos `d`, `f`, `L` y `m` indican el tipo del literal. El guion bajo `_` agrupa dígitos para facilitar la lectura. `decimal` puede representar exactamente valores como `0.1m`.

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

## Entrada y salida de consola

`Console.Write()` escribe en la línea actual. `Console.WriteLine()` agrega un salto de línea al final.

`Console.ReadLine()` devuelve un `string?`. Si presionas Enter sin escribir, devuelve una cadena vacía (`""`). Al llegar al final de la entrada, devuelve `null`.

```csharp
Console.Write("Escribe tu nombre: ");
string? input = Console.ReadLine();
string customerName = input ?? "Cliente"; // Valor alternativo si input es null.
Console.WriteLine($"Hola {customerName}");
```


## Fechas con DateTime

`DateTime` representa una fecha y hora. `DateTime.Now` y `DateTime.Today` usan la hora local del equipo.

```csharp
DateTime now = DateTime.Now;                   // Fecha y hora actuales.
DateTime today = DateTime.Today;               // Fecha actual a las 00:00.
DateTime weekAgo = now.AddDays(-7);             // Fecha y hora de hace siete días.
DateTime customDate = new DateTime(2025, 3, 2); // 2 de marzo de 2025 a las 00:00.
DayOfWeek weekDay = now.DayOfWeek;              // Día de la semana.
```

`ToString(formato)` permite elegir cómo mostrar una fecha. `dd` es el día, `MM` el mes y `yyyy` el año con un mínimo de cuatro dígitos. En `"dd/MM/yyyy"`, el separador depende de la configuración cultural. Para fijar las diagonales, escríbelas entre comillas simples dentro del formato.

```csharp
DateTime day = new DateTime(2026, 8, 10);
string formattedDay = day.ToString("dd'/'MM'/'yyyy");
Console.WriteLine(formattedDay); // 10/08/2026 con el calendario gregoriano.
```

## Método `int.TryParse()`

`int.TryParse()` intenta convertir un texto a un `int`. Devuelve `true` si la conversión tiene éxito y escribe el número en la variable que se pasa con `out`. Si la conversión falla, devuelve `false` y deja esa variable en `0`.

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

Por ejemplo, `"0"` devuelve `true` y `"tres"` devuelve `false`, aunque en ambos casos `inputInt` queda en `0`. Para saber si la conversión tuvo éxito, revisa el valor booleano que devuelve el método.

`"-2"` también se convierte correctamente. Si la cantidad de un pedido debe ser positiva, comprueba además que `inputInt > 0`.

## Condicionales `if`, `else if` y `else`

- `if` ejecuta un bloque si su condición es `true`.
- `else if` evalúa otra condición si las anteriores fueron `false`. Puedes agregar varios.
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

Prueba con `5`, `-5` y `0` para recorrer las tres ramas.

[Condicionales en C# · Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/csharp/language-reference/statements/selection-statements)


## Instrucción `switch` y expresión `switch`

La **instrucción `switch`** ejecuta un bloque de código según el caso que coincida. La **expresión `switch`** produce un valor que puedes asignar a una variable o devolver desde un método.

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

Puedes agrupar varios `case` para que compartan el mismo bloque.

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

Puedes usar patrones como `< 0` o `>= 10` y combinar condiciones con `and`, como en `>= 5 and <= 9`. Si dos patrones pueden coincidir con el mismo valor, coloca primero el más específico.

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