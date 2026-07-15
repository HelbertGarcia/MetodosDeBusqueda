namespace MetodosDeBusqueda.Parte2.Ejercicio2
{
    public static class ValidadorDescuentos
    {
        public static void Ejecutar()
        {
            int[] codigosDescuento = { 1024, 2048, 3056, 4096, 5120, 6144, 7168, 8192, 9216 };

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("  PARTE II: Ejercicio 2 - Validar Descuento");
            Console.WriteLine("==================================================");

            Console.WriteLine("Códigos de promoción activos:");
            Console.WriteLine(string.Join(", ", codigosDescuento));
            Console.WriteLine("--------------------------------------------------");

            Console.Write("\nIngrese el código de descuento numérico: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int codigoBuscado))
            {
                Console.WriteLine("\nVerificando validez mediante búsqueda binaria...");

                bool esValido = BuscarBinaria(codigosDescuento, codigoBuscado);

                if (esValido)
                {
                    Console.WriteLine($"\n[ÉXITO] El código '{codigoBuscado}' es VÁLIDO. ¡Descuento aplicado a su compra!");
                }
                else
                {
                    Console.WriteLine($"\n[RECHAZADO] El código '{codigoBuscado}' es INVÁLIDO o no existe en el sistema.");
                }
            }
            else
            {
                Console.WriteLine("\n[ERROR] Formato incorrecto. El código debe contener únicamente números.");
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar al menú principal...");
            Console.ReadKey();
        }

        /// <summary>
        /// Realiza una búsqueda binaria en un arreglo de enteros.
        /// Retorna true si el código existe, false en caso contrario.
        /// </summary>
        private static bool BuscarBinaria(int[] arregloOrdenado, int objetivo)
        {
            int limiteInferior = 0;
            int limiteSuperior = arregloOrdenado.Length - 1;

            while (limiteInferior <= limiteSuperior)
            {
                int medio = limiteInferior + (limiteSuperior - limiteInferior) / 2;

                if (arregloOrdenado[medio] == objetivo)
                {
                    return true; 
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

            return false; 
        }
    }
}