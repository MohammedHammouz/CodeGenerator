using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGeneratorsDataacess
{
    public class clsCodeGeneratorData
    {
        public static DataTable GetAllTable()
        {

            //SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE= 'BASE TABLE'
            //string Query = $"SELECT name\r\nFROM sys.databases;";
            //SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName());
            //SqlCommand command = new SqlCommand(Query, connection);
            //DataTable _dt = new DataTable();

            //try
            //{
            //    connection.Open();
            //    SqlDataReader reader = command.ExecuteReader();
            //    if (reader.Read())
            //    {
            //        _dt.Load(reader);
            //    }
            //    reader.Close();
            //}
            //catch
            //{

            //}
            //finally
            //{
            //    connection.Close();
            //}
            DataTable _dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName()))
                {
                    connection.Open();
                    string Query = $"SELECT name\r\nFROM sys.databases;";
                    using (SqlCommand command = new SqlCommand(Query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            _dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: ", ex.Message);
            }
            return _dt;

        }
        public static DataTable  GetDataBaseTables(string DataBaseName)
        {
            //SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName(DataBaseName));
            //string Query = $@"SELECT TABLE_NAME FROM [{DataBaseName}].INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";
            //SqlCommand command = new SqlCommand(Query, connection);
            //DataTable dt = new DataTable();
            //try
            //{
            //    connection.Open();
            //    SqlDataReader reader = command.ExecuteReader();
            //    Console.WriteLine(reader.HasRows);
            //    if (reader.HasRows)
            //    {
            //        dt.Load(reader);
            //    }
            //    reader.Close();
            //}
            //catch
            //{

            //}
            //finally
            //{
            //    connection.Close();
            //}
            //return dt;
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName(DataBaseName)))
                {
                    connection.Open();
                    string Query = $@"SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";
                    using (SqlCommand command = new SqlCommand(Query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error: ",ex.Message);
            }
            return dt;
        }
        public static DataTable GetDataBaseTablesColumns(string TableName,string DataBaseName)
        {
            //DataTable dt = new DataTable();
            //string Query = $"SELECT COLUMN_NAME,DATA_TYPE,IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME =@TableName ";
            //SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName(DataBaseName));
            //SqlCommand command = new SqlCommand(Query, connection);
            //command.Parameters.AddWithValue("@TableName", TableName);
            //command.Parameters.AddWithValue("@DataBaseName", DataBaseName);
            //try
            //{
            //    connection.Open();
            //    SqlDataReader reader = command.ExecuteReader();
            //    if (reader.Read())
            //    {
            //        dt.Load(reader);
            //    }
            //    reader.Close();
            //}
            //catch
            //{

            //}
            //finally
            //{
            //    connection.Close();
            //}
            //return dt;
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName(DataBaseName)))
                {
                    connection.Open();
                    string Query = $"SELECT COLUMN_NAME,DATA_TYPE,IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME =@TableName";
                    using (SqlCommand command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@TableName", TableName);
                        command.Parameters.AddWithValue("@DataBaseName", DataBaseName);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: ", ex.Message);
            }
            return dt;
        }
        public static DataTable GetTableInfo(string TableName, string DataBaseName)
        {
            //DataTable dt = new DataTable();
            //string Query = $"SELECT *FROM {TableName}";
            //SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName(DataBaseName));
            //SqlCommand command = new SqlCommand(Query, connection);
            //command.Parameters.AddWithValue("@TableName", TableName);
            //command.Parameters.AddWithValue("@DataBaseName", DataBaseName);
            //try
            //{
            //    connection.Open();
            //    SqlDataReader reader = command.ExecuteReader();
            //    if (reader.Read())
            //    {
            //        dt.Load(reader);
            //    }
            //    reader.Close();
            //}
            //catch
            //{

            //}
            //finally
            //{
            //    connection.Close();
            //}
            DataTable dt = new DataTable();
            try
            {
                using(SqlConnection connection = new SqlConnection(clsDataSettings.ReadDatabaseName(DataBaseName)))
                {
                    connection.Open();
                    string Query = $"SELECT *FROM {TableName}";
                    using(SqlCommand command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@TableName", TableName);
                        command.Parameters.AddWithValue("@DataBaseName", DataBaseName);
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch
            {

            }
            return dt;
        }
    }
}
