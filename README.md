# Programa Comparador de Tres Números

Este proyecto es una aplicación de consola en C# que permite al usuario ingresar tres números enteros y determina cuál de ellos es el mayor. Además, el programa identifica si hay números iguales y muestra un mensaje apropiado.

## ¿Cómo funciona?

1. **Entrada de datos:**
   - El programa solicita al usuario que ingrese tres números enteros, uno por uno.
   - Los datos se capturan usando `Console.ReadLine()` y se convierten a enteros con `Convert.ToInt32()`.

2. **Lógica de comparación:**
   - Se utiliza un método llamado `EncontrarMayor` que recibe los tres números ingresados.
   - El método compara los valores usando estructuras `if/else` para determinar:
     - Si todos los números son iguales.
     - Si dos de los números son iguales y mayores que el tercero.
     - Si hay un solo número mayor.

3. **Salida de resultados:**
   - El programa muestra en pantalla cuál es el número mayor o si existen números iguales, con un mensaje claro y descriptivo.

## Ejemplo de uso

```
Ingrese el primer número:
5
Ingrese el segundo número:
8
Ingrese el tercer número:
8
El segundo y tercer número son los mayores e iguales: 8
```

## Características
- Código simple y fácil de entender.
- Maneja todos los casos posibles de igualdad entre los números.
- Ideal para practicar estructuras de control y métodos en C#.

## Requisitos
- .NET 8
- C# 12.0

## Ejecución

1. Clona este repositorio o descarga el código fuente.
2. Abre una terminal en la carpeta del proyecto.
3. Ejecuta el comando:
   ```
   dotnet run
   ```
4. Sigue las instrucciones en pantalla para ingresar los números.

## Autor

Creado por [Fabricio Mora Gómez](https://github.com/chicho377).