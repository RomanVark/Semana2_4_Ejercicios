using System;

Console.Write("Nombre del cliente: ");
string nombre = Console.ReadLine();

Console.Write("WhatsApp: ");
string whatsapp = Console.ReadLine();

try
{
    Console.WriteLine("Nombre en mayúsculas: " + nombre.ToUpper());
    Console.WriteLine("Longitud del nombre: " + nombre.Length);
    Console.WriteLine("WhatsApp: " + whatsapp);
}
catch (NullReferenceException)
{
    Console.WriteLine("Error: no ingresó un nombre.");
}
