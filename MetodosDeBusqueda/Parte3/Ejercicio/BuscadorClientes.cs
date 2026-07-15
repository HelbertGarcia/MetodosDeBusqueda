namespace MetodosDeBusqueda.Parte3.Ejercicio1
{
    public static class BuscadorClientes
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine(" PARTE III: Ejercicio 1 - Registro Masivo Clientes");
            Console.WriteLine("==================================================");

            Console.WriteLine("Generando base de datos masiva (100,000 cédulas)...");
            string[] baseDatosClientes = GenerarDatosMasivos(100000);

            string cedulaPrueba = baseDatosClientes[50000];

            Console.WriteLine("\n[INFO] Base de datos 'en disco' preparada.");
            Console.WriteLine($"[INFO] (Sugerencia de prueba exitosa: {cedulaPrueba})");
            Console.WriteLine("--------------------------------------------------");

            Console.Write("\nIngrese el número de cédula del cliente (Ej. 402-1234567-8): ");
            string cedulaBuscada = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(cedulaBuscada))
            {
                Console.WriteLine("\nIniciando escaneo de disco en bloques (simulado)...");

                bool encontrado = BuscarEnBloques(baseDatosClientes, cedulaBuscada);

                if (encontrado)
                {
                    Console.WriteLine($"\n[ENCONTRADO] El cliente con cédula '{cedulaBuscada}' EXISTE en el registro.");
                }
                else
                {
                    Console.WriteLine($"\n[NO ENCONTRADO] No hay clientes registrados con la cédula '{cedulaBuscada}'.");
                }
            }
            else
            {
                Console.WriteLine("\n[ERROR] Debe ingresar una cédula válida.");
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar al menú principal...");
            Console.ReadKey();
        }

        /// <summary>
        /// Simula la lectura y búsqueda en un sistema de almacenamiento externo dividiendo 
        /// el arreglo en "bloques" y añadiendo latencia artificial.
        /// </summary>
        private static bool BuscarEnBloques(string[] datosMasivos, string objetivo)
        {
            int tamañoBloque = 10000;

            for (int i = 0; i < datosMasivos.Length; i += tamañoBloque)
            {
                Thread.Sleep(100);
                Console.Write("."); 

                int limiteActual = Math.Min(i + tamañoBloque, datosMasivos.Length);

                for (int j = i; j < limiteActual; j++)
                {
                    if (datosMasivos[j] == objetivo)
                    {
                        Console.WriteLine(); 
                        return true;
                    }
                }
            }

            Console.WriteLine();
            return false;
        }

        /// <summary>
        /// Genera datos ficticios para simular una base de datos grande.
        /// </summary>
        private static string[] GenerarDatosMasivos(int cantidad)
        {
            string[] datos = new string[cantidad];
            Random rnd = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                int prefijo = rnd.Next(1, 500);
                int centro = rnd.Next(1000000, 10000000);
                int verificador = rnd.Next(0, 10);

                datos[i] = $"{prefijo:D3}-{centro}-{verificador}";
            }
            return datos;
        }
    }
}