using System;

class PuertasMagicas
{
    static void Main()
    {
        // Puerta 1 - Puerta del Tiempo
        Console.WriteLine("Bienvenido a la Puerta del Tiempo");
        Console.WriteLine("Para abrirla, debes ser mayor de 18 años.");

        // Pedir datos al usuario
        Console.Write("Ingresa tu año de nacimiento: ");
        int nacimiento = int.Parse(Console.ReadLine());

        Console.Write("Ingresa tu edad actual: ");
        int edad = int.Parse(Console.ReadLine());

        // Condición para abrir la Puerta 1
        if (edad > 18 && nacimiento % 2 == 0)
        {
            Console.WriteLine("La Puerta del Tiempo se abre!. Puedes pasar.");
        }
        else
        {
            Console.WriteLine("La puerta sigue cerrada... No cumples las condiciones.");
        }

        // Puerta 2 - Puerta de los Sabios
        Console.WriteLine("\nBienvenido a la Puerta de los Sabios");
        Console.WriteLine("Responde correctamente:");
        Console.Write("¿Cuál es la capital de Francia? (Escribe tu respuesta): ");
        string respuesta = Console.ReadLine();

        // Condición para abrir la Puerta 2
        if (respuesta.ToLower() == "parís" || respuesta.ToLower() == "paris")
        {
            Console.WriteLine("Respuesta correcta!. La puerta se abre.");
        }
        else
        {
            Console.WriteLine("Incorrecto. La puerta permanece cerrada.");
        }

        // Puerta 3 - Puerta del Equilibrio
        Console.WriteLine("\nBienvenido a la Puerta del Equilibrio");
        Console.WriteLine("Debes ingresar un número entre 1 y 100.");
        Console.Write("Si el número es divisible entre 3 y 5, la puerta se abrirá: ");
        int numero = int.Parse(Console.ReadLine());

        // Condición para abrir la Puerta 3
        if (numero >= 1 && numero <= 100 && numero % 3 == 0 && numero % 5 == 0)
        {
            Console.WriteLine($"El número {numero} es mágico! La puerta se abre.");
        }
        else
        {
            Console.WriteLine("El número no cumple las condiciones. La puerta sigue cerrada.");
        }
    }
}