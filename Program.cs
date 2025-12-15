using System;

namespace EjerciciosBusqueda
{
    // ==========================================
    // CLASE CON LA LÓGICA DE BÚSQUEDA
    // ==========================================
    public class MetodosBusqueda
    {
        // -------------------------------------------------------
        // 1. BÚSQUEDA SECUENCIAL (LINEAL)
        // Recorre todo el arreglo elemento por elemento.
        // Complejidad: O(n)
        // -------------------------------------------------------
        public int BusquedaLineal(int[] arreglo, int datoAEncontrar)
        {
            // Recorremos desde el índice 0 hasta el final
            for (int i = 0; i < arreglo.Length; i++)
            {
                // Si encontramos el dato, retornamos su posición (índice)
                if (arreglo[i] == datoAEncontrar)
                {
                    return i;
                }
            }
            // Si termina el ciclo y no lo encontramos, retornamos -1
            return -1;
        }

        // -------------------------------------------------------
        // 2. BÚSQUEDA BINARIA
        // Divide el arreglo repetidamente a la mitad.
        // ¡REQUISITO!: El arreglo DEBE estar ordenado previamente.
        // Complejidad: O(log n)
        // -------------------------------------------------------
        public int BusquedaBinaria(int[] arreglo, int datoAEncontrar)
        {
            int izquierda = 0;
            int derecha = arreglo.Length - 1;

            while (izquierda <= derecha)
            {
                // Calculamos el punto medio
                int medio = (izquierda + derecha) / 2;

                // Caso 1: ¡Lo encontramos justo en el medio!
                if (arreglo[medio] == datoAEncontrar)
                {
                    return medio;
                }

                // Caso 2: El dato es mayor que el medio, buscamos en la mitad derecha
                if (datoAEncontrar > arreglo[medio])
                {
                    izquierda = medio + 1;
                }
                // Caso 3: El dato es menor, buscamos en la mitad izquierda
                else
                {
                    derecha = medio - 1;
                }
            }

            // Si salimos del while, el dato no existe
            return -1;
        }
    }

    // ==========================================
    // PROGRAMA PRINCIPAL (MAIN)
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            MetodosBusqueda busquedas = new MetodosBusqueda();

            // Datos de prueba (Desordenados inicialmente)
            int[] datos = { 15, 2, 8, 1, 90, 34, 12, 5, 20 };
            int objetivo = 34;

            Console.WriteLine("--- EJERCICIOS DE MÉTODOS DE BÚSQUEDA ---");
            Console.WriteLine("Datos originales: " + string.Join(", ", datos));
            Console.WriteLine("Dato a buscar: " + objetivo + "\n");


            // --- EJERCICIO 1: BÚSQUEDA LINEAL ---
            Console.WriteLine("1. Ejecutando Búsqueda Lineal...");
            int indiceLineal = busquedas.BusquedaLineal(datos, objetivo);

            if (indiceLineal != -1)
                Console.WriteLine($"   ¡Encontrado! Está en la posición (índice): {indiceLineal}");
            else
                Console.WriteLine("   Dato no encontrado.");


            // --- EJERCICIO 2: BÚSQUEDA BINARIA ---
            Console.WriteLine("\n2. Ejecutando Búsqueda Binaria...");

            // PASO CRÍTICO: Para la binaria, PRIMERO debemos ordenar
            Console.WriteLine("   (Ordenando el arreglo primero...)");
            Array.Sort(datos);
            Console.WriteLine("   Arreglo ordenado: " + string.Join(", ", datos));

            int indiceBinario = busquedas.BusquedaBinaria(datos, objetivo);

            if (indiceBinario != -1)
                Console.WriteLine($"   ¡Encontrado! Ahora está en la posición (índice): {indiceBinario}");
            else
                Console.WriteLine("   Dato no encontrado.");


            // --- PRUEBA DE DATO INEXISTENTE ---
            Console.WriteLine("\n3. Prueba con dato que no existe (999)...");
            int resultadoFalso = busquedas.BusquedaBinaria(datos, 999);
            Console.WriteLine($"   Resultado de búsqueda: {resultadoFalso} (Significa 'No encontrado')");

            Console.WriteLine("\nPresiona cualquier tecla para finalizar...");
            Console.ReadKey();
        }
    }
}