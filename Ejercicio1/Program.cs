using System;

Console.Write("Ingrese el costo total: ");
decimal costo = decimal.Parse(Console.ReadLine());

Console.Write("Ingrese el número de participantes: ");
int participantes = int.Parse(Console.ReadLine());

try
{
    decimal pago = costo / participantes;
    Console.WriteLine("Cada persona debe pagar: " + pago);
}
catch (DivideByZeroException)
{
    Console.WriteLine("Error: no se puede dividir entre cero.");
}
