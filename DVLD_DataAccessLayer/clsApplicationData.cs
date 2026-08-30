using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsApplicationData
    {
        public static bool FindApplicationById(int ApplicationId, ref int ApplicantPersonId, ref DateTime ApplicationDate,
            ref int ApplicationTypeId, ref byte ApplicationStutus, ref DateTime LastStutusDate, ref decimal PaidFees, ref int CreatedByUserId)
        {
            bool isFound = false;

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT ApplicationID, ApplicantPersonID,
                                    ApplicationDate, ApplicationTypeID,
                                    ApplicationStatus, LastStatusDate, 
                                    PaidFees, CreatedByUserID
                                    FROM Applications
                                    where ApplicationID = @ApplicationId;";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", ApplicationId);
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                isFound = true;
                                ApplicantPersonId = (int)reader["ApplicantPersonID"];
                                ApplicationDate = (DateTime)reader["ApplicationDate"];
                                ApplicationTypeId = (int)reader["ApplicationTypeID"];
                                ApplicationStutus = (byte)reader["ApplicationStatus"];
                                LastStutusDate = (DateTime)reader["LastStatusDate"];
                                PaidFees = (decimal)reader["PaidFees"];
                                CreatedByUserId = (int)reader["CreatedByUserID"];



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
    
        public static bool UpdateApplicationInfo(int ApplicationId, int ApplicantPersonId, DateTime ApplicationDate,
            int ApplicationTypeId, byte ApplicationStutus, DateTime LastStatusDate, decimal PaidFees,  int CreatedByUserId)
        {
            int rowsAffected = 0;
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"UPDATE Applications
                                       SET ApplicantPersonID = @ApplicantPersonId,
                                           ApplicationDate = @ApplicationDate,
                                           ApplicationTypeID = @ApplicationTypeId,
                                           ApplicationStatus = @ApplicationStutus,
                                           LastStatusDate = @LastStatusDate,
                                           PaidFees = @PaidFees,
                                           CreatedByUserID = @CreatedByUserId
                                     WHERE  ApplicationID = @ApplicationId";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicantPersonId", ApplicantPersonId);
                    command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
                    command.Parameters.AddWithValue("@ApplicationTypeId", ApplicationTypeId);
                    command.Parameters.AddWithValue("@ApplicationStutus", ApplicationStutus);
                    command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);
                    command.Parameters.AddWithValue("@ApplicationId", ApplicationId);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); ;
                    }
                }

            }

            return rowsAffected > 0;
        }

        public static int AddNewApplication(int ApplicantPersonId, DateTime ApplicationDate,
            int ApplicationTypeId, byte ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserId)
        {
            int ApplicationID = -1;

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"INSERT INTO Applications
                                           (ApplicantPersonID
                                           ,ApplicationDate
                                           ,ApplicationTypeID
                                           ,ApplicationStatus
                                           ,LastStatusDate
                                           ,PaidFees
                                           ,CreatedByUserID)
                                     VALUES
                                            (
                                            @ApplicantPersonId,
                                            @ApplicationDate,
                                            @ApplicationTypeId,
                                            @ApplicationStatus,
                                            @LastStatusDate,
                                            @PaidFees,
                                            @CreatedByUserId
                                             );select SCOPE_IDENTITY()";
                            
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicantPersonId", ApplicantPersonId);
                    command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
                    command.Parameters.AddWithValue("@ApplicationTypeId", ApplicationTypeId);
                    command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
                    command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

                    try
                    {

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                        {
                            ApplicationID = insertedID;
                        }

                    }
                    catch(Exception ex) 
                    {
                        ApplicationID = -1;
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);

                    }

                }

            }

            return ApplicationID;
        }

        public static DataTable GetAllApplications()
        {
            DataTable dt = new DataTable();
            const string query = @"select *  from Applications ";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.HasRows)
                                dt.Load(reader);
                        }
                    }
                    catch(SqlException ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }

            return dt;

        }
        public static bool DeleteApplication(int ApplicationID)
        {
            int rowsAffected = -1;
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"DELETE FROM Applications
                                        WHERE ApplicationID = @ApplicationID";
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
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

        public static bool DoesApplicationExist(int ApplicationID)
        {
            bool isFound = false;

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"select Found=1 from Applications where ApplicationID = @ApplicationID;";
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        isFound = (result != null);
                        
                    }
                    catch (Exception ex) 
                    {
                        //log the error later
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }

            return isFound;
        }
   
        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            return (GetActiveApplicationID(PersonID, ApplicationTypeID) != -1);
        }
        public static int GetActiveApplicationID(int PersonID, int ApplicationTypeID)
        {
            int ActiveApplicationID = -1;
            string query = @"select ActiveApplicationID=ApplicationID from Applications
                                where ApplicantPersonID = @PersonID and ApplicationTypeID = @ApplicationTypeID;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if( result != null  && int.TryParse(result.ToString(), out int applicationTypeID))
                            ActiveApplicationID = applicationTypeID;
                    }
                    catch (Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }
            return ActiveApplicationID;
        }

        public static int GetActiveApplicationIDForLicenseClasses(int PersonID, int ApplicationTypeID, int LicenseClassID)
        {
            int ActiveApplicationID = -1;
            string query = @"select Applications.ApplicationID  from Applications 
                                inner join LocalDrivingLicenseApplications 
                                on Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                                where 
                                Applications.ApplicantPersonID = @PersonID 
                                and Applications.ApplicationTypeID = @ApplicationTypeID
                                and LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                                and Applications.ApplicationStatus = 1;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using( SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if(result !=  null && int.TryParse(result.ToString(),out int applicationID))
                            ActiveApplicationID = applicationID;
                    }
                    catch (System.Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }
            return ActiveApplicationID;

        }
    

        public static bool UpdateStatus(int ApplicationID, byte  NewStatus)
        {
            int rowsAffected = 0;
            string query = @"UPDATE Applications
                                    SET ApplicationStatus = @NewStatus,
                                        LastStatusDate = @LastStatusDate
                                    WHERE ApplicationID = @ApplicationID;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@NewStatus", NewStatus);
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);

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

    }
}
