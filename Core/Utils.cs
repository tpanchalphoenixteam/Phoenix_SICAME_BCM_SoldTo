using System;
 using System.Globalization;
 
namespace BCM_SoldTo.Core
{
    class Utils
    {
        static public Double EPSILON = 0.000001;



        static public int ParseSafeInt(string s)
        {
            int result = 0;
            int.TryParse(s, out result);
            return result;
        }
        static public float ParseSafeFloat(string s)
        {
            float result = 0;
            if (float.TryParse(s, out result))
            {
                return result;
            }
            if (float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
 
            return 0;
        }
        static public Double ParseSafeDouble(string s)
        {
            Double result = 0;
            if (Double.TryParse(s, out result))
            {
                return result;
            }
            if (Double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
 
            return 0;
        }
        static public Decimal ParseSafeDecimal(string s)
        {
            Decimal result = 0;
            if (Decimal.TryParse(s, out result))
            {
                return result;
            }
            if (Decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
 
            return 0;
        }
        public static bool IsEqual(double d1, double d2)
        {
            return Math.Abs(d1 - d2) < EPSILON;    
        }
        public static bool IsEqual(decimal d1, decimal d2)
        {
            return d1 == d2;      
        }

        static public DateTime ParseSafeDateTime(string s)
        {
            DateTime result = DateTime.Now;
            DateTime.TryParse(s, out result);
            return result;
        }
    }
}
