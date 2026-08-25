using System;
using System.Linq;
using System.Globalization;

namespace Biblioteca
{
    internal class Validaciones
    {
        // Valida que el usuario ingrese un número entero
        public static int LeerEntero(string mensaje)
        {
            int numero;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Dato inválido. Ingrese un número: ");
            }

            return numero;
        }

        // Valida que el usuario no deje un texto vacío
        public static string LeerTexto(string mensaje)
        {
            Console.Write(mensaje);

            string texto = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(texto) ||
                   !texto.All(c => char.IsLetter(c) || c == ' '))
            {
                Console.Write("Dato inválido. Ingrese solo letras: ");
                texto = Console.ReadLine();
            }

            return texto;
        }

        // Valida que el usuario ingrese una fecha válida
       public static DateTime LeerFecha(string mensaje)
{
    DateTime fecha;

    Console.Write(mensaje);

    while (!DateTime.TryParseExact(
        Console.ReadLine(),
        "dd/MM/yyyy",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out fecha))
    {
        Console.Write("Fecha inválida. Ingrese nuevamente: ");
    }

    return fecha;
}
    }
}
