using SAM_Allowed_Transaction.Business;
using SAPbobsCOM;
using System.Collections.Generic;
using System.Globalization;
 

namespace BCM_SoldTo.Business
{
    class VariablesGlobales
    {
        public static SAPbouiCOM.Application SBO_Application;
        public static List<ItemValidValue> ouiNon = new List<ItemValidValue>();
        public static System.Resources.ResourceManager resLanguage;

        public static CultureInfo Language;

        static public ICompany SBOCompany;

        public static bool oBubbleEvent = true;
    }
}
