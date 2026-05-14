using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp_Matrix
{
    public static class Homework2
    {
        public static void Run()
        {
            Console.WriteLine("ВКЛАД\n");

            Console.Write("ФИО вкладчика: ");
            string depName = Console.ReadLine();

            Console.Write("Сумма вклада: ");
            double depAmount =
                double.Parse(Console.ReadLine());

            Deposit deposit =
                new Deposit(depName, depAmount);

            Console.WriteLine("\nДо ++");
            Console.WriteLine(deposit);

            deposit++;

            Console.WriteLine("\nПосле ++");
            Console.WriteLine(deposit);

            Console.WriteLine(
                $"Процентная ставка: " +
                $"{Deposit.GetPercent()}%");


            Console.WriteLine("\nКРЕДИТ\n");

            Console.Write("ФИО заёмщика: ");
            string creditName = Console.ReadLine();

            Console.Write("Сумма кредита: ");
            double creditAmount =
                double.Parse(Console.ReadLine());

            Credit credit =
                new Credit(creditName, creditAmount);

            Console.WriteLine("\nДо платежа");
            Console.WriteLine(credit);

            Console.Write("\nВведите платёж: ");
            double payment =
                double.Parse(Console.ReadLine());

            credit = credit - payment;

            Console.WriteLine("\nПосле платежа");
            Console.WriteLine(credit);

            Console.WriteLine(
                $"Процентная ставка: " +
                $"{Credit.GetPercent()}%");
        }
    }
}
