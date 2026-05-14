
using System;

namespace HomeWorkSharp_Matrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1\n");
            Homework1.Run();

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Задание 2\n");
            Homework2.Run();

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Матрицы\n");
            MatrixDemo.Run();

            Console.WriteLine("\nВсе задания выполнены.");
            Console.ReadKey();
        }
    }
}

