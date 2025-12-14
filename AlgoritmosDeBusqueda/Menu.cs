using System;

namespace SortingExercises
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EJERCICIOS DE ALGORITMOS DE ORDENAMIENTO ===\n");

            // 1. Prueba Bubble Sort
            RunTest("Bubble Sort",
                new int[] { 64, 34, 25, 12, 22, 11, 90 },
                SortingAlgorithms.BubbleSort);

            // 2. Prueba Insertion Sort
            RunTest("Insertion Sort",
                new int[] { 12, 11, 13, 5, 6 },
                SortingAlgorithms.InsertionSort);

            // 3. Prueba Selection Sort
            RunTest("Selection Sort",
                new int[] { 64, 25, 12, 22, 11 },
                SortingAlgorithms.SelectionSort);

            // 4. Prueba Shell Sort
            RunTest("Shell Sort",
                new int[] { 9, 8, 3, 7, 5, 6, 4, 1 },
                SortingAlgorithms.ShellSort);

            // 5. Prueba Gnome Sort
            RunTest("Gnome Sort",
                new int[] { 34, 2, 10, -9, 5 },
                SortingAlgorithms.GnomeSort);

            // 6. Prueba Merge Sort
            RunTest("Merge Sort",
                new int[] { 38, 27, 43, 3, 9, 82, 10 },
                SortingAlgorithms.MergeSort);

            // 7. Prueba Heap Sort
            RunTest("Heap Sort",
                new int[] { 1, 12, 9, 5, 6, 10 },
                SortingAlgorithms.HeapSort);

            Console.WriteLine("\nTodos los ejercicios finalizados. Presiona una tecla.");
            Console.ReadKey();
        }

        // Método genérico para ejecutar y mostrar las pruebas (Clean Code: DRY Principle)
        static void RunTest(string algorithmName, int[] data, Action<int[]> sortMethod)
        {
            Console.WriteLine($"--- {algorithmName} ---");
            Console.Write("Original:  ");
            PrintArray(data);

            // Ejecutar el algoritmo
            sortMethod(data);

            Console.Write("Ordenado:  ");
            PrintArray(data);
            Console.WriteLine();
        }

        static void PrintArray(int[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
    }
}