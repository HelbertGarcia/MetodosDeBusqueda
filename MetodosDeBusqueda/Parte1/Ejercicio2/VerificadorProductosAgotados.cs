namespace MetodosDeBusqueda.Parte1.Ejercicio2
{
    public static class VerificadorProductosAgotados
    {
        public static void Ejecutar()
        {
            string[] agotados = { "Laptop Intel i7", "Teclado Mecánico", "Mouse Inalámbrico", "Monitor 4K", "Cable HDMI 2.1" };

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("    PARTE I: Ejercicio 2 - Productos Agotados");
            Console.WriteLine("==================================================");

            Console.WriteLine("Lista de productos agotados en sistema:");
            for (int i = 0; i < agotados.Length; i++)
            {
                Console.WriteLine($" -> [{i}] {agotados[i]}");
            }
            Console.WriteLine("--------------------------------------------------");

            Console.Write("\nIngrese el nombre del producto a consultar: ");
            string productoBuscado = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(productoBuscado))
            {
                Console.WriteLine("\n[ERROR] Debe ingresar un nombre de producto válido.");
            }
            else
            {
                Console.WriteLine("\nBuscando en el registro de inventario...");
                int posicion = BuscarPosicionSecuencial(agotados, productoBuscado);

                if (posicion != -1)
                {
                    Console.WriteLine($"\n[AVISO] El producto '{productoBuscado}' está AGOTADO.");
                    Console.WriteLine($"Se encontró en la posición [{posicion}] de la lista de restricciones.");
                }
                else
                {
                    Console.WriteLine($"\n[DISPONIBLE] El producto '{productoBuscado}' NO está en la lista de agotados.");
                    Console.WriteLine("Por lo tanto, el cliente puede proceder con la compra.");
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar al menú principal...");
            Console.ReadKey();
        }

        /// <summary>
        /// Realiza una búsqueda secuencial y devuelve el índice del elemento.
        /// Retorna -1 si el elemento no se encuentra.
        /// </summary>
        private static int BuscarPosicionSecuencial(string[] lista, string objetivo)
        {
            for (int i = 0; i < lista.Length; i++)
            {
                if (lista[i].Equals(objetivo, StringComparison.OrdinalIgnoreCase))
                {
                    return i; 
                }
            }

            return -1; 
        }
    }
}