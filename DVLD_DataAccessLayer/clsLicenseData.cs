using Microsoft.SqlServer.Server;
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
    public class clsLicenseData
    {
        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClassID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Note, ref float PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT LicenseID,
                                            ApplicationID, 
                                            DriverID, 
                                            LicenseClass, 
                                            IssueDate, 
                                            ExpirationDate, 
                                            Notes, 
                                            PaidFees, 
                                            IsActive, 
                                            IssueReason, 
                                            CreatedByUserID
                                            FROM  Licenses
                                            WHERE LicenseID = @LicenseID;";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                ApplicationID = (int)reader["ApplicationID"];
                                DriverID = (int)reader["DriverID"];
                                LicenseClassID = (int)reader["LicenseClass"];
                                IssueDate = (DateTime)reader["IssueDate"];
                                ExpirationDate = (DateTime)reader["ExpirationDate"];
                                if(reader["Notes"] == DBNull.Value)
                                    Note = "";
                                else
                                    Note = (string)reader["Notes"];

                                PaidFees = Convert.ToSingle(reader["PaidFees"]);
                                IsActive = (bool)reader["IsActive"];
                                IssueReason = (byte)reader["IssueReason"];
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

        public static int AddNewLicense(int ApplicationID, int DriverID, 
            int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate,
            string Notes, float PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"INSERT INTO Licenses
                                               (ApplicationID
                                               ,DriverID
                                               ,LicenseClass
                                               ,IssueDate
                                               ,ExpirationDate
                                               ,Notes
                                               ,PaidFees
                                               ,IsActive
                                               ,IssueReason
                                               ,CreatedByUserID)
                                         VALUES
                                               (@ApplicationID
                                               ,@DriverID
                                               ,@LicenseClass
                                               ,@IssueDate
                                               ,@ExpirationDate
                                               ,@Notes
                                               ,@PaidFees
                                               ,@IsActive
                                               ,@IssueReason
                                               ,@CreatedByUserID);SELECT SCOPE_IDENTITY();";
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@LicenseClass", LicenseClassID);
                    command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    if(string.IsNullOrEmpty(Notes))
                        command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@Notes", Notes);
                        
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@IssueReason", IssueReason);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if(result != null && int.TryParse(result.ToString(), out int returnedID))
                        {
                            LicenseID = returnedID;
                        }
                    }
                    catch (Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                  
                }
            }

            return LicenseID;
        }

        public static bool UpdateLicense(int LicenseID, int ApplicationID, int DriverID,
            int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate,
            string Notes, float PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"UPDATE Licenses
                                       SET ApplicationID = @ApplicationID
                                          ,DriverID = @DriverID
                                          ,LicenseClass = @LicenseClassID 
                                          ,IssueDate = @IssueDate
                                          ,ExpirationDate = @ExpirationDate 
                                          ,Notes = @Notes
                                          ,PaidFees = @PaidFees 
                                          ,IsActive = @IsActive
                                          ,IssueReason = @IssueReason
                                          ,CreatedByUserID = @CreatedByUserID
                                     WHERE LicenseID = @LicenseID ";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                    command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    
                    if(string.IsNullOrEmpty(Notes)) 
                        command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@Notes", Notes);

                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@IssueReason", IssueReason);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch { }


                }

            }
            return rowsAffected > 0;
        }

        public static bool DeleteLicense(int LicenseID)
        {
            int rowsAffected = 0;
            
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"DELETE FROM Licenses
                                        WHERE LicenseID = @LicenseID;";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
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

            return (rowsAffected > 0);

        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)    
        {
            int LicenseID = -1;
            const string query = @"SELECT Licenses.LicenseID AS ActiveLicenseID FROM Licenses
                                    INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                                    inner join Applications on Licenses.ApplicationID = Applications.ApplicationID
                                    WHERE (Drivers.PersonID = @PersonID) 
                                            AND (Licenses.LicenseClass = @LicenseClassID)
                                            AND (Applications.ApplicationTypeID <> 6)
                                            AND (Licenses.IsActive = 1);";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int returnedID))
                        {
                            LicenseID = returnedID;
                        }
                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }


                }
            }
            return LicenseID;
        }

        public static DataTable GetLicenses(int DriverID)
        {
            DataTable dt = new DataTable();

            const string query = @"select * from Licenses 
                                    inner join Applications on Licenses.ApplicationID = Applications.ApplicationID
                                    where  (Applications.ApplicationTypeID <> 6) AND (DriverID = @DriverID);";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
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
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }

            return dt;

        }

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            DataTable dt = new DataTable();
            const string query = @"select * from Licenses 
                                    inner join Applications on Licenses.ApplicationID = Applications.ApplicationID
                                    where  (Applications.ApplicationTypeID = 6) AND (DriverID = @DriverID);";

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
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }

            return dt;
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            DataTable dt = new DataTable();
            const string query = @"select Licenses.LicenseID, Licenses.ApplicationID,
                                    LicenseClasses.ClassName, Licenses.IssueDate, Licenses.ExpirationDate, Licenses.IsActive  
                                    from Licenses 
                                    inner join LicenseClasses on Licenses.LicenseClass = LicenseClasses.LicenseClassID
                                    where DriverID = @DriverID
                                    order by IsActive desc, ExpirationDate desc;";
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                dt.Load(reader);
                        }

                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return dt ;

        }
        public static DataTable GetAllLicenses()
        {
            DataTable dt = new DataTable();
            const string query = @"select * from Licenses;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                dt.Load(reader);
                        }

                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return dt;
        }
        
        public static bool DeactivateLicense(int LicenseID)
        {
            int rowsAffected = 0;

            const string query = @"UPDATE Licenses SET IsActive = 0 WHERE LicenseID = @LicenseID;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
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

        public static DataTable GetLocalDrivingLicenseByPersonID(int PersonID)
        {
            DataTable dt = new DataTable();
            const string query = @"select Licenses.LicenseID, Licenses.ApplicationID, LicenseClasses.ClassName,
                                            Licenses.IssueDate, Licenses.ExpirationDate, Licenses.IsActive
                                            from Licenses 
                                            inner join LicenseClasses on Licenses.LicenseClass = LicenseClasses.LicenseClassID
                                            inner join Applications on Licenses.ApplicationID = Applications.ApplicationID
                                            where (Applications.ApplicantPersonID = @PersonID) AND (Applications.ApplicationTypeID <> 6)
                                            ORDER BY Licenses.LicenseID DESC;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);   
                    
                    try
                    {
                        connection.Open();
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

        public static DataTable GetInternationalLicenseByPersonID(int PersonID)
        {
            DataTable dt = new DataTable();
            const string query = @"select Licenses.LicenseID, Licenses.ApplicationID, LicenseClasses.ClassName,
                                            Licenses.IssueDate, Licenses.ExpirationDate, Licenses.IsActive
                                            from Licenses 
                                            inner join LicenseClasses on Licenses.LicenseClass = LicenseClasses.LicenseClassID
                                            inner join Applications on Licenses.ApplicationID = Applications.ApplicationID
                                            where (Applications.ApplicantPersonID = @PersonID) AND (Applications.ApplicationTypeID = 6)
                                            ORDER BY Licenses.LicenseID DESC;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                dt.Load(reader);
                        }
                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return dt;
        }

        public static DataTable GetInternationalLicenseList()
        {
            DataTable dt = new DataTable();
            const string query = @"select LicenseID, ApplicationID, DriverID, 
                                        (select LicenseID from Licenses inner join Applications 
                                        on  Licenses.ApplicationID = Applications.ApplicationID where Licenses.DriverID = R1.DriverID
                                        AND Licenses.LicenseClass = R1.LicenseClass AND R1.ApplicationTypeID <> Applications.ApplicationTypeID
                                        )as LocalLicenseID, R1.IssueDate, R1.ExpirationDate, R1.IsActive
                                        from
                                        (
                                        select Licenses.LicenseID, Licenses.ApplicationID, Licenses.DriverID,
                                        Licenses.IssueDate,Licenses.ExpirationDate, Licenses.IsActive, Licenses.LicenseClass, Applications.ApplicationTypeID
                                        from Licenses 
                                        inner join Applications on Licenses.ApplicationID = Applications.ApplicationID
                                        where Applications.ApplicationTypeID = 6)R1;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                dt.Load(reader);
                        }
                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return dt;


        }

        public static int DoesDriverHasInternationalLicense(int DriverID)
        {
            int LicenseID = -1;
            const string query = @"select Licenses.LicenseID  from Licenses
                                        inner join Applications on Licenses.ApplicationID = Applications.ApplicationID
                                        where (Applications.ApplicationTypeID = 6) and (DriverID = @DriverID);";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    try
                    {
                        connection.Open ();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int returnedID))
                            LicenseID = returnedID;
                            
                        
                    }
                    catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return LicenseID;
        }

    }
}
