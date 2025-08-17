using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Promedio de 5 enteros ===\n");

        int[] numeros = new int[5];

        // (a) Solicitar 5 números enteros con validación
        for (int i = 0; i < numeros.Length; i++)
        {
            numeros[i] = LeerEntero($"Ingresa el número entero #{i + 1}: ");
        }

        // (b) Usar una función que reciba el arreglo y devuelva el promedio
        double promedio = Promedio(numeros);

        // (c) Pedir carnet y mostrar la lista con el carnet al final
        Console.Write("\nIngresa tu carnet (sin espacios): ");
        string carnet = (Console.ReadLine() ?? "").Trim();

        Console.WriteLine("\nNúmeros ingresados:");
        Console.WriteLine("[{0}]", string.Join(", ", numeros));

        Console.WriteLine("Lista con carnet al final:");
        Console.WriteLine("[{0}{1}]",
            string.Join(", ", numeros),
            string.IsNullOrEmpty(carnet) ? "" : $", {carnet}");

        // (d) Mostrar promedio con dos decimales
        Console.WriteLine($"\nPromedio: {promedio:F2}");

        Console.WriteLine("\nFin. Presiona ENTER para salir...");
        Console.ReadLine();
    }

    // -------- Funciones requeridas --------

    // Valida que el dato sea entero; si no, vuelve a pedirlo
    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int valor))
                return valor;

            Console.WriteLine("⚠️ Debe ser un número ENTERO. Intenta de nuevo.\n");
        }
    }

    // Recibe el arreglo y calcula el promedio
    static double Promedio(int[] datos)
    {
        long suma = 0;
        foreach (var n in datos) suma += n;
        return datos.Length == 0 ? 0 : (double)suma / datos.Length;
    }
}
