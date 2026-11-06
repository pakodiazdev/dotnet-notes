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

### Tipos de datos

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
