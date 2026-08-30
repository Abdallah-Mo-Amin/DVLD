using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DVLD_PresentationLayer.Global_Classes
{
    public class clsValidation
    {
        public static bool ValidateEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool IsInteger(string Number)
        {
            return int.TryParse(Number, out int result);
        }

        public static bool IsDecimal(string Number)
        {
            return decimal.TryParse(Number, out decimal result);

        }

        public static bool IsNumber(string Number)
        {
            return (IsInteger(Number)  || IsDecimal(Number));
        }

    }
}
