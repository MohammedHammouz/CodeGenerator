using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGeneratorsDataacess
{
    internal class clsDataSettings
    {
        public static string ReadDatabaseName(string Database="master")
        {
             string ConnectionString = $"Server=.;Database={Database};User Id=sa;Password=123456;";
            return ConnectionString;
        }
        
    }
        
    
}
