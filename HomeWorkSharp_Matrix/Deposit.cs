using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp_Matrix
{
    public class Deposit
    {
        private string fullName;
        private double amount;

        private static double percent = 10;

        public Deposit(
            string fullName,
            double amount)
        {
            this.fullName = fullName;
            this.amount = amount;
        }

        public static Deposit operator ++(
            Deposit deposit)
        {
            deposit.amount +=
                deposit.amount * percent / 100;

            return deposit;
        }

        public static double GetPercent()
        {
            return percent;
        }

        public override string ToString()
        {
            return $"Вкладчик: {fullName}\n" +
                   $"Сумма вклада: {amount}";
        }
    }
}
