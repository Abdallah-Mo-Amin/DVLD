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
    public class clsDetainedLicenseData
    {
        public static bool IsDetainedLicense(int LicenseID)
        {
            bool isFound = false;
            string query = @"SELECT Found=1 FROM DetainedLicenses
                                WHERE LicenseID = @LicenseID AND IsReleased = 0";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.HasRows)
                            isFound = true;
                    }

                }
            }

            return isFound;

        }
    
        public static bool GetDetainedLiceneseInfoByDetainID(int DetainID, ref int LicenseID, ref DateTime DetainDate, ref float FineFees, 
            ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;

            const string query = @"SELECT DetainID, LicenseID, DetainDate,
                                        FineFees, CreatedByUserID, IsReleased,
                                        ReleaseDate, ReleasedByUserID, ReleaseApplicationID
                                        FROM     DetainedLicenses WHERE (DetainID = @DetainID);";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using( SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@DetainID", DetainID);

                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                LicenseID = (int)reader["LicenseID"];
                                DetainDate = (DateTime)reader["DetainDate"];
                                FineFees = (float)reader["FineFees"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];

                                IsReleased = (bool)reader["IsReleased"];

                                if(reader["ReleaseDate"] == System.DBNull.Value)
                                    ReleaseDate = DateTime.MinValue;
                                else
                                    ReleaseDate = (DateTime)reader["ReleaseDate"];


                                if(reader["ReleasedByUserID"] == DBNull.Value)
                                    ReleasedByUserID = -1;
                                else
                                    ReleasedByUserID = (int)reader["ReleasedByUserID"];


                                if(reader["ReleaseApplicationID"] == DBNull.Value)
                                    ReleaseApplicationID = -1;
                                else
                                    ReleaseApplicationID = (int)reader["ReleaseApplicationID"];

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


        public static bool GetDetainedLiceneseInfoByLicenseID(ref int DetainID, int LicenseID, ref DateTime DetainDate, ref float FineFees, 
            ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;

            const string query = @"SELECT TOP 1 DetainID, LicenseID, DetainDate,
                                        FineFees, CreatedByUserID, IsReleased,
                                        ReleaseDate, ReleasedByUserID, ReleaseApplicationID
                                        FROM     DetainedLicenses WHERE (LicenseID = @LicenseID) ORDER BY DetainID DESC;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using( SqlCommand command = new SqlCommand(query,connection))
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
                                DetainID = (int)reader["DetainID"];
                                DetainDate = (DateTime)reader["DetainDate"];
                                FineFees = Convert.ToSingle(reader["FineFees"]);
                                CreatedByUserID = (int)reader["CreatedByUserID"];

                                IsReleased = (bool)reader["IsReleased"];

                                if(reader["ReleaseDate"] == System.DBNull.Value)
                                    ReleaseDate = DateTime.MinValue;
                                else
                                    ReleaseDate = (DateTime)reader["ReleaseDate"];


                                if(reader["ReleasedByUserID"] == DBNull.Value)
                                    ReleasedByUserID = -1;
                                else
                                    ReleasedByUserID = (int)reader["ReleasedByUserID"];


                                if(reader["ReleaseApplicationID"] == DBNull.Value)
                                    ReleaseApplicationID = -1;
                                else
                                    ReleaseApplicationID = (int)reader["ReleaseApplicationID"];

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

        public static DataTable GetAllDetainedLicensesInfo()
        {
            DataTable dt = new DataTable();
            const string query = @"SELECT  DetainedLicenses.DetainID, DetainedLicenses.LicenseID, DetainedLicenses.DetainDate,
                                            DetainedLicenses.IsReleased,DetainedLicenses.FineFees, DetainedLicenses.ReleaseDate, People.NationalNo, 
                                            FullName = People.FirstName + ' ' + People.SecondName 
                                            + ISNULL(' ' + People.ThirdName, '') + ' ' + People.LastName ,
                                            ReleaseApplicationID
                                            FROM DetainedLicenses 
                                            INNER JOIN Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID
                                            INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                                            INNER JOIN People ON Drivers.PersonID = People.PersonID
                                            ORDER BY DetainID DESC;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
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
        

        public static int AddNewDetainedLicense(int LicenseID, DateTime DetainDate, float FineFees,
            int CreatedByUserID, bool IsReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int DetainID = -1;
            const string query = @"INSERT INTO DetainedLicenses
                                               (LicenseID
                                               ,DetainDate
                                               ,FineFees
                                               ,CreatedByUserID
                                               ,IsReleased
                                               ,ReleaseDate
                                               ,ReleasedByUserID
                                               ,ReleaseApplicationID)
                                         VALUES
                                               (@LicenseID
                                               ,@DetainDate
                                               ,@FineFees
                                               ,@CreatedByUserID
                                               ,@IsReleased
                                               ,@ReleaseDate
                                               ,@ReleasedByUserID
                                               ,@ReleaseApplicationID);select SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    command.Parameters.AddWithValue("@DetainDate", DetainDate);
                    command.Parameters.AddWithValue("@FineFees", FineFees);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@IsReleased", IsReleased);

                    if(ReleaseDate != DateTime.MinValue )
                        command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                    else
                        command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);

                    if(ReleasedByUserID == -1)
                        command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);

                    if( ReleaseApplicationID == -1)
                        command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if(result != null  && int.TryParse(result.ToString(), out int insertedID))
                            DetainID = insertedID;
                    }
                    catch (Exception ex) 
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }
            return DetainID;
        }

        public static bool UpdateDetainLicense(int DetainID, int LicenseID, DateTime DetainDate, float FineFees,
            int CreatedByUserID, bool IsReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int rowsAffected = 0;

            const string query = @"UPDATE DetainedLicenses
                                           SET LicenseID = @LicenseID
                                              ,DetainDate = @DetainDate
                                              ,FineFees = @FineFees
                                              ,CreatedByUserID = @CreatedByUserID
                                              ,IsReleased = @IsReleased
                                              ,ReleaseDate = @ReleaseDate
                                              ,ReleasedByUserID = @ReleasedByUserID
                                              ,ReleaseApplicationID = @ReleaseApplicationID
                                         WHERE DetainID = @DetainID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    command.Parameters.AddWithValue("@DetainDate", DetainDate);
                    command.Parameters.AddWithValue("@FineFees", FineFees);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@IsReleased", IsReleased);

                    if( ReleaseDate != DateTime.MinValue )
                        command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                    else
                        command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);

                    if(ReleasedByUserID == -1)
                        command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                    
                    
                    if(ReleaseApplicationID == -1)
                        command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                    
                    command.Parameters.AddWithValue("@DetainID", DetainID);


                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }

                }
            }
            return (rowsAffected > 0);

        }

        public static bool ReleaseDetainedLicense(int DetainID, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int rowsAffected = 0;
            const string query = @"UPDATE DetainedLicenses
                                           SET IsReleased = 1
                                              ,ReleaseDate = @ReleaseDate
                                              ,ReleasedByUserID = @ReleasedByUserID
                                              ,ReleaseApplicationID = @ReleaseApplicationID
                                         WHERE DetainID = @DetainID;";


            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DetainID", DetainID);
                    command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                    command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                    command.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex) 
                    { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }
                }
            }

            return rowsAffected > 0;
        }
    }
}
