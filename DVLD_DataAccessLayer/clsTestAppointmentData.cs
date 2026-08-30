using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsTestAppointmentData
    {
        public static int AddNewTestAppointment(int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, float PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            int TestAppintmentID = -1;
            string query = @"INSERT INTO TestAppointments
                               (TestTypeID
                               ,LocalDrivingLicenseApplicationID
                               ,AppointmentDate
                               ,PaidFees
                               ,CreatedByUserID
                               ,IsLocked
                               ,RetakeTestApplicationID)
                         VALUES
                               (@TestTypeID
                               ,@LocalDrivingLicenseApplicationID
                               ,@AppointmentDate
                               ,@PaidFees
                               ,@CreatedByUserID
                               ,@IsLocked
                               ,@RetakeTestApplicationID);SELECT SCOPE_IDENTITY();";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@IsLocked", IsLocked);
                    if(RetakeTestApplicationID != -1)
                        command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
                    else
                        command.Parameters.AddWithValue("@RetakeTestApplicationID", System.DBNull.Value);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                            TestAppintmentID = insertedID;


                    }
                    catch (Exception ex) 
                    { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }

            return TestAppintmentID;

        }
        public static bool UpdateTestAppointment(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, float PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            int rowsAffected = 0;
            string query = @"UPDATE TestAppointments
                               SET TestTypeID = @TestTypeID
                                  ,LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                                  ,AppointmentDate = @AppointmentDate
                                  ,PaidFees = @PaidFees
                                  ,CreatedByUserID = @CreatedByUserID
                                  ,IsLocked = @IsLocked
                                  ,RetakeTestApplicationID = @RetakeTestApplicationID
                             WHERE
                                TestAppointmentID = @TestAppointmentID;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@IsLocked", IsLocked);

                    if(RetakeTestApplicationID != -1)
                        command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
                    else
                        command.Parameters.AddWithValue("@RetakeTestApplicationID", System.DBNull.Value);


                    command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }

            return rowsAffected > 0;

        }
        public static bool FindTestAppointmentByID(int TestAppointmentID, ref int TestTypeID, ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref float PaidFees, ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            bool isFound = false;
            const string query = @"select TestAppointmentID,
                                                TestTypeID,
                                                LocalDrivingLicenseApplicationID,
                                                AppointmentDate,
                                                PaidFees, 
                                                CreatedByUserID, 
                                                IsLocked, 
                                                RetakeTestApplicationID
                                                from TestAppointments where TestAppointmentID = @TestAppointmentID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                isFound = true;
                                TestTypeID = (int)reader["TestTypeID"];
                                LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                                AppointmentDate = (DateTime)reader["AppointmentDate"];
                                PaidFees = Convert.ToSingle(reader["PaidFees"]);
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                IsLocked = (bool)reader["IsLocked"];

                                if (reader["RetakeTestApplicationID"] != DBNull.Value)
                                    RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
                                else
                                    RetakeTestApplicationID = -1;

                                    
                            }
                        }
                    }
                    catch (Exception ex) 
                    { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return isFound;
        }
        public static bool DeleteTestAppointment(int  testAppointmentID)
        {
            int rowsAffected = 0;
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"DELETE FROM TestAppointments
                                            WHERE TestAppointmentID = @testAppointmentID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@testAppointmentID", testAppointmentID);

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
       
        public static DataTable GetAllTestAppointments()
        {
            DataTable dt = new DataTable();
            const string query = @"select * from TestAppointments_View order by AppointmentDate desc;";

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (System.Exception ex) 
            {
                //log the excption
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            return dt;
        }

        public static DataTable GetApplicationTestAppointmentPerTestType(int LDLAppID, int TestTypeID)
        {
            DataTable dt = new DataTable();

            const string query = @"select TestAppointmentID, AppointmentDate, PaidFees, IsLocked from TestAppointments
                                    where LocalDrivingLicenseApplicationID = @LDLAppID and TestTypeID = @TestTypeID
                                        ORDER BY TestAppointmentID DESC;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        connection.Open ();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.HasRows)
                                dt.Load(reader);
                        }

                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return dt;


        }
        public static int FindLastTestAppointmentID(int LDLAppID, int TestTypeID)
        {
            int AppointmentID = -1;
            string query = @"select top 1 *  from TestAppointments 
                                    where LocalDrivingLicenseApplicationID = @LDLAppID and TestTypeID = @TestTypeID
                                    order by TestAppointmentID desc;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using( SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        connection.Open ();
                        object result = command.ExecuteScalar();
                        if(result != null && int.TryParse(result.ToString(), out int returnedID))
                        {
                            AppointmentID = returnedID;
                        }

                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }

            return AppointmentID;
        }
       
        public static bool GetLastTestAppointmentByID(int LDLAppID, int TestTypeID, ref int TestAppointmentID,
            ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref float PaidFees,
            ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            bool isFound= false;
            const string query = @"select top 1 *  from TestAppointments 
                                        where LocalDrivingLicenseApplicationID = @LDLAppID and TestTypeID = @TestTypeID
                                        order by TestAppointmentID desc;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    connection.Open ();
                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            TestAppointmentID = (int)reader["TestAppointmentID"];
                            LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                            AppointmentDate = (DateTime)reader["AppointmentDate"];
                            PaidFees = (float)reader["PaidFees"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
                            IsLocked = (bool)reader["IsLocked"];

                            if (reader["RetakeTestApplicationID"] != System.DBNull.Value)
                                RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
                            else
                                RetakeTestApplicationID = -1;


                        }
                    }
                }
            }
            return isFound;
        }

        public static int GetTestID(int TestAppointmentID)
        {
            int TestID = -1;
            const string query = @"SELECT TestID FROM Tests WHERE TestAppointmentID = @TestAppointmentID;";

            try
            {
                using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                {
                    using(SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

                        connection.Open ();
                        object result = command.ExecuteScalar();
                        if(result != null && int.TryParse(result.ToString(), out int returnedID))
                        {
                            TestID = returnedID;
                        }
                    }
                }

            }
            catch (Exception ex) 
            {

                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }

            return TestID;

        }

        public static bool LockTestAppointment(int TestAppointmentID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"update TestAppointments set IsLocked = 1 where TestAppointmentID = @TestAppointmentID;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch(Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }
            return rowsAffected > 0;
        }

    }

}
