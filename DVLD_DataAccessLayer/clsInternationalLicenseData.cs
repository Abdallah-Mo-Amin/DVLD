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
    public class clsInternationalLicenseData
    {

        public static bool GetInternationalLicenseInfoByID(int InternationalLicenseID, ref int ApplicationID, ref int DriverID,
            ref int IssueUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
        {
            bool isFound = false;
            const string query = @"SELECT InternationalLicenseID, ApplicationID, DriverID,
                                            IssuedUsingLocalLicenseID, IssueDate,
                                            ExpirationDate, IsActive,CreatedByUserID
                                            FROM InternationalLicenses WHERE InternationalLicenseID = @InternationalLicenseID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                ApplicationID = (int)reader["ApplicationID"];
                                DriverID = (int)reader["DriverID"];
                                IssueUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                                IssueDate = (DateTime)reader["IssueDate"];
                                ExpirationDate = (DateTime)reader["ExpirationDate"];
                                IsActive = (bool)reader["IsActive"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];

                            }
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

        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();

            const string query = @"SELECT InternationalLicenseID, ApplicationID, DriverID,
                                        IssuedUsingLocalLicenseID, IssueDate,
                                        ExpirationDate, IsActive
                                        FROM InternationalLicenses";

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
                    catch (SqlException ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            DataTable dt = new DataTable();

            const string query = @"SELECT InternationalLicenseID, ApplicationID, DriverID,
                                        IssuedUsingLocalLicenseID, IssueDate,
                                        ExpirationDate, IsActive
                                        FROM InternationalLicenses WHERE DriverID = @DriverID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                dt.Load(reader);

                        }
                    }
                    catch (SqlException ex)
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); 
                    }
                }
            }
            return dt;
        }

        public static int AddNewInternationalDrivingLicense(int ApplicationID,  int DriverID,
             int IssuedUsingLocalLicenseID,  DateTime IssueDate,  DateTime ExpirationDate,  bool IsActive,  int CreatedByUserID)
        {
            int InternationlLicenseID = -1;

            const string query = @"UPDATE InternationalLicenses
                                       SET 
                                          IsActive = 0
                                     WHERE  DriverID = @DriverID;

                                    INSERT INTO InternationalLicenses
                                           (ApplicationID
                                           ,DriverID
                                           ,IssuedUsingLocalLicenseID
                                           ,IssueDate
                                           ,ExpirationDate
                                           ,IsActive
                                           ,CreatedByUserID)
                                     VALUES
                                           (@ApplicationID
                                           ,@DriverID
                                           ,@IssuedUsingLocalLicenseID
                                           ,@IssueDate
                                           ,@ExpirationDate
                                           ,@IsActive
                                           ,@CreatedByUserID);SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                    command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    try
                    {
                        connection.Open();
                        object results = command.ExecuteScalar();
                        if (results != null && int.TryParse(results.ToString(), out int InsertedID))
                            InternationlLicenseID = InsertedID;
                    }
                    catch (SqlException ex)
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }

            return InternationlLicenseID;

        }

        public static bool UpdateInternationalLicense(int InternationalLicenseID, int ApplicationID, int DriverID,
             int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            int rowsAffected = 0;

            const string query = @"UPDATE InternationalLicenses
                                   SET ApplicationID = @ApplicationID
                                      ,DriverID = @DriverID
                                      ,IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID
                                      ,IssueDate = @IssueDate 
                                      ,ExpirationDate = @ExpirationDate
                                      ,IsActive = @IsActive
                                      ,CreatedByUserID = @CreatedByUserID
                                 WHERE InternationalLicenseID = @InternationalLicenseID;";
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                    command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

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

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            int InternationalLicenseID = -1;
            const string query = @"SELECT TOP 1 InternationalLicenseID
                                    FROM InternationalLicenses WHERE (DriverID = @DriverID) AND GETDATE() BETWEEN IssueDate AND ExpirationDate
                                    ORDER BY ExpirationDate DESC;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    try
                    {
                        connection.Open();
                        object results = command.ExecuteScalar();
                        if (results != null && int.TryParse(results.ToString(), out int ReturnedID))
                            InternationalLicenseID = ReturnedID;
                    }
                    catch (SqlException ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }

            return InternationalLicenseID;
        }


    }
}
