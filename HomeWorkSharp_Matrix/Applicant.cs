using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp_Matrix
{
    public class Applicant
    {
        private string fullName;
        private double averageScore;
        private int achievementPoints;
        private DateTime submitDate;

        public Applicant(
            string fullName,
            double averageScore,
            int achievementPoints,
            DateTime submitDate)
        {
            this.fullName = fullName;
            this.averageScore = averageScore;
            this.achievementPoints = achievementPoints;
            this.submitDate = submitDate;
        }

        public string FullName
        {
            get { return fullName; }
        }

        public double AverageScore
        {
            get { return averageScore; }
        }

        public int AchievementPoints
        {
            get { return achievementPoints; }
        }

        public static bool operator >(
            Applicant a,
            Applicant b)
        {
            if (a.averageScore > b.averageScore)
                return true;

            if (a.averageScore == b.averageScore)
            {
                return a.achievementPoints >
                       b.achievementPoints;
            }

            return false;
        }

        public static bool operator <(
            Applicant a,
            Applicant b)
        {
            if (a.averageScore < b.averageScore)
                return true;

            if (a.averageScore == b.averageScore)
            {
                return a.achievementPoints <
                       b.achievementPoints;
            }

            return false;
        }

        public override string ToString()
        {
            return $"ФИО: {fullName}\n" +
                   $"Средний балл: {averageScore}\n" +
                   $"Личные достижения: {achievementPoints}\n" +
                   $"Дата подачи: {submitDate.ToShortDateString()}";
        }
    }
}
