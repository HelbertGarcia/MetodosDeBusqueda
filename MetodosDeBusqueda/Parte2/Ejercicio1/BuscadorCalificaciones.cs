namespace MetodosDeBusqueda.Parte2.Ejercicio1
{
    public static class BuscadorCalificaciones
    {
        public static void Ejecutar()
        {
            double[] notas = { 65.0, 70.5, 75.0, 82.5, 85.0, 90.0, 95.5, 98.0, 100.0 };

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("    PARTE II: Ejercicio 1 - Buscar Calificación");
            Console.WriteLine("==================================================");

            Console.WriteLine("Registro de notas finales (Ordenadas):");
            Console.WriteLine(string.Join(" | ", notas));
            Console.WriteLine("--------------------------------------------------");

            Console.Write("\nIngrese la calificación exacta que desea buscar: ");
            string entrada = Console.ReadLine();

            if (double.TryParse(entrada, out double notaBuscada))
            {
                Console.WriteLine("\nAplicando algoritmo de búsqueda binaria...");

                int posicion = BuscarBinaria(notas, notaBuscada);

                if (posicion != -1)
                {
                    Console.WriteLine($"\n[ENCONTRADO] Un estudiante obtuvo exactamente la calificación de {notaBuscada}.");
                    Console.WriteLine($"La nota se encuentra en el índice [{posicion}] del registro.");
                }
                else
                {
                    Console.WriteLine($"\n[NO ENCONTRADO] Ningún estudiante obtuvo exactamente la calificación de {notaBuscada}.");
                }
            }
            else
            {
                Console.WriteLine("\n[ERROR] Por favor, ingrese un valor numérico válido.");
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar al menú principal...");
            Console.ReadKey();
        }

        /// <summary>
        /// Realiza una búsqueda binaria en un arreglo de tipo double.
        /// Retorna el índice si lo encuentra, de lo contrario retorna -1.
        /// </summary>
        private static int BuscarBinaria(double[] arregloOrdenado, double objetivo)
        {
            int limiteInferior = 0;
            int limiteSuperior = arregloOrdenado.Length - 1;

            while (limiteInferior <= limiteSuperior)
            {
                int medio = limiteInferior + (limiteSuperior - limiteInferior) / 2;

                if (arregloOrdenado[medio] == objetivo)
                {
                    return medio;
                }

                if (arregloOrdenado[medio] < objetivo)
                {
                    limiteInferior = medio + 1;
                }
                else
                {
                    limiteSuperior = medio - 1;
                }
            }

            return -1;
        }
    }
}