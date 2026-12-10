 
using BCM_SoldTo.Business;
using System.Globalization;

namespace BCM_SoldTo.Core
{
    class Langages
    {
 
            static public void CheckedLangage(SAPbouiCOM.BoLanguages Language)
            {
                switch (Language)
                {
                    case SAPbouiCOM.BoLanguages.ln_English:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("en");
                        break;
                    }
                    case SAPbouiCOM.BoLanguages.ln_Italian:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("it");
                        break;
                    }
                    case SAPbouiCOM.BoLanguages.ln_French:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("fr");
                        break;
                    }
                    case SAPbouiCOM.BoLanguages.ln_German:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("de");
                        break;
                    }
                    case SAPbouiCOM.BoLanguages.ln_Spanish:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("es");
                        break;
                    }
                    case SAPbouiCOM.BoLanguages.ln_Portuguese:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("pt");
                        break;
                    }
                    case SAPbouiCOM.BoLanguages.ln_Dutch:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("nl");
                        break;
                    }
                    default:
                    {
                        VariablesGlobales.Language = CultureInfo.GetCultureInfo("en");   
                        break;
                    }
                }
            }
        }
}
