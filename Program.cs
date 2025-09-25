
    // datos capturados del usuario
    Console.WriteLine("Ingrese el primer número:");
    int num1 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Ingrese el segundo número:");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Ingrese el tercer número:");
    int num3 = Convert.ToInt32(Console.ReadLine());

    // comparacion de los numeros
    string resultado = EncontrarMayor(num1, num2, num3);

    // imprimir resultado
    Console.WriteLine(resultado);

    // metodo para encontrar el mayor de tres 
    static string EncontrarMayor(int a, int b, int c)
    {
        if (a == b && b == c)
        {
            return $"Todos los números son iguales: {a}";
        }
        else if (a == b && a > c)
        {
            return $"El primer y segundo número son los mayores e iguales: {a}";
        }
        else if (a == c && a > b)
        {
            return $"El primer y tercer número son los mayores e iguales: {a}";
        }
        else if (b == c && b > a)
        {
            return $"El segundo y tercer número son los mayores e iguales: {b}";
        }
        else if (a > b && a > c)
        {
            return $"El número mayor es: {a}";
        }
        else if (b > a && b > c)
        {
            return $"El número mayor es: {b}";
        }
        else // c > a && c > b
        {
            return $"El número mayor es: {c}";
        }
    }
