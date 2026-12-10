using SAPbobsCOM;
using BCM_SoldTo.Core;
using System;
using System.Collections.Generic;
 using System.Runtime.InteropServices;
 using System.Windows.Forms;
using System.Globalization;

namespace BCM_SoldTo.Business.Services
{
    class ServiceDB
    {
        struct UserTable { public string name; public string description; public BoUTBTableType type; }
        struct UserField { public string name; public string table; public string description; public BoFieldTypes type; public BoFldSubTypes subType; public int size; public bool mandatory; public List<UserFieldValue> values; public string defaultValue; public Dictionary<string, string> translations; public string tableLien; }
        struct UserFieldValue { public string value; public string description; }

        private static List<UserFieldValue> ouinon = new List<UserFieldValue>
          {
             new UserFieldValue { value ="Y", description = "Yes"},
             new UserFieldValue { value ="N", description = "No"},
         };

 
        private static UserTable[] userstables = new UserTable[]
        {
         };


 
        private static UserField[] userFields = new UserField[]
        {
 
             new UserField { table = "OQUT", name = "BCM_DQH_SOLDTO", description = "Facturation consolidée",  type = BoFieldTypes.db_Alpha, size = 254 },
             new UserField { table = "OQUT", name = "BCM_DQH_USE", description = "Utiliser l adresse  Facturation consolidée ",  type = BoFieldTypes.db_Alpha, size = 1, values = ouinon, defaultValue="Y"},
          };


 
        private static string QueryFindUserField = "SELECT \"AliasID\" FROM \"CUFD\" WHERE  \"TableID\" = '{0}' AND \"AliasID\" = '{1}'";
        private static string QueryFindUserTable = "SELECT \"TableName\" FROM \"OUTB\" WHERE \"TableName\" = '{0}'";
        private static string QueryFindLanguageCode = "SELECT \"Code\" FROM \"OLNG\" WHERE \"ShortName\" = UPPER('{0}')";

 
        static public void CheckUserTablesAndFields()
        {
 
            foreach (UserTable table in userstables) { AddUserTable(table); }
 
            foreach (UserField field in userFields) { AddUserField(field); }
        }

 
        private static void AddUserTable(UserTable table)
        {
            try
            {
                if (TableExists(table.name)) { return; }

                UserTablesMD user_tables = (UserTablesMD)VariablesGlobales.SBOCompany.GetBusinessObject(BoObjectTypes.oUserTables);

                user_tables.TableName = table.name;
                user_tables.TableDescription = table.description;
                user_tables.TableType = table.type;

                int retVal = user_tables.Add();

                if (retVal != 0)
                {
                    int errCode = 0;
                    string errMsg = "";
                    MessageBox.Show("Error create table " + errCode + " - " + errMsg);
                    VariablesGlobales.SBOCompany.GetLastError(out errCode, out errMsg);
                    throw new Exception(string.Format("", table.name, errMsg));
                }

                Marshal.ReleaseComObject(user_tables);
                user_tables = null;
                GC.Collect();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error create table " + e.Message);
                Application.Exit();
            }
        }

 
        private static void AddUserField(UserField field)
        {
            try
            {
                bool fieldExist = FieldExists(field.table, field.name);

                if (!fieldExist)
                {
                    UserFieldsMD user_fields = (UserFieldsMD)VariablesGlobales.SBOCompany.GetBusinessObject(BoObjectTypes.oUserFields);

                    user_fields.TableName = field.table;
                    user_fields.Name = field.name;
                    user_fields.Description = field.description;
                    user_fields.Mandatory = field.mandatory ? BoYesNoEnum.tYES : BoYesNoEnum.tNO;
                    user_fields.Type = field.type;
                    user_fields.SubType = field.subType;
                    user_fields.DefaultValue = !string.IsNullOrEmpty(field.defaultValue) ? field.defaultValue : null;
                    if (field.type == BoFieldTypes.db_Numeric && field.size > 0)
                    {
                        user_fields.EditSize = field.size;
                    }
                    else if (field.type == BoFieldTypes.db_Alpha)
                    {
                        user_fields.Size = (field.size > 0) ? field.size : 64;
                    }
                    user_fields.LinkedTable = field.tableLien;
 
                    if (field.values != null)
                    {
                        foreach (UserFieldValue value in field.values)
                        {
                            user_fields.ValidValues.Description = value.description;
                            user_fields.ValidValues.Value = value.value;
                            user_fields.ValidValues.Add();
                        }
                    }

                    int retVal = user_fields.Add();

                    if (retVal != 0)
                    {
                        if (retVal != 2035)
                        {
                            int errCode = 0;
                            string errMsg = "";
                            VariablesGlobales.SBOCompany.GetLastError(out errCode, out errMsg);
                            MessageBox.Show("Error create field 1 Exit " + string.Format("", field.name, field.table, errMsg) + " - " + errCode + " - " + errMsg);
                            throw new Exception(string.Format("", field.name, field.table, errMsg));
                        }
                    }
                    else
                    {
                        if (field.translations == null || field.translations.Count == 0) return;

                        string userFieldKey = VariablesGlobales.SBOCompany.GetNewObjectKey();
                        string userFiledCode = "";
                        VariablesGlobales.SBOCompany.GetNewObjectCode(out userFiledCode);

 
                        MultiLanguageTranslations oMultiLang = default(MultiLanguageTranslations);
                        oMultiLang = (MultiLanguageTranslations)VariablesGlobales.SBOCompany.GetBusinessObject(BoObjectTypes.oMultiLanguageTranslations);
                        oMultiLang.TableName = "CUFD";
                        oMultiLang.FieldAlias = "Descr";
                        oMultiLang.PrimaryKeyofobject = "OCPI                 " + userFieldKey.Substring(5) ; 
 
                        foreach (KeyValuePair<string, string> kv in field.translations)
                        {
                            oMultiLang.TranslationsInUserLanguages.LanguageCodeOfUserLanguage = GetLanguageCode(kv.Key);
                            oMultiLang.TranslationsInUserLanguages.Translationscontent = kv.Value;
                            oMultiLang.TranslationsInUserLanguages.Add();
                        }

                        if (oMultiLang.Add() != 0)
                        {
                            int errCode = 0;
                            string errMsg = "";
                            VariablesGlobales.SBOCompany.GetLastError(out errCode, out errMsg);
                            MessageBox.Show("ERROR Create Field  2 " + string.Format("", field.name, field.table, errMsg));
                            Application.Exit();
                            throw new Exception(string.Format("", field.name, field.table, errMsg));
                        }
                        Marshal.ReleaseComObject(oMultiLang);
                    }

                    Marshal.ReleaseComObject(user_fields);
                    user_fields = null;
                    GC.Collect();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("ERROR Create Field  3  " + e.Message);
                Application.Exit();
            }
        }

 
        private static bool FieldExists(string tableName, string fieldName)
        {
            bool result = false;
            try
            {
                Recordset recordset = (Recordset)VariablesGlobales.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);

                recordset.DoQuery(string.Format(QueryFindUserField, tableName, fieldName));
                result = !recordset.EoF;

                Marshal.ReleaseComObject(recordset);
            }
            catch (Exception e)
            {
                MessageBox.Show("ERROR Check Field " + e.Message);
                Application.Exit();
            }
            return result;
        }
 
        private static bool TableExists(string tableName)
        {
            bool result = false;

            try
            {
                Recordset recordset = (Recordset)VariablesGlobales.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                recordset.DoQuery(string.Format(QueryFindUserTable, tableName));
                result = !recordset.EoF;

                Marshal.ReleaseComObject(recordset);
            }
            catch (Exception e)
            {
                MessageBox.Show("ERROR Check Field " + e.Message);
                Application.Exit();
            }
            return result;
        }
        private static int GetLanguageCode(string langName)
        {
            int result = 0;
            try
            {
                Recordset recordset = (Recordset)VariablesGlobales.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                recordset.DoQuery(string.Format(QueryFindLanguageCode, langName));
                result = recordset.EoF ? -1 : Utils.ParseSafeInt(recordset.Fields.Item(0).Value.ToString());

                Marshal.ReleaseComObject(recordset);
            }
            catch (Exception e)
            {
                MessageBox.Show("ERROR Get Langage " + e.Message);
                Application.Exit();
            }
            return result;
        }

    }
}
