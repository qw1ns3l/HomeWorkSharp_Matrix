using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp_Matrix
{
    public static class Admission
    {
        private static double passScore = 4.5;

        public static bool CheckApplicant(
            Applicant applicant)
        {
            return applicant.AverageScore >= passScore;
        }
    }
}
