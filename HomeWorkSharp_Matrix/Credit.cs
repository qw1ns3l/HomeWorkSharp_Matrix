using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp_Matrix
{
    public class Credit
    {
        private string fullName;
        private double amount;

        private static double percent = 15;

        public Credit(
            string fullName,
            double amount)
        {
            this.fullName = fullName;
            this.amount = amount;
        }

        public static Credit operator -(
            Credit credit,
            double payment)
        {
            credit.amount -= payment;

            return credit;
        }

        public static double GetPercent()
        {
            return percent;
        }

        public override string ToString()
        {
            return $"Заёмщик: {fullName}\n" +
                   $"Сумма кредита: {amount}";
        }
    }
}
