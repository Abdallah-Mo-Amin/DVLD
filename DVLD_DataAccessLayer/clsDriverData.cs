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
    public class clsDriverData
    {
        public static bool FindDriverByID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;
            
            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT DriverID, PersonID, CreatedByUserID, CreatedDate
                                                FROM Drivers
                                                WHERE DriverID = @DriverID;";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                isFound = true;
                                PersonID = (int)reader["PersonID"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                CreatedDate = (DateTime)reader["CreatedDate"];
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


        public static bool FindDriverByPersonID(ref int DriverID, int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"SELECT DriverID, PersonID, CreatedByUserID, CreatedDate
                                                FROM Drivers
                                                WHERE PersonID = @PersonID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                DriverID = (int)reader["DriverID"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                CreatedDate = (DateTime)reader["CreatedDate"];
                            }
                        }
                    }
                    catch (SqlException ex) 
                    {
                        isFound = false;
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }

            }
            return isFound;
        }

        public static int AddNewDriver(int PersonID, int CreatedByUserID)
        {
            int DriverID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"INSERT INTO Drivers
                                               (PersonID
                                               ,CreatedByUserID
                                               ,CreatedDate)
                                         VALUES
                                               (@PersonID
                                               ,@CreatedByUserID
                                               ,@CreatedDate);SELECT SCOPE_IDENTITY();";

                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                        {
                            DriverID = insertedID;
                        }
                    }
                    catch (SqlException ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }    
            }
            return DriverID;
        }

        public static bool UpdatedDriverInfo(int DriverID, int PersonID, int CreatedByUserID)
        {
            int rowsAffected = 0;
            const string query = @"UPDATE Drivers
                                   SET PersonID = @PersonID 
                                      ,CreatedByUserID = @CreatedByUserID
                                      ,CreatedDate = @CreatedDate
                                WHERE DriverID = @DriverID;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    command.Parameters.AddWithValue("@DriverID", DriverID);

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

        public static bool DeleteDriverInfo(int DriverID)
        {
            int rowsAffected = 0;
            const string query = @"DELETE FROM Drivers
                                WHERE DriverID = @DriverID;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DriverID", DriverID);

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

        public static bool IsDriverExistByDriverID(int DriverID)
        {
            bool isFound = false;
            const string query = @"SELECT Found=1 FROM Drivers WHERE DriverID = @DriverID;";
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.HasRows)
                                isFound = true;
                        }
                    }
                    catch (SqlException ex) 
                    {
                        isFound = false;
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }

            return isFound;
        }

        public static bool IsDriverExistByPersonID(int PersonID)
        {
            bool isFound = false;

            const string query = @"SELECT Found=1 FROM Drivers WHERE PersonID = @PersonID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID ", PersonID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                isFound = true;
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
        public static DataTable GetDriversInfo()
        {
            DataTable dt = new DataTable();

            using( SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString) )
            {
                const string query = @"SELECT Drivers.DriverID, Drivers.PersonID, People.NationalNo,People.FirstName + People.SecondName 
                                            + ISNULL(People.ThirdName, '') +
                                            People.LastName as FullName, Drivers.CreatedDate,
                                            (select COUNT(LicenseID) from Licenses WHERE Licenses.DriverID = Drivers.DriverID) AS ActiveLicenses
                                            FROM Drivers
                                            inner join People ON Drivers.PersonID = People.PersonID;";


                using(SqlCommand command = new SqlCommand(query,connection))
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
                    catch (Exception ex)
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }
    }
}
