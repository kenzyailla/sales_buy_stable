using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace sales_buy
{


    public static class NumberConverter
    {
        // Arabic words for numbers from 0 to 19
        private static readonly string[] UnitsMap = { "صفر", "واحد", "اثنان", "ثلاثة", "أربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة", "عشرة", "أحد عشر", "اثنا عشر", "ثلاثة عشر", "أربعة عشر", "خمسة عشر", "ستة عشر", "سبعة عشر", "ثمانية عشر", "تسعة عشر" };

        // Arabic words for tens from 20 to 90
        private static readonly string[] TensMap = { "", "", "عشرون", "ثلاثون", "أربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون" };

        // Arabic words for hundreds
        private static readonly string[] HundredsMap = { "", "مائة", "مائتين", "ثلاثمائة", "أربعمائة", "خمسمائة", "ستمائة", "سبعمائة", "ثمانمائة", "تسعمائة" };

        // Main function to convert double to Arabic words
        public static string ConvertToArabicWords(double number)
        {
            if (number == 0)
                return "صفر دينار";

            string numberInWords = "";

            // Get the integer and fractional parts
            long integerPart = (long)Math.Floor(number);
            long fractionalPart = (long)Math.Round((number - integerPart) * 100);

            // Convert the integer part
            numberInWords = ConvertIntegerToArabicWords(integerPart) + " دينار";

            // If there is a fractional part (for example, 12.34)
            if (fractionalPart > 0)
            {
                //numberInWords += " فاصلة " + ConvertIntegerToArabicWords(fractionalPart);
                numberInWords += " و " + ConvertIntegerToArabicWords(fractionalPart) + " فلس";
            }

            return numberInWords;
        }

        // Function to convert an integer number to Arabic words
        private static string ConvertIntegerToArabicWords(long number)
        {
            if (number == 0)
                return "";

            if (number < 20)
                return UnitsMap[number];

            if (number < 100)
                return TensMap[number / 10] + ((number % 10 > 0) ? " و " + UnitsMap[number % 10] : "");

            if (number < 1000)
                //return HundredsMap[number / 100] + ((number % 100 > 0) ? " و " + ConvertIntegerToArabicWords(number % 100) : "");
                return HundredsMap[number / 100] + ((number % 100 > 0) ? ConvertIntegerToArabicWords(number % 100) : "");
            if (number < 1000000)
                return ConvertIntegerToArabicWords(number / 1000) + " ألف " + ((number % 1000 > 0) ? " و " + ConvertIntegerToArabicWords(number % 1000) : "");

            if (number < 1000000000)
                return ConvertIntegerToArabicWords(number / 1000000) + " مليون " + ((number % 1000000 > 0) ? " و " + ConvertIntegerToArabicWords(number % 1000000) : "");

            return ConvertIntegerToArabicWords(number / 1000000000) + " مليار " + ((number % 1000000000 > 0) ? " و " + ConvertIntegerToArabicWords(number % 1000000000) : "");
        }







        private static string ConvertWholeNumberToWords(int number)
        {
            //Implement logic to convert whole number to Arabic words
            //Example: 1234-> "ألف و مئتان و أربعة و ثلاثون"

            // This is just a placeholder. Implement your number to words logic here.
            return number.ToString(); // Replace with actual implementation
        }



        internal static object ConvertToArabicWords(decimal totalOrder)
        {
            throw new NotImplementedException();
        }

        internal static string ConvertToArabicWords(object totalAmount)
        {
            throw new NotImplementedException();
        }
    }
}




