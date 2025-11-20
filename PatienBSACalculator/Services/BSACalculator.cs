using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatienBSACalculator.Services
{
    public static class BsaCalculator
    {
        public static decimal CalculateDuBois(decimal weight, decimal height)
        {
            return (decimal)(0.007184 *
                Math.Pow((double)weight, 0.425) *
                Math.Pow((double)height, 0.725));
        }

        public static decimal CalculateMosteller(decimal weight, decimal height)
        {
            return (decimal)(0.016667 *
                Math.Pow((double)weight, 0.5) *
                Math.Pow((double)height, 0.5));
        }
    }
}
