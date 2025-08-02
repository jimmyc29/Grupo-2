// PROGRAMA DE OPERACIONES BASICAS

Console.WriteLine("Ingrese el primer numero: ");
int numero1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Ingrese el segundo numero: ");
int numero2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingrese la operacion (suma, resta, multiplicacion, division): ");
string operacion = Console.ReadLine().ToLower();

switch (operacion)
{
    case "suma":
        Console.WriteLine("La suma es: " + (numero1 + numero2));
        break;
    case "resta":
        Console.WriteLine("La resta es: " + (numero1 - numero2));
        break;
    case "multiplicacion":
        Console.WriteLine("La multiplicacion es: " + (numero1 * numero2));
        break;
    case "division":
        Console.WriteLine("La division es: " + (numero1 / numero2));
        break;
    default:
        Console.WriteLine("Operacion no valida");
        break;
}

Console.WriteLine("Presione cualquier tecla para salir...");
Console.ReadKey();