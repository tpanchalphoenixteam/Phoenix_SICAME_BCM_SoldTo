using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Runtime.InteropServices;

namespace BCM_SoldTo.Business
{
    class SysFormSalesDocuments
    {
        private Form form = null;
        private EditText addressBCM_SoldTo = null;

        private string table = "";
        private EditText editTCardCode = null;
        private EditText editTCardName = null;

        public BPAddresses BPAddresses { get; private set; }

        public SysFormSalesDocuments()
        {
            VariablesGlobales.SBO_Application.ItemEvent += new _IApplicationEvents_ItemEventEventHandler(SBO_Application_ItemEvent);
            VariablesGlobales.SBO_Application.FormDataEvent += new _IApplicationEvents_FormDataEventEventHandler(SBO_Application_FormDataEvent);
        }
 
        private void SBO_Application_FormDataEvent(ref BusinessObjectInfo BusinessObjectInfo, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                if (BusinessObjectInfo.BeforeAction) { return; }
                if (!BusinessObjectInfo.ActionSuccess) { return; }

                switch (BusinessObjectInfo.FormTypeEx)
                {
                    case "133":
                    case "139":
                    case "149":
                    case "140":
                    case "180":
                    case "65300":
                    case "179":
                    case "60091":
                    {
                        switch (BusinessObjectInfo.EventType)
                        {
                            case BoEventTypes.et_FORM_DATA_LOAD:
                                {
                                    form = VariablesGlobales.SBO_Application.Forms.Item(BusinessObjectInfo.FormUID);
  
                                    break;
                                }
                        }
                        break;
                    }
                }
            }
            catch (Exception err)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.SetStatusBarMessage("FormDataEvent : " + err.Message, BoMessageTime.bmt_Medium, true);
            }
        }

 
        private void SBO_Application_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            if (pVal.BeforeAction) { return; }
 

            try
            {
                switch (pVal.FormType)
                {
                    case 133:
                    case 139:
                    case 149:
                    case 140:
                    case 180:
                    case 65300:
                    case 179:
                    case 60091:
                        form = VariablesGlobales.SBO_Application.Forms.Item(pVal.FormUID);
                        switch (pVal.EventType)
                        {
                            case BoEventTypes.et_FORM_LOAD:
                                {
                                    MoveUserDefinedFieldToSystemForm(ref pVal);

 
                                    editTCardCode = (EditText)form.Items.Item("4").Specific;
                                    editTCardName = (EditText)form.Items.Item("54").Specific;
                                    editTCardCode.ValidateAfter += CardCodeValidateAfter;
                                    editTCardName.ValidateAfter += CardCodeValidateAfter;
 

                                    break;
                                }

                            case BoEventTypes.et_CLICK:
                                {
                                    if (pVal.ItemUID == "114") { form.PaneLevel = 6; }
                                    break;
                                }

                            case BoEventTypes.et_COMBO_SELECT:
                                {
                                    if (pVal.ItemUID == "BCMUSE") { DisplayAdressToSoldOrNot(pVal); }

                                    break;
                                }

                            case BoEventTypes.et_FORM_CLOSE:
                                VariablesGlobales.SBO_Application.ItemEvent -= new _IApplicationEvents_ItemEventEventHandler(SBO_Application_ItemEvent);
                                VariablesGlobales.SBO_Application.FormDataEvent -= new _IApplicationEvents_FormDataEventEventHandler(SBO_Application_FormDataEvent);
                               
      
                                editTCardCode.ValidateAfter -= CardCodeValidateAfter;  
                                editTCardName.ValidateAfter -= CardCodeValidateAfter;
                        

                                break;
                        }

                        break;
                }
            }
            catch (Exception err)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.SetStatusBarMessage("BCM_SolTo_ItemEvent : " + err.Message, BoMessageTime.bmt_Medium, true);
            }
        }


        //private void CardCodeValidateAfter(object sboObject, SBOItemEventArg pVal)
        //{
        //    //string cardCode = string.Empty;
        //    if (SAPbouiCOM.Framework.Application.SBO_Application.Forms.Item(pVal.FormUID).Mode != BoFormMode.fm_ADD_MODE) { return; }
        //    if (!SAPbouiCOM.Framework.Application.SBO_Application.Forms.Item(pVal.FormUID).Visible) { return; }
        //    //if (!string.IsNullOrEmpty(VariablesGlobales.SBO_Application.Forms.ActiveForm.DataSources.DBDataSources.Item("ORDR").GetValue("CardCode", 0).ToString()))
        //    //{
        //    //    cardCode = VariablesGlobales.SBO_Application.Forms.ActiveForm.DataSources.DBDataSources.Item("ORDR").GetValue("CardCode", 0).ToString();
        //    //}

        //    string cardCode = VariablesGlobales.SBO_Application.Forms.ActiveForm.DataSources.DBDataSources.Item("ORDR").GetValue("CardCode", 0).ToString();
        //    string fatherCard = VariablesGlobales.SBO_Application.Forms.ActiveForm.DataSources.DBDataSources.Item("OCRD").GetValue("FatherCard", 0).ToString();
        //    if (cardCode == "") { return; }
        //    if (fatherCard == "") { return; }

        //    EventFilters filters = null;

        //    try
        //    {
        //        filters = VariablesGlobales.SBO_Application.GetFilter(); 
        //        VariablesGlobales.SBO_Application.SetFilter(null);  

        //        ((EditText)SAPbouiCOM.Framework.Application.SBO_Application.Forms.Item(pVal.FormUID).Items.Item("BCMSOLDTO").Specific).Value = "";
        //        ((EditText)SAPbouiCOM.Framework.Application.SBO_Application.Forms.Item(pVal.FormUID).Items.Item("BCMSOLDTO").Specific).Value =  GetAdressBCM_SoldTo(fatherCard);
        //    }
        //    catch (Exception e)
        //    {
        //        string msg = "SOLDTO_CardCodeValidateAfter: " + e.Message;
        //        throw new Exception(msg);
        //    }
        //    finally
        //    {
        //        VariablesGlobales.SBO_Application.SetFilter(filters);  
        //    }
        //}
        private void CardCodeValidateAfter(object sboObject, SBOItemEventArg pVal)
        {
            // Only react to a real user change, not navigation or a form load
            if (!pVal.ItemChanged || pVal.InnerEvent) return;

            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.Item(pVal.FormUID);
            if (oForm.Mode != BoFormMode.fm_ADD_MODE) return;
            if (!oForm.Visible) return;

            // Choose the header table from the form type
            string headerTable;
            switch (oForm.TypeEx)
            {
                case "139": headerTable = "ORDR"; break;  // Sales Order
                case "140": headerTable = "ODLN"; break;  // Delivery
                case "133": headerTable = "OINV"; break;  // A/R Invoice
                case "149": headerTable = "OQUT"; break;  // Sales Quotation
                default: return;
            }

            string cardCode = oForm.DataSources.DBDataSources.Item(headerTable)
                                   .GetValue("CardCode", 0).Trim();
            if (string.IsNullOrEmpty(cardCode)) return;

            // Read FatherCard from the database (OCRD is not a data source on this form)
            string fatherCard = GetFatherCard(cardCode);
            if (string.IsNullOrEmpty(fatherCard)) return;

            EventFilters filters = null;
            try
            {
                filters = VariablesGlobales.SBO_Application.GetFilter();
                VariablesGlobales.SBO_Application.SetFilter(null);

                var edt = (EditText)oForm.Items.Item("BCMSOLDTO").Specific;
                edt.Value = GetAdressBCM_SoldTo(fatherCard);
            }
            catch (Exception e)
            {
                throw new Exception("SOLDTO_CardCodeValidateAfter: " + e.Message);
            }
            finally
            {
                if (filters != null) VariablesGlobales.SBO_Application.SetFilter(filters);
            }
        }

        //private string GetFatherCard(string cardCode)
        //{
        //    SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)
        //        VariablesGlobales.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
        //    try
        //    {
        //        rs.DoQuery($"SELECT \"FatherCard\" FROM OCRD WHERE \"CardCode\" = '{cardCode.Replace("'", "''")}'");
        //        return rs.EoF ? "" : rs.Fields.Item(0).Value.ToString().Trim();
        //    }
        //    finally
        //    {
        //        System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
        //    }
        //}

        private string GetFatherCard(string cardCode)
        {
            SAPbobsCOM.Company oCompany = (SAPbobsCOM.Company)
                SAPbouiCOM.Framework.Application.SBO_Application.Company.GetDICompany();

            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)
                oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            try
            {
                rs.DoQuery($"SELECT \"FatherCard\" FROM OCRD WHERE \"CardCode\" = '{cardCode.Replace("'", "''")}'");
                return rs.EoF ? "" : rs.Fields.Item(0).Value.ToString().Trim();
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
            }
        }
        private void DisplayAdressToSoldOrNot(ItemEvent pVal)
         {
            try
            {
                string cardCode = ((EditText)form.Items.Item("4").Specific).Value;
                if (cardCode != "")
                  {
                    if (pVal.ItemUID == "BCMUSE")
                    {
                        Item useToSold = form.Items.Item("BCMUSE");
                         ComboBox combotemUseSoldTo = (ComboBox)useToSold.Specific;
                        ((EditText)SAPbouiCOM.Framework.Application.SBO_Application.Forms.Item(pVal.FormUID).Items.Item("BCMSOLDTO").Specific).Value = "";

                        if (combotemUseSoldTo.Selected.Value == "Y")
                        {
                            ((EditText)SAPbouiCOM.Framework.Application.SBO_Application.Forms.Item(pVal.FormUID).Items.Item("BCMSOLDTO").Specific).Value = GetAdressBCM_SoldTo(VariablesGlobales.SBO_Application.Forms.ActiveForm.DataSources.DBDataSources.Item("OCRD").GetValue("FatherCard", 0).ToString());
                        }
                    }
                }
           }
           catch (Exception err)
            {
                 SAPbouiCOM.Framework.Application.SBO_Application.SetStatusBarMessage("DisplayAdressToSoldOrNot : " + err.Message, BoMessageTime.bmt_Medium, true);
            }
         }


        private static string GetAdressBCM_SoldTo(string fatherCard)
        {
            BusinessPartners oBP_Consolidation = (BusinessPartners)VariablesGlobales.SBOCompany.GetBusinessObject(BoObjectTypes.oBusinessPartners);
            CompanyService cs = VariablesGlobales.SBOCompany.GetCompanyService();
            AddressService addrService = (AddressService)cs.GetBusinessService(ServiceTypes.AddressService);
            AddressParams addrParam = (AddressParams)addrService.GetDataInterface(AddressServiceDataInterfaces.asAddressParams);
            AddressReturnParams addrRetParam = (AddressReturnParams)addrService.GetDataInterface(AddressServiceDataInterfaces.asAddressReturnParams);

            try
            {

                if (oBP_Consolidation.GetByKey(fatherCard))
                {
                    addrParam.Building = oBP_Consolidation.Addresses.BuildingFloorRoom.ToString();
                    addrParam.Block = oBP_Consolidation.Addresses.Block.ToString();
                    addrParam.Address3 = oBP_Consolidation.Addresses.AddressName3.ToString();
                    addrParam.Address2 = oBP_Consolidation.Addresses.AddressName2.ToString();
                    addrParam.ZipCode = oBP_Consolidation.Addresses.ZipCode.ToString();
                    addrParam.Country = oBP_Consolidation.Addresses.Country.ToString();
                    addrParam.City = oBP_Consolidation.Addresses.City.ToString();
                    addrParam.Street = oBP_Consolidation.Addresses.Street.ToString();
                    addrParam.State = oBP_Consolidation.Addresses.State.ToString();
                    addrParam.County = oBP_Consolidation.Addresses.County.ToString();
                    addrParam.StreetNo = oBP_Consolidation.Addresses.StreetNo.ToString();
                    addrParam.AddressType = oBP_Consolidation.Addresses.AddressType.ToString();
                }

                addrRetParam = addrService.GetFullAddress(addrParam);

                
            }
            catch (Exception err)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.SetStatusBarMessage("GetAdressBCM_SoldTo : " + err.Message, BoMessageTime.bmt_Medium, true);
            }
            finally
            {
                Marshal.ReleaseComObject(oBP_Consolidation);
            }
            return addrRetParam.FullAddress;
        }

        private void MoveUserDefinedFieldToSystemForm(ref ItemEvent pVal)
        {
            try
            {
                table = SelectTable(pVal);

                Form NewForm = VariablesGlobales.SBO_Application.Forms.GetFormByTypeAndCount(pVal.FormType, pVal.FormTypeCount);
                StaticText oStaticNew;
                Item oItemExist = (Item)NewForm.Items.Item("122");  
                Item oItem1New = (Item)NewForm.Items.Add("BCM_SOLDTO", BoFormItemTypes.it_STATIC);
                oItem1New.Top = oItemExist.Top + 30;
                oItem1New.Left = oItemExist.Left;
                oItem1New.Width = oItemExist.Width;
                oItem1New.Height = oItemExist.Height;
                oItem1New.FromPane = 6;
                oItem1New.ToPane = 6;
                oItem1New.Enabled = true;
                oStaticNew = (StaticText)oItem1New.Specific;
                oStaticNew.Caption = VariablesGlobales.resLanguage.GetString("SoldToAdress", VariablesGlobales.Language);

                EditText oEditNew;
                Item Exist1 = (Item)NewForm.Items.Item("121");
                Item New1 = (Item)NewForm.Items.Add("BCMSOLDTO", BoFormItemTypes.it_EXTEDIT);
                New1.Top = Exist1.Top + 30;
                New1.Width = Exist1.Width;
                New1.Height = 60;
                New1.Left = Exist1.Left;
                New1.FromPane = 6;
                New1.ToPane = 6;
                New1.LinkTo = "BCM_SOLDTO";
                oItem1New.LinkTo = "BCMSOLDTO";
                New1.Enabled = true;
                New1.Visible = true;
                oEditNew = (EditText)New1.Specific;
                oEditNew.DataBind.SetBound(true, table, "U_BCM_DQH_SOLDTO");

                oItemExist = (Item)NewForm.Items.Item("122");  
                oItem1New = (Item)NewForm.Items.Add("BCM_USE", BoFormItemTypes.it_STATIC);
                oItem1New.Top = oItemExist.Top + 110;
                oItem1New.Left = oItemExist.Left;
                oItem1New.Width = 230;
                oItem1New.Height = oItemExist.Height;
                oItem1New.FromPane = 6;
                oItem1New.ToPane = 6;
                oItem1New.Enabled = true;
                oStaticNew = (StaticText)oItem1New.Specific;
                oStaticNew.Caption = VariablesGlobales.resLanguage.GetString("SoldToAdressUse", VariablesGlobales.Language);

                Exist1 = (Item)NewForm.Items.Item("121");
                New1 = (Item)NewForm.Items.Add("BCMUSE", BoFormItemTypes.it_COMBO_BOX);
                New1.Top = Exist1.Top + 110;
                New1.Width = 35;
                New1.Height = oItemExist.Height; ;
                New1.Left = oItem1New.Width + 10;
                New1.FromPane = 6;
                New1.ToPane = 6;
                New1.LinkTo = "BCM_USE";
                oItem1New.LinkTo = "BCMUSE";
                New1.Enabled = true;
                New1.Visible = true;
                ComboBox oCbbNew = (ComboBox)New1.Specific;
                oCbbNew.DataBind.SetBound(true, table, "U_BCM_DQH_USE");
                Folder folderContenus = (Folder)form.Items.Item("114").Specific;
                folderContenus.Select();
                folderContenus = (Folder)form.Items.Item("112").Specific;
                folderContenus.Select();
                NewForm.Refresh();
            }
            catch (Exception err)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.SetStatusBarMessage("MoveUserDefinedFieldToSystemForm : " + err.Message, BoMessageTime.bmt_Medium, true);
            }
        }

        private static string SelectTable(ItemEvent pVal)
        {
            string table = "";
            if (pVal.FormType == 133) { table = "OINV"; }
            if (pVal.FormType == 139) { table = "ORDR"; }
            if (pVal.FormType == 140) { table = "ODLN"; }
            if (pVal.FormType == 149) { table = "OQUT"; }
            if (pVal.FormType == 180) { table = "ORDN"; }
            if (pVal.FormType == 179) { table = "ORIN"; }
            if (pVal.FormType == 60091) { table = "OINV"; }
            if (pVal.FormType == 65300) { table = "ODPI"; }

            return table;
        }
    }
}
