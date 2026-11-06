# NOTAS: C#

### Sintaxy Basica

`using` es par impotar biblioteca

`ImplicitUsings`, importa automaticamente las librerias mas utilizadas del systema

> C# es case sesitive.

Conveciónes 
 - nombres des propiedades, Metdodo y clases en pascal case
 - variables en camel case

Comentarios
 
```c#
// Comentario 1 linea
/*
Comentario
Multiple
Linea 
*/
```

### Tipos de datos

#### Numericos

```c# 
// Números enteros
int integerNumber = 0;

// Numeros con mayor presicion, decimales
// se usa el prefijo "d"
double decimalNumber = 4.1416d;

// Números con decimales
// se usa el prefijo "f"
float floatingNumber = 274f;

// Números enteros grandes
// - se puede usar un separador "_" para separar las sifras y mejorar la legibildad
// se usa el prefijo "L"
long LongNumber = 333_222_100L;

// Mayor precisión, recomedado para operaciones monetarias
// se usa el prefijo "m"
decimal monetaryNumber = 99.99m;
```  

> - `int.MaxValue`
> - `double.MaxValue`
> - `float.MaxValue`
> - `long.MaxValue`
> - `decimal.MaxValue`  
> 
> Retornam el número maximos soportado.

`var` juntos con los prefijos se puede unsar para infer los tipos de datos:

```c# 
var integerNumber = 0;
var decimalNumber = 4.1416d;
var floatingNumber = 274f;
var LongNumber = 333_222_100L;
var monetaryNumber = 99.99m;
```  

#### Strings

Tipo de dato para almacenar cadenas de caracteres

Para definir un string es el texto entre comillas `" "`

string name = "Francisco";

Los string son objetos y tiene variedad de métodos y propiedades con cual trabajar:

ej:
```c#
String name = "Francisco";

// Retorna el numero de caracteres;
int length = name.Length;

//retorna el string en mayusculas
int nameUpper = name.toUpper()         
```

##### Operacioenes
Un string se puede unir mediante las operaciones de concatenacion e interpolación

- **Concatenar** es unir string mediante el poerador `+`
```c#
string name = "Francisco";
string cocatenatedString = "Hola" + name;
```
- **Interpolar** remplaza un fragmeto en el string mediante `{variable}`
  
```c#
string name = "Francisco";
string iterpolatedString = $"Hola {name}";

// detro de la interpolacion puedes llamar métodos o propiedades y/o hacer operaciones
iterpolatedString = $"Hola {name.toUpper()}, {10 + 5}, {name.Length + 2}";
```

- Casting, convertir un tipo de dato a String

```c#
int number = 13;
// todos los objetos tienen un metodo toString()
Console.WriteLine(number.toString());
Console.WriteLine(isString.toString());

// WriteLine transforma el tipo de dato a estring, por que puede quedar implicito
Console.WriteLine(number);
Console.WriteLine(isString);

// C# infiere el tipo de dato en las operaciones y usa el toString de manerea implicita

string number = "10" + 10;
Console.log(number); // Salida 1010, no 20, el primer operando es un string, c# transforma el segundo en un string interpretando el operador + como una concatenación

```

### Output/Input

####  Output, Console.Write/Console.WriteLine

Para imprimir en consola se pueden usar los métodos `Console.Write(string)` y `Console.WriteLine(string)`, el segundo a parte de scribir el string en consola agrega un retorno (enter) al final de la linea, el primero solo imprime el texto del string

### Input, Console.ReadLine(): String|null

Para leer input de la consola se usa el método `Console.ReadLine()`, este se debe de manejar con cuidad ya que el retorno puede ser un string o bine un null.



 ### Fechas, DateTime

 El manejo de fechas se puede realizar con el Objeto DateTime

 ```c#

DateTime now = DateTime.Now; // Retorna la fecha actual con hr
DateTime today = DateTime.Today; // Retorna la fecha actual a las 00:00
DateTime nowWeekAgo = now.AddDays(-7); // Agrega Dias, Si es negativo Resta.
DateTime customDate = new DateTime(2025, 3, 2); // Crea un DateTime con una fecha especifica
DayOfWeek weekDay =  now.DayOfWeek; //retorna el dia de la semana (objeto DayOfWeek)

```

#### DateTime.toString(Format)

el método toString de DateTime acepta un formato para representar la fecha
```c#
day = new DateTime(2026, 8, 10);
day.ToString("dd/MM//yyy"); // retorno ej: 10/08/2026
```

