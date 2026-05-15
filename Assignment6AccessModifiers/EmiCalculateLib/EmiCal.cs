using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmiCalculateLib
{
    public static class EmiCal
    {
        public static double EmiCalculate(double amount, double rate, double tenureYrars)
        {
            double monthlyRate = rate / (12*100);
            double tenureMonth = tenureYrars * 12;
            double power = 1;//1 month

            for(int i=0; i < tenureMonth; i++)
            {
                power = power * (1 + monthlyRate);
            }

            double Emi = (amount * monthlyRate* power)/(power-1);
            return Emi;
        }
    }
}
