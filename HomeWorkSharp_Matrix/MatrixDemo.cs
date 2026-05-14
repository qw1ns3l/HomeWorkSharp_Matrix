using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HomeWorkSharp_Matrix
{
    public static class MatrixDemo
    {
        public static void Run()
        {
            Console.Write("Количество строк: ");
            int rows =
                int.Parse(Console.ReadLine());

            Console.Write("Количество столбцов: ");
            int cols =
                int.Parse(Console.ReadLine());


            Matrix matrix1 =
                new Matrix(rows, cols);

            Matrix matrix2 =
                new Matrix(rows, cols);


            Console.WriteLine(
                "\nВвод первой матрицы");

            matrix1.Input();


            Console.WriteLine(
                "\nВвод второй матрицы");

            matrix2.Input();


            Console.WriteLine(
                "\nПервая матрица");

            matrix1.Print();


            Console.WriteLine(
                "\nВторая матрица");

            matrix2.Print();


            Console.WriteLine(
                "\nСложение матриц");

            Matrix sum =
                matrix1 + matrix2;

            sum.Print();


            Console.WriteLine(
                "\nВычитание матриц");

            Matrix sub =
                matrix1 - matrix2;

            sub.Print();


            Console.WriteLine(
                "\nУмножение матрицы на число");

            Matrix multNumber =
                matrix1 * 2;

            multNumber.Print();


            Console.WriteLine(
                "\nСложение матрицы и числа");

            Matrix plusNumber =
                matrix1 + 5;

            plusNumber.Print();


            Console.WriteLine(
                "\nВычитание числа");

            Matrix minusNumber =
                matrix1 - 3;

            minusNumber.Print();


            if (matrix1 > matrix2)
            {
                Console.WriteLine(
                    "\nПервая матрица больше.");
            }
            else if (matrix1 < matrix2)
            {
                Console.WriteLine(
                    "\nВторая матрица больше.");
            }
            else
            {
                Console.WriteLine(
                    "\nМатрицы равны.");
            }


            if (rows == cols)
            {
                Console.WriteLine(
                    "\nУмножение матриц");

                Matrix multiply =
                    matrix1 * matrix2;

                multiply.Print();
            }
            else
            {
                Console.WriteLine(
                    "\nУмножение матриц невозможно.");
            }
        }
    }
}
