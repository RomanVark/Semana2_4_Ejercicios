using System;

Console.Write("Cantidad: ");
int cantidad = int.Parse(Console.ReadLine());

Console.Write("Precio unitario: ");
decimal precio = decimal.Parse(Console.ReadLine());

try
{
    decimal subtotal = cantidad * precio;
    decimal iva = subtotal * 0.15m;
    decimal total = subtotal + iva;

    Console.WriteLine("Subtotal: " + subtotal);
    Console.WriteLine("IVA: " + iva);
    Console.WriteLine("Total: " + total);
}
catch (FormatException)
{
    Console.WriteLine("Error: formato inválido.");
}
catch (OverflowException)
{
    Console.WriteLine("Error: número fuera de rango.");
}
