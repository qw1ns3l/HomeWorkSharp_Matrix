using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp_Matrix
{
    public class Matrix
    {
        private int[,] data;

        public int Rows
        {
            get { return data.GetLength(0); }
        }

        public int Columns
        {
            get { return data.GetLength(1); }
        }

        public Matrix(int rows, int columns)
        {
            data = new int[rows, columns];
        }

        //индексатор
        public int this[int i, int j]
        {
            get { return data[i, j]; }
            set { data[i, j] = value; }
        }

        //ввод
        public void Input()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    Console.Write(
                        $"[{i},{j}] = ");

                    data[i, j] =
                        int.Parse(Console.ReadLine());
                }
            }
        }

        //вывод
        public void Print()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    Console.Write(
                        data[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        //словжение матриц
        public static Matrix operator +(
            Matrix a,
            Matrix b)
        {
            Matrix result =
                new Matrix(a.Rows, a.Columns);

            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Columns; j++)
                {
                    result[i, j] =
                        a[i, j] + b[i, j];
                }
            }

            return result;
        }

        //вычетание матрчиц
        public static Matrix operator -(
            Matrix a,
            Matrix b)
        {
            Matrix result =
                new Matrix(a.Rows, a.Columns);

            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Columns; j++)
                {
                    result[i, j] =
                        a[i, j] - b[i, j];
                }
            }

            return result;
        }

        //умножение матриц
        public static Matrix operator *(
            Matrix a,
            Matrix b)
        {
            Matrix result =
                new Matrix(a.Rows, b.Columns);

            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < b.Columns; j++)
                {
                    for (int k = 0; k < a.Columns; k++)
                    {
                        result[i, j] +=
                            a[i, k] * b[k, j];
                    }
                }
            }

            return result;
        }

        //умножение матрицы на число
        public static Matrix operator *(
            Matrix a,
            int number)
        {
            Matrix result =
                new Matrix(a.Rows, a.Columns);

            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Columns; j++)
                {
                    result[i, j] =
                        a[i, j] * number;
                }
            }

            return result;
        }

        // сложение с числом
        public static Matrix operator +(
            Matrix a,
            int number)
        {
            Matrix result =
                new Matrix(a.Rows, a.Columns);

            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Columns; j++)
                {
                    result[i, j] =
                        a[i, j] + number;
                }
            }

            return result;
        }

        //вычитание числа
        public static Matrix operator -(
            Matrix a,
            int number)
        {
            Matrix result =
                new Matrix(a.Rows, a.Columns);

            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Columns; j++)
                {
                    result[i, j] =
                        a[i, j] - number;
                }
            }

            return result;
        }

        // >
        public static bool operator >(
            Matrix a,
            Matrix b)
        {
            return a.SumElements() >
                   b.SumElements();
        }

        // <
        public static bool operator <(
            Matrix a,
            Matrix b)
        {
            return a.SumElements() <
                   b.SumElements();
        }

        private int SumElements()
        {
            int sum = 0;

            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    sum += data[i, j];
                }
            }

            return sum;
        }
    }
}
