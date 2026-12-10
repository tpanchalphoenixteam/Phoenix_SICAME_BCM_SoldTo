using SAPbouiCOM;
using BCM_SoldTo.Business;
using BCM_SoldTo.Business.Services;
using System;
using System.Resources;
 
namespace BCM_SoldTo
{
    static class Program
    {
        static void Main(string[] args)
        {
            try
            {
                SAPbouiCOM.Framework.Application oApp = null;
                if (args.Length < 1)
                    oApp = new SAPbouiCOM.Framework.Application();
                else
                    oApp = new SAPbouiCOM.Framework.Application(args[0]);

                VariablesGlobales.SBOCompany = (SAPbobsCOM.Company)SAPbouiCOM.Framework.Application.SBO_Application.Company.GetDICompany();

 
                Core.Langages.CheckedLangage(SAPbouiCOM.Framework.Application.SBO_Application.Language);

                VariablesGlobales.resLanguage = new ResourceManager("BCM_SoldTo.ResourcesFiles.Res", typeof(Program).Assembly);

 
                ServiceDB.CheckUserTablesAndFields();
 
                VariablesGlobales.SBO_Application = SAPbouiCOM.Framework.Application.SBO_Application;
                VariablesGlobales.SBO_Application.AppEvent += new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(SBO_Application_AppEvent);
  
                SysFormSalesDocuments SBOSysFormSalesDocuments = null;
                SBOSysFormSalesDocuments = new SysFormSalesDocuments();

                SetFilters();

                oApp.Run();

            }
            catch (Exception error)
            {
                System.Windows.Forms.MessageBox.Show("!! Error. " + error.Message);
            }
        }

          private static void SetFilters()
        {

            EventFilters filters = new EventFilters();
            EventFilter filter;
 
            filter = filters.Add(BoEventTypes.et_FORM_LOAD);
            filter.AddEx("133");
            filter.AddEx("139");
            filter.AddEx("140");
            filter.AddEx("149");
            filter.AddEx("180");
            filter.AddEx("65300");
            filter.AddEx("179");
            filter.AddEx("60091");

            filter = filters.Add(BoEventTypes.et_FORM_DATA_LOAD);
            filter.AddEx("133");
            filter.AddEx("139");
            filter.AddEx("140");
            filter.AddEx("149");
            filter.AddEx("180");
            filter.AddEx("65300");
            filter.AddEx("179");
            filter.AddEx("60091");

            filter = filters.Add(BoEventTypes.et_VALIDATE);
            filter.AddEx("133");
            filter.AddEx("139");
            filter.AddEx("140");
            filter.AddEx("149");
            filter.AddEx("180");
            filter.AddEx("65300");
            filter.AddEx("179");
            filter.AddEx("60091");
 

            filter = filters.Add(BoEventTypes.et_COMBO_SELECT);
            filter.AddEx("133");
            filter.AddEx("139");
            filter.AddEx("149");
            filter.AddEx("140");
            filter.AddEx("180");
            filter.AddEx("65300");
            filter.AddEx("179");
            filter.AddEx("60091");

            filter = filters.Add(BoEventTypes.et_CLICK);
            filter.AddEx("133");
            filter.AddEx("139");
            filter.AddEx("149");
            filter.AddEx("140");
            filter.AddEx("180");
            filter.AddEx("65300");
            filter.AddEx("179");
            filter.AddEx("60091");
            VariablesGlobales.SBO_Application.SetFilter(filters);
        }
 
        static void SBO_Application_AppEvent(BoAppEventTypes EventType)
        {
            switch (EventType)
            {
                case BoAppEventTypes.aet_ShutDown:
                    System.Windows.Forms.Application.Exit();
                    break;
                case BoAppEventTypes.aet_CompanyChanged:
                    Core.Langages.CheckedLangage(SAPbouiCOM.Framework.Application.SBO_Application.Language);
                    break;
                case BoAppEventTypes.aet_FontChanged:
                    break;
                case BoAppEventTypes.aet_LanguageChanged:
                    Core.Langages.CheckedLangage(SAPbouiCOM.Framework.Application.SBO_Application.Language);
                    break;
                case BoAppEventTypes.aet_ServerTerminition:
                    break;
                default:
                    break;
            }
        }
    }
}
