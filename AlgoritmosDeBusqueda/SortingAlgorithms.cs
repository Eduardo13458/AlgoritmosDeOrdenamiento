using System;

namespace SortingExercises
{
    public static class SortingAlgorithms
    {
        // helper: Método para intercambiar valores (Clean Code: evita repetir lógica)
        private static void Swap(int[] array, int indexA, int indexB)
        {
            int temp = array[indexA];
            array[indexA] = array[indexB];
            array[indexB] = temp;
        }

        // 1. BUBBLE SORT (Ordenamiento Burbuja)
        public static void BubbleSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        Swap(array, j, j + 1);
                    }
                }
            }
        }

        // 2. INSERTION SORT (Ordenamiento por Inserción)
        public static void InsertionSort(int[] array)
        {
            int n = array.Length;
            for (int i = 1; i < n; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
        }

        // 3. SELECTION SORT (Ordenamiento por Selección)
        public static void SelectionSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }
                Swap(array, minIndex, i);
            }
        }

        // 4. SHELL SORT
        public static void ShellSort(int[] array)
        {
            int n = array.Length;
            // Empezamos con un salto grande y lo reducimos
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = array[i];
                    int j;
                    for (j = i; j >= gap && array[j - gap] > temp; j -= gap)
                    {
                        array[j] = array[j - gap];
                    }
                    array[j] = temp;
                }
            }
        }

        // 5. GNOME SORT (Algoritmo del Gnomo)
        public static void GnomeSort(int[] array)
        {
            int index = 0;
            while (index < array.Length)
            {
                if (index == 0 || array[index] >= array[index - 1])
                {
                    index++;
                }
                else
                {
                    Swap(array, index, index - 1);
                    index--;
                }
            }
        }

        // 6. MERGE SORT (Ordenamiento por Mezcla)
        public static void MergeSort(int[] array)
        {
            SortMerge(array, 0, array.Length - 1);
        }

        private static void SortMerge(int[] array, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;
                SortMerge(array, left, mid);
                SortMerge(array, mid + 1, right);
                Merge(array, left, mid, right);
            }
        }

        private static void Merge(int[] array, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] leftArray = new int[n1];
            int[] rightArray = new int[n2];

            Array.Copy(array, left, leftArray, 0, n1);
            Array.Copy(array, mid + 1, rightArray, 0, n2);

            int i = 0, j = 0, k = left;

            while (i < n1 && j < n2)
            {
                if (leftArray[i] <= rightArray[j]) array[k++] = leftArray[i++];
                else array[k++] = rightArray[j++];
            }

            while (i < n1) array[k++] = leftArray[i++];
            while (j < n2) array[k++] = rightArray[j++];
        }

        // 7. HEAP SORT (Ordenamiento por Montículos)
        public static void HeapSort(int[] array)
        {
            int n = array.Length;

            // Construir el heap (reorganizar el array)
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(array, n, i);

            // Extraer elementos uno por uno
            for (int i = n - 1; i > 0; i--)
            {
                Swap(array, 0, i); // Mover la raíz actual al final
                Heapify(array, i, 0); // Llamar heapify en el heap reducido
            }
        }

        private static void Heapify(int[] array, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && array[left] > array[largest])
                largest = left;

            if (right < n && array[right] > array[largest])
                largest = right;

            if (largest != i)
            {
                Swap(array, i, largest);
                Heapify(array, n, largest);
            }
        }
    }
}