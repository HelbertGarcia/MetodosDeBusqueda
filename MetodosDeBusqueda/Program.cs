using MetodosDeBusqueda.Parte1.Ejercicio1;
using MetodosDeBusqueda.Parte1.Ejercicio2;
using MetodosDeBusqueda.Parte2.Ejercicio1;
using MetodosDeBusqueda.Parte2.Ejercicio2;
using MetodosDeBusqueda.Parte3.Ejercicio1;

namespace MetodosDeBusqueda
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("       MENÚ PRINCIPAL - MÉTODOS DE BÚSQUEDA       ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Parte I  - Ejercicio 1: Verificar asistencia (Secuencial)");
                Console.WriteLine("2. Parte I  - Ejercicio 2: Productos agotados (Secuencial)");
                Console.WriteLine("3. Parte II - Ejercicio 1: Buscar calificación (Binaria)");
                Console.WriteLine("4. Parte II - Ejercicio 2: Validar descuento (Binaria)");
                Console.WriteLine("5. Parte III- Ejercicio 1: Registro masivo (Externa)");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("6. EJECUTAR TODOS LOS EJERCICIOS EN ORDEN");
                Console.WriteLine("7. Salir del programa");
                Console.WriteLine("==================================================");
                Console.Write("Seleccione una opción (1-7): ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        VerificadorAsistencia.Ejecutar();
                        break;
                    case "2":
                        VerificadorProductosAgotados.Ejecutar();
                        break;
                    case "3":
                        BuscadorCalificaciones.Ejecutar();
                        break;
                    case "4":
                        ValidadorDescuentos.Ejecutar();
                        break;
                    case "5":
                        BuscadorClientes.Ejecutar();
                        break;
                    case "6":
                        VerificadorAsistencia.Ejecutar();
                        VerificadorProductosAgotados.Ejecutar();
                        BuscadorCalificaciones.Ejecutar();
                        ValidadorDescuentos.Ejecutar();
                        BuscadorClientes.Ejecutar();
                        break;
                    case "7":
                        salir = true;
                        Console.WriteLine("\nSaliendo del programa. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\n[ERROR] Opción no válida. Presione cualquier tecla para intentar de nuevo...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}