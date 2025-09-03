using System;
using System.Globalization;

Console.Write("Ingrese la fecha de entrega (dd/MM/yyyy): ");
string fechaTexto = Console.ReadLine();

try
{
    DateTime fecha = DateTime.ParseExact(fechaTexto, "dd/MM/yyyy", CultureInfo.InvariantCulture);
    Console.WriteLine("Fecha válida: " + fecha.ToString("dd/MM/yyyy"));
}
catch (FormatException)
{
    Console.WriteLine("Error: formato incorrecto. Use dd/MM/yyyy.");
}
