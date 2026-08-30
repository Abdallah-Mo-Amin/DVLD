using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsTestTypeData
    {
        public static bool FindTestTypeInfo(int testTypeID, ref string testTypeTitle, ref string testTypeDescription, ref float testTypeFees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select * from TestTypes where TestTypeID = @testTypeID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@testTypeID", testTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    isFound = true;
                    testTypeTitle = reader["TestTypeTitle"].ToString();
                    testTypeDescription = reader["TestTypeDescription"].ToString();
                    testTypeFees = Convert.ToSingle(reader["TestTypeFees"]);

                }

                reader.Close();

            }
            catch (Exception ex)
            {
                isFound = false;
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally { connection.Close(); }

            return isFound;

        }

        public static bool UpdateTestTypeInfo(int testTypeID, string testTypeTitle, string testTypeDescription, float testTypeFees)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE TestTypes
                                SET
                                TestTypeTitle = @testTypeTitle,
                                TestTypeDescription = @testTypeDescription,
                                TestTypeFees = @testTypeFees
                                WHERE TestTypeID = @testTypeID;";

            SqlCommand command = new SqlCommand (query, connection);
            command.Parameters.AddWithValue("@testTypeTitle", testTypeTitle);
            command.Parameters.AddWithValue("@testTypeDescription", testTypeDescription);
            command.Parameters.AddWithValue("@testTypeFees", testTypeFees);
            command.Parameters.AddWithValue("@testTypeID", testTypeID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) 
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally { connection.Close(); }
            return (rowsAffected > 0);


        }

        public static int AddNewTestType(string testTypeTitle, string testTypeDescription, float testTypeFees)
        {
            int testTypeID = -1;
            SqlConnection connection = new SqlConnection (clsDataAccessSettings.connectionString);
            string query = @"INSERT INTO TestTypes
                               (TestTypeTitle
                               ,TestTypeDescription
                               ,TestTypeFees)
                            VALUES
                               (@TestTypeTitle, @TestTypeDescription, @TestTypeFees);
                               select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeTitle", testTypeTitle);
            command.Parameters.AddWithValue("@TestTypeDescription", testTypeDescription);
            command.Parameters.AddWithValue("@TestTypeFees", testTypeFees);

            try
            {
                connection.Open();
                
                object result = command.ExecuteScalar();
                if(result != null && int.TryParse(result.ToString(), out int insertedTestTypeID))
                {
                    testTypeID = insertedTestTypeID;
                }

            }
            catch(Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally { connection.Close(); }

            return testTypeID;
        }

        public static DataTable ListTestTypes()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select * from TestTypes order by TestTypeTitle asc;";

            SqlCommand command = new SqlCommand (query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally { connection.Close(); }

            return dt;
        }

    }
}
