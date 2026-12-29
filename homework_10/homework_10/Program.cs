namespace homework_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите m (от 5 до 20): ");
            int m = int.Parse(Console.ReadLine());
            if (m < 5 || m > 20)
            {
                Console.WriteLine("Ошибка: m должно быть в диапазоне от 5 до 20.");
                return;
            }

            Console.Write("Введите n (от 5 до 20): ");
            int n = int.Parse(Console.ReadLine());
            if (n < 5 || n > 20)
            {
                Console.WriteLine("Ошибка: n должно быть в диапазоне от 5 до 20.");
                return;
            }

            Random rand = new Random();
            int[,] a = new int[m, n];
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    a[i, j] = rand.Next(0, 100);
                }
            }

            PrintArray(a);

            if (ColumsAscending(a, out int row, out int col))
            {
                Console.WriteLine("Столбцы массива упорядочены по возрастанию");
            }
            else
            {
                Console.WriteLine($"Нарушение порядка между элементами [{row}, {col}] и [{row + 1}, {col}]");
            }

            int[] sums = SumEvenInRows(a);
            for (int i = 0; i < sums.Length; i++)
            {
                Console.WriteLine($"Сумма четных элементов в строке {i}: {sums[i]}");
            }
        }

        static void PrintArray(int[,] a)
        {
            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    Console.Write($"{a[i, j], 4}");
                }
                Console.WriteLine();
            }
        }

        static bool ColumsAscending(int[,] a, out int row, out int col)
        {
            row = -1;
            col = -1;
            for (int j = 0; j < a.GetLength(1); j++)
            {
                for (int i = 0; i < a.GetLength(0) - 1; i++)
                {
                    if (a[i, j] > a[i + 1, j])
                    {
                        row = i;
                        col = j;
                        return false;
                    }
                }
            }
            return true;
        }

        static int[] SumEvenInRows(int[,] a)
        {
            int[] sums = new int[a.GetLength(0)];
            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    if (a[i, j] % 2 == 0)
                    {
                        sums[i] += a[i, j];
                    }
                }
            }
            return sums;
        }
    }
}
