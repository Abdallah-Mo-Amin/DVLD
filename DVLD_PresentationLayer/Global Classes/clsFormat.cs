using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_PresentationLayer.Global_Classes
{
    static public class clsFormat
    {
        public static string DateToShort(DateTime d1)
        {
            return d1.ToString("dd-MMM-yyyy");
        }
    }
}
