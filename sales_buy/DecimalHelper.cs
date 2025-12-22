using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sales_buy
{
    public static class DecimalHelper
    {
        public static decimal ToSixDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0m;
            return Math.Round(Convert.ToDecimal(value), 6, MidpointRounding.AwayFromZero);
        }

        public static decimal ToSixDecimal(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero);
        }

        public static string FormatDecimal(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero).ToString("0.######");
        }

        public static decimal CalculateWithPrecision(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero);
        }
    }

}
