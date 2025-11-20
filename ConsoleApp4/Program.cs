using System;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] precio = new int[10] { 150, 200, 355, 477, 500, 689, 700, 850, 55, 100 };
            int[] ventasporproducto = new int[precio.Length];
            int totalItems = 0;
            int totalRevenue = 0;

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("----- Menu de Productos -----");
                Console.WriteLine("1. Quesadillas - $150");
                Console.WriteLine("2. Tacos - $200");
                Console.WriteLine("3. Tortas - $355");
                Console.WriteLine("4. Burritos - $477");
                Console.WriteLine("5. Enchiladas - $500");
                Console.WriteLine("6. Tamales - $689");
                Console.WriteLine("7. Chiles Rellenos - $700");
                Console.WriteLine("8. Sopes - $850");
                Console.WriteLine("9. Agua Fresca - $55");
                Console.WriteLine("10. Refresco - $100");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione un producto: ");

                opcion = int.Parse(Console.ReadLine());

                if (opcion >= 1 && opcion <= 10)
                {

                    int indice = opcion - 1;
                    ventasporproducto[indice]++;
                    totalItems++;
                    int precioSeleccionado = precio[indice];
                    totalRevenue += precioSeleccionado;

                    Console.WriteLine("Venta registrada correctamente!");
                    Console.WriteLine("Presione ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (opcion != 0);
            //Mostrar resumen de ventas
            Console.Clear();
            Console.WriteLine("----- Resumen de Ventas -----");
            for (int i = 0; i < ventasporproducto.Length; i++)
            {
                if (ventasporproducto[i] > 0)
                {
                    Console.WriteLine($"Producto {i + 1}: ${ventasporproducto[i]}");
                }
            }
            Console.WriteLine($"Total de ventas: ${totalRevenue}");
            Console.WriteLine("Presione ENTER para salir...");
            Console.ReadLine();
        }
    }
}

