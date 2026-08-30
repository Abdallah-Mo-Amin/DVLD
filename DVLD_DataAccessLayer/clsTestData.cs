using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsTestData
    {
        public static int NumberOfPassedTestsByID(int LocalDrivingLicenseApplicationID)
        {
            int NumberOfPassedTests = -1;
            string query = @"select PassedTestCount from LocalDrivingLicenseApplications_View
                                    where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int Num))
                            NumberOfPassedTests = Num;

                    }
                    catch (Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }
            return NumberOfPassedTests;

        }

        public static bool GetLastTestPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID ,
            ref int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;
            using( SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT TOP 1 
                                            Tests.TestID,
                                            Tests.TestAppointmentID,
                                            Tests.TestResult,
                                            Tests.Notes,
                                            Tests.CreatedByUserID
                                            FROM LocalDrivingLicenseApplications
                                            INNER JOIN TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                                            INNER JOIN Tests  ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                                            WHERE 
                                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) AND (TestAppointments.TestTypeID = @TestTypeID)
                                            ORDER BY TestAppointments.TestAppointmentID DESC;";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                isFound = true;
                                TestID = (int)reader["TestID"];
                                TestAppointmentID = (int)reader["TestAppointmentID"];
                                TestResult = (bool)reader["TestResult"];
                                if(reader["Notes"] != DBNull.Value)
                                    Notes = (string)reader["Notes"];
                                else
                                    Notes = "";
                                CreatedByUserID = (int)reader["CreatedByUserID"];


                            }

                        }
                    }
                    catch (Exception ex)  
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }

            }
            return isFound;
        }

        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass(int PersonID, int TestTypeID, int LicenseClassID,
            ref int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT top 1
                                        Tests.TestID,
                                        Tests.TestAppointmentID,
                                        Tests.TestResult,
                                        Tests.Notes,
                                        Tests.CreatedByUserID
                                        FROM LocalDrivingLicenseApplications
                                        INNER JOIN TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                                        INNER JOIN Tests  ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                                        INNER JOIN Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                                        WHERE 
                                        (Applications.ApplicantPersonID = @PersonID ) 
                                        AND (TestAppointments.TestTypeID = @TestTypeID )
                                        AND (LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID )
                                        ORDER BY Tests.TestAppointmentID DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                TestID = (int)reader["TestID"];
                                TestAppointmentID = (int)reader["TestAppointmentID"];
                                TestResult = (bool)reader["TestResult"];
                                
                                if (reader["Notes"] != DBNull.Value)
                                    Notes = (string)reader["Notes"];
                                else
                                    Notes = "";
                                CreatedByUserID = (int)reader["CreatedByUserID"];


                            }

                        }
                    }
                    catch(Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }

            }
            return isFound;
        }


        public static bool FindTestByID(int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;
            string query = @"select * from Tests where TestID = @TestID;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestID", TestID);
                    
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                TestAppointmentID = (int)reader["TestAppointmentID"];
                                TestResult = (bool)reader["TestResult"];

                                if (reader["Notes"] != DBNull.Value)
                                    Notes = (string)reader["Notes"];
                                else
                                    Notes = "";

                                CreatedByUserID = (int)reader["CreatedByUserID"];
                            }
                        }
                    }
                    catch (Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }
            return isFound;

        }

        public static int AddNewTest(int TestAppointmentID, bool TestResult, string Notes, int  CreatedByUserID)
        {
            int TestID = -1;
            const string query = @"INSERT INTO Tests
                                               (TestAppointmentID
                                               ,TestResult
                                               ,Notes
                                               ,CreatedByUserID)
                                         VALUES
                                               (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
                                                UPDATE TestAppointments SET IsLocked = 1 WHERE TestAppointmentID = @TestAppointmentID;
                                                select SCOPE_IDENTITY();";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    command.Parameters.AddWithValue("@TestResult", TestResult);

                    if(Notes  ==  "") 
                        command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@Notes", Notes);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if(result != null && int.TryParse(result.ToString(), out int InsertedID))
                        {
                            TestID = InsertedID;
                        }
                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return TestID;

        }

        public static bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            int rowsAffected = 0;

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"UPDATE Tests
                                       SET TestAppointmentID = @TestAppointmentID
                                          ,TestResult = @TestResult
                                          ,Notes = @Notes
                                          ,CreatedByUserID = @CreatedByUserID
                                     WHERE
                                           TestID = @TestID;";

                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    command.Parameters.AddWithValue("@TestResult", TestResult);

                    if(string.IsNullOrEmpty(Notes))
                        command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@Notes", Notes);

                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@TestID", TestID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return rowsAffected > 0;
        }

        public static bool DeleteTest(int TestID)
        {
            int rowsAffected = 0;
            using( SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString) )
            {
                const string query = @"DELETE FROM Tests
                                            WHERE TestID = @TestID;";
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@TestID", TestID);
                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }

            return (rowsAffected > 0);
        }

       
    }
}
