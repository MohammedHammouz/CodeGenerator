using CodeGeneratorsBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CodeGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        Dictionary<string, string> DictIonaryOfDataType = new Dictionary<string, string>{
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
        DataTable tables;
        private void Form1_Load(object sender, EventArgs e)
        {
            DataTable dataTable = clsCodeGeneratorBusiness.GetAllTable();
            comboBox1.DataSource = dataTable;
            _FillCombobox1();
            _FillDataGridColumns();
            
        }
        private void _FillDataGridColumns()
        {
            if (comboBox2.SelectedValue == null)
                return;
            DataTable dt = clsCodeGeneratorBusiness.GetDataBaseColumns(comboBox2.SelectedValue.ToString(), comboBox1.SelectedValue.ToString());
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            foreach (DataRow row in dt.Rows)
            {
                dataGridView1.Columns.Add(row["COLUMN_NAME"].ToString(), row["COLUMN_NAME"].ToString());
             

            }
            if (dataGridView1.ColumnCount != 0)
            {
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
            }
            DataTable dtTableInformation = clsCodeGeneratorBusiness.GetTableInfo(comboBox2.SelectedValue.ToString(), comboBox1.SelectedValue.ToString());
            
            dataGridView1.DataSource = dtTableInformation;
        }
        
        private void _FillCombobox1()
        {
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "name";
        }
        private string _AddPropertiesName(DataTable dataTableInfo)
        {
            return string.Join(Environment.NewLine, dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"\n\npublic {DictIonaryOfDataType[C.DataType.ToString()]} {C.ColumnName} "+"{get;set;}\n"));
        }
        private string GetDefaultValue(string csharpType)
        {
            switch (csharpType)
            {
                case "byte":
                    return "0";
                case "sbyte":
                case "short":
                case "ushort":
                case "int":
                case "uint":
                case "long":
                case "ulong":
                case "float":
                case "double":
                case "decimal":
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

                default:
                    if (csharpType.EndsWith("[]"))
                        return "null";
                    return "null";
            }
        }
        
        private string _AddParametersOfConstructors(DataTable dataTableInfo)
        {
            return string.Join(",", dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"{DictIonaryOfDataType[C.DataType.ToString()]} {C.ColumnName} "));
        }
        private string _FillValuesOfParameters(DataTable datatableInfo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn C in datatableInfo.Columns)
            {
                sb.AppendLine($"\t\tcommand.Parameters.AddWithValue(\"@{C.ColumnName}\", {C.ColumnName});");
            }
            return sb.ToString();
            //return string.Join(",", datatableInfo.Columns.Cast<DataColumn>().Select(C => $"\t\tcommand.Parameters.AddWithValue(\"@{C.ColumnName}, {C.ColumnName}"));
           

        }
        private string _FillValuesOfPrpertiesConstructorsAddMode(DataTable dataTableInfo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn col in dataTableInfo.Columns)
            {
                sb.AppendLine($"this.{col.ColumnName} = {GetDefaultValue(DictIonaryOfDataType[col.DataType.ToString()])};");
            }
            return sb.ToString();
            //return string.Join(Environment.NewLine, dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"{C.ColumnName} = {GetDefaultValue(C.ColumnName)}; "));
        }
        private string _FillValuesOfPrpertiesConstructorsWithUpdateMode(DataTable datatableInfo)
        {

            return string.Join(Environment.NewLine, datatableInfo.Columns.Cast<DataColumn>().Select(C => $"\t\tthis.{C.ColumnName} = {C.ColumnName};"));

        }
        private string _FillParameters(DataTable datatableInfo)
        {
            
            return string.Join(",", datatableInfo.Columns.Cast<DataColumn>().Select(C => $"{DictIonaryOfDataType[C.DataType.ToString()]}  {C.ColumnName}"));
            
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            _FillCombobox1();
            
            if (comboBox1.SelectedValue == null)
            {
                
                return;
            }
                
            
            if (comboBox2 != null)
            {
                
                textBox1.Text = "";
                comboBox2.DataSource = null;
                tables = clsCodeGeneratorBusiness.GetDataBaseTables(comboBox1.SelectedValue.ToString());
                comboBox2.DisplayMember = "TABLE_NAME";
                comboBox2.ValueMember = "TABLE_NAME";
                comboBox2.DataSource = tables;
               
            }

        }
        private string BuildUpdateParameters(DataTable tableInfo)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataColumn column in tableInfo.Columns)
            {
                if (column.ColumnName.EndsWith("ID") )
                {
                    sb.AppendLine(
                        $"command.Parameters.AddWithValue(\"@{column.ColumnName}\", {column.ColumnName});");
                }
            }

            return sb.ToString();
        }
        private string BuildUpdateValues(DataTable tableInfo,string PrimaryKey="")
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataColumn column in tableInfo.Columns)
            {
                if (column.ColumnName.EndsWith("ID") && column.ColumnName!=PrimaryKey)
                {
                    sb.AppendLine(
                        $"{column.ColumnName}= @{column.ColumnName});");
                }
            }

            return sb.ToString();
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

            _FillDataGridColumns();
            
        }
       
        private void btnclsDataAccess_Click(object sender, EventArgs e)
        {
            
            if (comboBox2 != null)
            {
                DataTable datatableInfo = clsCodeGeneratorBusiness.GetTableInfo(comboBox2.SelectedValue.ToString(), comboBox1.SelectedValue.ToString());
                textBox1.Text = $@"
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cls{comboBox2.SelectedValue}Dataacess
{{
    public class {comboBox2.SelectedValue}Data
    {{
        public static DataTable GetAll{comboBox2.SelectedValue}()
        {{
            string query = ""SELECT * FROM {comboBox2.SelectedValue}"";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {{
                DataTable dt = new DataTable();
                try
                {{
                    connection.Open();
                    dt.Load(command.ExecuteReader());
                }}
                catch {{ }}
                return dt;
            }}
        }}

        public static int AddNew{comboBox2.SelectedValue}({_FillParameters(datatableInfo)})
        {{
            int {comboBox2.SelectedValue}ID = -1;

            string query = @""INSERT INTO {comboBox2.SelectedValue}
                (LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased)
                VALUES
                (@LicenseID, @DetainDate, @FineFees, @CreatedByUserID, 0);
                SELECT SCOPE_IDENTITY();"";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {{
                {_FillValuesOfParameters(datatableInfo)}
                try
                {{
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {{
                        {comboBox2.SelectedValue}ID = insertedID;
                    }}
                }}
                catch {{ }}
            }}

            return {comboBox2.SelectedValue}ID;
        }}

        public static bool Delete{comboBox2.SelectedValue}(int {comboBox2.SelectedValue}ID)
        {{
            int rowsAffected = 0;
            string query = @""DELETE FROM {comboBox2.SelectedValue} 
                            WHERE {comboBox2.SelectedValue}ID = @{comboBox2.SelectedValue}ID"";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {{
                command.Parameters.AddWithValue(""@{comboBox2.SelectedValue}ID"", {comboBox2.SelectedValue}ID);
                try
                {{
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }}
                catch {{ }}
            }}
            return (rowsAffected > 0);
        }}

        public static bool Update({_FillParameters(datatableInfo)})
        {{
            string query = @""UPDATE {comboBox2.SelectedValue}  
                            SET {BuildUpdateValues(datatableInfo, comboBox2.SelectedValue.ToString())}
                            WHERE {comboBox2.SelectedValue}ID = @{comboBox2.SelectedValue}ID"";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {{
                {_FillValuesOfParameters(datatableInfo)}
                int rowsAffected = 0;
                try
                {{
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }}
                catch {{ return false; }}

                return rowsAffected > 0;
            }}
        }}
    }}
}}";
            }
        }
        private string _AddVariablesWithoutDataTypes(DataTable dataTableInfo)
        {
            return string.Join(",", dataTableInfo.Columns.Cast<DataColumn>().Select(C => $"{C.ColumnName} "));
        }
        private void btnclsBusinessCode_Click(object sender, EventArgs e)
        {
            if (comboBox2 != null)
            {
                DataTable datatableInfo = clsCodeGeneratorBusiness.GetTableInfo(comboBox2.SelectedValue.ToString(), comboBox1.SelectedValue.ToString());
                textBox1.Text = $@"
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{{
    public class cls{comboBox2.SelectedValue}
    {{
        public enum enMode
        {{
            AddNew = 0,
            Update = 1
        }}

        public enMode Mode = enMode.AddNew;

        {_AddPropertiesName(datatableInfo)}

        public cls{comboBox2.SelectedValue}()
        {{
            {_FillValuesOfPrpertiesConstructorsAddMode(datatableInfo)}
        }}

        private cls{comboBox2.SelectedValue}(
            {_AddParametersOfConstructors(datatableInfo)})
        {{
            {_FillValuesOfPrpertiesConstructorsWithUpdateMode(datatableInfo)}
            Mode = enMode.Update;
        }}

        public static DataTable GetAll{comboBox2.SelectedValue}()
        {{
            return {comboBox2.SelectedValue}Data.GetAll{comboBox2.SelectedValue}();
        }}

        

        private bool _AddNew()
        {{
            {comboBox2.SelectedValue}ID =
                {comboBox2.SelectedValue}Data.AddNew{comboBox2.SelectedValue}(
                    {_AddVariablesWithoutDataTypes(datatableInfo)});

            return {comboBox2.SelectedValue}ID != -1;
        }}

        private bool _Update()
        {{
            return {comboBox2.SelectedValue}Data.Update(
                {_AddVariablesWithoutDataTypes(datatableInfo)});
        }}

        public bool Save()
        {{
            switch (Mode)
            {{
                case enMode.AddNew:
                    if (_AddNew())
                    {{
                        Mode = enMode.Update;
                        return true;
                    }}
                    return false;

                case enMode.Update:
                    return _Update();
            }}

            return false;
        }}
    }}
}}
";
            }

        }
        private void btnCopyText_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != null)
            {
                textBox1.Focus();
                textBox1.Copy();
           }      
        }
        private void btnSelectAllText_MouseClick(object sender, MouseEventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Focus();
                textBox1.SelectAll();
            }       
        } 
    }
}
