

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsLocalDrivingLicenseApplicationData
    {
        public static bool GetLocalDrivingApplicationInfoByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT LocalDrivingLicenseApplicationID,
                                                ApplicationID, 
                                                LicenseClassID
                                        FROM
                                        LocalDrivingLicenseApplications 
                                        where
                                        LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                isFound = true;
                                ApplicationID = (int)reader["ApplicationID"];
                                LicenseClassID = (int)reader["LicenseClassID"];

                            }
                        }


                    }
                    catch (Exception ex) 
                    {
                        isFound = false;
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                    finally { }

                }

            }
            return isFound;
        }

        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int ApplicationID, ref int LocalDrivingLicenseApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT LocalDrivingLicenseApplicationID,
                                                ApplicationID, 
                                                LicenseClassID
                                        FROM
                                        LocalDrivingLicenseApplications 
                                        where
                                        ApplicationID  = @ApplicationID ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID ", ApplicationID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                                LicenseClassID = (int)reader["LicenseClassID"];

                            }
                        }


                    }
                    catch (Exception ex) 
                    {
                        isFound = false;
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                    finally { }

                }

            }
            return isFound;
        }
        public static int AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {
            int LocalDrivingLicenseApplicationID = -1;

            const string query = @"INSERT INTO LocalDrivingLicenseApplications
                                           (ApplicationID ,LicenseClassID)
                                     VALUES
                                           (@ApplicationID, @LicenseClassID);
                                    SELECT SCOPE_IDENTITY();";
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if(result != null && int.TryParse(result.ToString(), out int insertedID))
                        {
                            LocalDrivingLicenseApplicationID = insertedID;
                        }

                    }
                    catch (SqlException ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }
            return LocalDrivingLicenseApplicationID;
        }

        public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,  int ApplicationID,  int LicenseClassID)
        {
            int rowsAffected = 0;
            const string query = @"UPDATE LocalDrivingLicenseApplications
                                   SET ApplicationID = @ApplicationID,
                                      LicenseClassID = @LicenseClassID
                                 WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";
            using(SqlConnection connection =new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using( SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    try
                    {
                        connection.Open() ;
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (SqlException ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int rowsAffected = 0;
            const string query = @"DELETE FROM LocalDrivingLicenseApplications
                                        WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }
            return rowsAffected > 0;
        }

        public static bool DoesPersonHaveActiveLocalDrivingLicenseApplication(int  PersonID, int LicenseClassID)
        {
            bool isFound = false;
            const string query = @"select Found=1 
                                    from Applications 
                                    inner join LocalDrivingLicenseApplications 
                                    on Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                                    where 
                                    Applications.ApplicantPersonID = @PersonID 
                                    and LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID 
                                    and Applications.ApplicationStatus = 1;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            isFound = reader.HasRows;
                        }
                    }
                    catch (SqlException ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }

            }
            return isFound;

        }

        public static DataTable GetAllLocalDrivingLicenseApplicationInfo()
        {
            DataTable dt = new DataTable();
            const string query = @"select LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,LicenseClasses.ClassName, People.NationalNo,
                                            FullName = People.FirstName + ' ' + People.SecondName + ' ' + ISNULL(People.ThirdName, '') + ' ' + People.LastName,
                                            Applications.ApplicationDate, 
                                            PassedTests =  (
                                            select COUNT(*) from Tests inner join  TestAppointments on Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                                            where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                                            and Tests.TestResult = 1),
                                            Stutus = 
                                            case
                                            when Applications.ApplicationStatus = 1 then 'New'
                                            when Applications.ApplicationStatus = 2 then 'Cancelled'
                                            when Applications.ApplicationStatus = 3 then 'Completed'
                                            else 'Unknown'
                                            end
                                            from LocalDrivingLicenseApplications
                                            inner join LicenseClasses on LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID
                                            inner join Applications on LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                                            inner join People on Applications.ApplicantPersonID = People.PersonID;
                                            ";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                dt.Load(reader);
                        }
                    }
                    catch (SqlException ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }
                }
            }

            return dt;
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool isFound = false;
            const string query = @"select top 1 TestResult from LocalDrivingLicenseApplications 
                                    inner join TestAppointments on LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                                    inner join Tests on TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                                    WHERE 
                                    (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                                    and 
                                    (TestAppointments.TestTypeID = @TestTypeID)
                                    ORDER BY TestAppointments.TestAppointmentID desc;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using( SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if(result != null && bool.TryParse(result.ToString(), out bool returnedResult))
                        {
                            isFound = returnedResult;
                        }
                    }
                    catch (SqlException ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return isFound;

        }

        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool isAttend = false;
            /*const string query = @"select top 1 Found=1 from Tests
                                    where Tests.TestAppointmentID in 
                                    (select TestAppointmentID from TestAppointments where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID and TestTypeID = @TestTypeID);";
*/
            const string query = @"select top 1 Found=1 from LocalDrivingLicenseApplications 
                                    inner join TestAppointments on LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                                    inner join Tests on TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                                    WHERE 
                                    (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                                    and 
                                    (TestAppointments.TestTypeID = @TestTypeID)
                                    ORDER BY TestAppointments.TestAppointmentID desc;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                isAttend = true;
                            }
                        }
                    }
                    catch (SqlException ex) 
                    {

                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }
            return isAttend;
        }

        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            byte TotalTrials = 0;
            const string query = @"select COUNT(TestID) AS NumberOfTrials from Tests
                                    where Tests.TestAppointmentID in 
                                    (select TestAppointmentID from TestAppointments where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID and TestTypeID = @TestTypeID);";
            
            
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


                    try
                    {
                        connection.Open();

                        object result = command.ExecuteScalar();
                        if (result != null && byte.TryParse(result.ToString(), out byte NumberOfTrials))
                        {
                            TotalTrials = NumberOfTrials;
                        }
                    }
                    catch (Exception ex) 
                    { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }

            return TotalTrials;
        }

        public static bool IsThereIsAnActiveScheduleTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool isFound = false;
            const string query = @"select top 1 Found=1 from TestAppointments
                                    where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID 
                                            and TestTypeID = @TestTypeID
                                            and IsLocked = 0
                                    order by TestAppointments.TestAppointmentID desc";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using( SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.HasRows)
                                isFound = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }
            return isFound;
        }


    }
}
