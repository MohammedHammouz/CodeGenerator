using CodeGeneratorsDataacess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CodeGeneratorsBusiness {
    public class clsCodeGeneratorBusiness
    {
        public static DataTable GetAllTable()
        {
            return clsCodeGeneratorData.GetAllTable();
        }
        public static string BuildAddAttributes(DataTable tableInfo, string PrimaryKey = "")
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn column in tableInfo.Columns)
            {
                sb.AppendLine($"{column.ColumnName}");
            }
            return sb.ToString();
        }
        public static string _AddPropertiesName(DataTable dataTableInfo)
        {
            return string.Join(Environment.NewLine, dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"\n\npublic {DictIonaryOfDataType[C.DataType.ToString()]} {C.ColumnName} " + "{get;set;}\n"));
        }
        public static string Save()
        {
            string SaveMethod = " public bool Save()\r\r{\r\r\r\r\n switch (Mode)\r\n {\r\n case enMode.AddNew:\r\n if (_AddNew())\r\n {\r\n Mode = enMode.Update;\r\n return true;\r\n }\r\n return false;\r\n\r\n case enMode.Update:\r\n return _Update();\r\n }\r\n\r\n return false;\r\n }";
            
            return SaveMethod;
        }
        
        public static string BuildAddValues(DataTable tableInfo, string PrimaryKey = "")
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn column in tableInfo.Columns)
            {
                sb.AppendLine($"@{column.ColumnName}");
            }
            return sb.ToString();
        }
        public static string _FillValuesOfPrpertiesConstructorsAddMode(DataTable dataTableInfo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn col in dataTableInfo.Columns)
            {
                sb.AppendLine($"this.{col.ColumnName} = {GetDefaultValue(DictIonaryOfDataType[col.DataType.ToString()])};");
            }
            return sb.ToString(); //return string.Join(Environment.NewLine, dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"{C.ColumnName} = {GetDefaultValue(C.ColumnName)}; ")); }
        }
        public static string BuildUpdateValues(DataTable tableInfo, string PrimaryKey = "")
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn column in tableInfo.Columns)
            {
                if (column.ColumnName.EndsWith("ID") && column.ColumnName != PrimaryKey)
                {
                    sb.AppendLine($"{column.ColumnName}= @{column.ColumnName});");
                }
            }
            return sb.ToString();
        }
        public static DataTable GetDataBaseTables(string DataBaseName)
        {
            return clsCodeGeneratorData.GetDataBaseTables(DataBaseName);
        }
        public static string _AddVariablesWithoutDataTypes(DataTable dataTableInfo)
        {
            return string.Join(",", dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"{C.ColumnName} "));
        }
        public static Func<string, string, DataTable> GetDataBaseColumns =
            (TableName, DataBaseName) =>
            clsCodeGeneratorData.GetDataBaseTablesColumns(TableName, DataBaseName);
        public static Func<string, string, DataTable> GetTableInfo =
            (TableName, DataBaseName) => clsCodeGeneratorData.GetTableInfo(TableName, DataBaseName);
        public static string GetLibraries()
        {
            string Libraries = @"using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;";
            return Libraries;
        }
        public static string _AddParametersOfConstructors(DataTable dataTableInfo)
        {
            return string.Join(",", dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"{DictIonaryOfDataType[C.DataType.ToString()]} {C.ColumnName} "));
        }
        public static string _FillValuesOfParameters(DataTable datatableInfo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn C in datatableInfo.Columns) { sb.AppendLine($"\t\tcommand.Parameters.AddWithValue(\"@{C.ColumnName}\", {C.ColumnName});"); }
            return sb.ToString(); //return string.Join(",", datatableInfo.Columns.Cast<DataColumn>().Select(C => $"\t\tcommand.Parameters.AddWithValue(\"@{C.ColumnName}, {C.ColumnName}")); }

        }
        public static string _FillValuesOfPrpertiesConstructorsWithUpdateMode(DataTable datatableInfo) {
            return string.Join(Environment.NewLine, datatableInfo.Columns.Cast<DataColumn>().Select(C => $"\t\tthis.{C.ColumnName} = {C.ColumnName};")); 
        }
        public static string _FillParameters(DataTable datatableInfo) { 
            return string.Join(",", datatableInfo.Columns.Cast<DataColumn>().Select(C => $"{DictIonaryOfDataType[C.DataType.ToString()]} {C.ColumnName}")); 
        }
        public static string GetDefaultValue(string csharpType) { 
            switch (csharpType) { 
                case "byte": 
                    return "0";
                case "sbyte": case "short": case "ushort": case "int": case "uint": case "long": case "ulong": case "float": case "double": case "decimal": 
                    return "-1"; 
                case "bool": 
                    return "false";
                case "char":
                    return "''"; 
                case "string": 
                    return $"\"\""; 
                case "DateTime": 
                    return "DateTime.Now"; 
                case "Guid": 
                    return "Guid.Empty"; 
                case "geography": 
                    return null; 
                default: 
                    if (csharpType.EndsWith("[]")) 
                        return "null"; 
                   return "null"; 
            }
            

        }
        static Dictionary<string, string> DictIonaryOfDataType = new Dictionary<string, string> { 
            { "System.Byte", "byte" }, 
            { "System.SByte", "sbyte" }, 
            { "System.Int16", "short" }, 
            { "System.UInt16", "ushort" }, 
            { "System.Int32", "int" },
            { "System.UInt32", "uint" },
            { "System.Int64", "long" },
            { "System.UInt64", "ulong" },
            { "System.Single", "float" },
            { "System.Double", "double" }, 
            { "System.Decimal", "decimal" },
            { "System.Boolean", "bool" }, 
            { "System.Char", "char" }, 
            { "System.String", "string" }, 
            { "System.DateTime", "DateTime" }, 
            { "System.TimeSpan", "TimeSpan" },
            { "System.Object", "object" },
            { "System.Guid", "Guid" }, 
            { "System.Enum", "enum" }, 
            { "System.Byte[]", "byte[]" }
        };

    }

}
