using CodeGeneratorsDataacess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGeneratorsBusiness
{
    public class clsCodeGeneratorBusiness
    {
        public static DataTable GetAllTable()
        {
            return clsCodeGeneratorData.GetAllTable();
        }
        public static DataTable GetDataBaseTables(string DataBaseName)
        {
            return clsCodeGeneratorData.GetDataBaseTables(DataBaseName);
        }

        public static Func<string,string, DataTable> GetDataBaseColumns = (TableName,DataBaseName) =>
            clsCodeGeneratorData.GetDataBaseTablesColumns(TableName, DataBaseName);
        public static Func<string, string, DataTable> GetTableInfo = (TableName, DataBaseName) =>
            clsCodeGeneratorData.GetTableInfo(TableName, DataBaseName);

    }
}
