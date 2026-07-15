namespace MetodosDeBusqueda.Parte1.Ejercicio1
{
    public static class VerificadorAsistencia
    {
        public static void Ejecutar()
        {
            string[] nombres = { "Carlenis", "Joel", "Marcia", "Hideki", "Enmanuel", "Willy", "Carol", "Elvis" };

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("    PARTE I: Ejercicio 1 - Verificar asistencia");
            Console.WriteLine("==================================================");

            Console.WriteLine("Lista actual: " + string.Join(", ", nombres));
            Console.WriteLine("--------------------------------------------------");

            Console.Write("\nIngrese el nombre del estudiante a buscar: ");
            string nombreBuscado = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombreBuscado))
            {
                Console.WriteLine("\n[ERROR] El nombre no puede estar vacío.");
            }
            else
            {
                bool encontrado = BuscarSecuencialmente(nombres, nombreBuscado);

                Console.WriteLine("\nRealizando búsqueda secuencial...");

                if (encontrado)
                {
                    Console.WriteLine($"[RESULTADO] El estudiante '{nombreBuscado}' SÍ llegó a la clase.");
                }
                else
                {
                    Console.WriteLine($"[RESULTADO] El estudiante '{nombreBuscado}' NO se encuentra en la lista.");
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar al menú principal...");
            Console.ReadKey();
        }

        /// <summary>
        /// Realiza una búsqueda secuencial (lineal) en un arreglo de cadenas.
        /// </summary>
        private static bool BuscarSecuencialmente(string[] lista, string objetivo)
        {
            for (int i = 0; i < lista.Length; i++)
            {
                if (lista[i].Equals(objetivo, StringComparison.OrdinalIgnoreCase))
                {
                    return true; 
                }
            }

            return false; 
        }
    }
}
