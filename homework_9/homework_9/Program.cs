namespace homework_9 
{
    using System;
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое n (n <= 20): ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите действительное число лямбда: ");
            double lambda = Convert.ToDouble(Console.ReadLine());

            double[] a = new double[n];
            for (int i = 0; i < n; i++)
            {
                int k = i + 1;
                double fact = 1;
                for (int j = 1; j <= k; j++)
                {
                    fact = fact * j;
                }
                a[i] = Math.Pow(lambda, k) / fact * Math.Exp(-lambda);
            }
            Console.WriteLine("Исходный массив: ");
            PrintArray(a);

            ChangeToSums(a);
            Console.WriteLine("Массив после замены на суммы: ");
            PrintArray(a);

            Double sum = SumOfDiffs(a);
            Console.WriteLine("Сумма модулей разностей: " + sum.ToString("F3"));

            double[] b = DiffWithNumber(a, lambda);
            Console.WriteLine("Разности элементов и лямбда: ");
            PrintArray(b);
        }

        static void PrintArray(double[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i].ToString("F3") + " ");
            }
            Console.WriteLine();
        }
        
        static void ChangeToSums(double[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                arr[i] = arr[i] + arr[i - 1];
            }
        }

        static double SumOfDiffs(double[] arr)
        {
            double sum = 0;
            for (int i = 1; i < arr.Length - 1; i++)
            {
                sum = sum + Math.Abs(arr[i - 1] - arr[i + 1]);
            }
            return sum;
        }

        static double[] DiffWithNumber(double[] arr, double a)
        {
            double[] result = new double[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                result[i] = arr[i] - a;
            }
            return result;
        }
    }
}
