using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp_Matrix
{
    public static class Homework1
    {
        public static void Run()
        {
            Console.WriteLine("Введите данные первого абитуриента\n");

            Console.Write("ФИО: ");
            string name1 = Console.ReadLine();

            Console.Write("Средний балл: ");
            double score1 =
                double.Parse(Console.ReadLine());

            Console.Write("Баллы достижений: ");
            int points1 =
                int.Parse(Console.ReadLine());

            Applicant applicant1 =
                new Applicant(
                    name1,
                    score1,
                    points1,
                    DateTime.Now);

            Console.WriteLine();


            Console.WriteLine("Введите данные второго абитуриента\n");

            Console.Write("ФИО: ");
            string name2 = Console.ReadLine();

            Console.Write("Средний балл: ");
            double score2 =
                double.Parse(Console.ReadLine());

            Console.Write("Баллы достижений: ");
            int points2 =
                int.Parse(Console.ReadLine());

            Applicant applicant2 =
                new Applicant(
                    name2,
                    score2,
                    points2,
                    DateTime.Now);

            Console.WriteLine("\nИНФОРМАЦИЯ\n");

            Console.WriteLine(applicant1);
            Console.WriteLine("-------------------");
            Console.WriteLine(applicant2);

            Console.WriteLine("\nСРАВНЕНИЕ\n");

            if (applicant1 > applicant2)
            {
                Console.WriteLine(
                    $"{applicant1.FullName} лучше.");
            }
            else
            {
                Console.WriteLine(
                    $"{applicant2.FullName} лучше.");
            }

            Console.WriteLine("\nПРОВЕРКА ПОСТУПЛЕНИЯ\n");

            Console.WriteLine(
                $"{applicant1.FullName}: " +
                $"{Admission.CheckApplicant(applicant1)}");

            Console.WriteLine(
                $"{applicant2.FullName}: " +
                $"{Admission.CheckApplicant(applicant2)}");
        }
    }
}
