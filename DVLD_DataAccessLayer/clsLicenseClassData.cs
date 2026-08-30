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
    public class clsLicenseClassData
    {
        public static bool FindLicenseClassByID(int licenseClassID, ref string className, ref string classDescription, ref byte minimumAllowedAge, ref byte validityLength, ref float clssFees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select * from LicenseClasses where LicenseClassID = @licenseClassID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@licenseClassID", licenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;
                    className = (string)reader["ClassName"];
                    classDescription = (string)reader["ClassDescription"];
                    minimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    validityLength = (byte)reader["DefaultValidityLength"];
                    clssFees = Convert.ToSingle(reader["ClassFees"]);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Log
                isFound = false;
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        
        public static bool FindLicenseClassByClassName(string ClassName, ref int LicenseClassID, ref string classDescription, ref byte minimumAllowedAge, ref byte validityLength, ref float clssFees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select * from LicenseClasses where ClassName = @ClassName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    LicenseClassID = (int)reader["LicenseClassID"];
                    classDescription = (string)reader["ClassDescription"];
                    minimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    validityLength = (byte)reader["DefaultValidityLength"];
                    clssFees = (float)reader["ClassFees"];
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Log
                isFound = false;
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }
            return isFound;

        }
        public static DataTable GetAllLicenseClasses()
        {
            DataTable dtLicenseClasses = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                const string query = @"select LicenseClassID, ClassName from LicenseClasses;";
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.HasRows)
                            {
                                dtLicenseClasses.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }
                }

            }

            return dtLicenseClasses;

        }
    
        public static int AddNewLicenseClass(string className,  string classDescription, byte minimumAllowedAge, byte validityLength, float classFees)
        {
            int LicenseClassID = -1;

            const string query = @"INSERT INTO LicenseClasses
                                       (ClassName
                                       ,ClassDescription
                                       ,MinimumAllowedAge
                                       ,DefaultValidityLength
                                       ,ClassFees)
                                 VALUES
                                       (@ClassName
                                       ,@ClassDescription
                                       ,@MinimumAllowedAge
                                       ,@DefaultValidityLength
                                       ,@ClassFees);SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection)) 
                {
                    command.Parameters.AddWithValue("@ClassName", className);
                    command.Parameters.AddWithValue("@ClassDescription", classDescription);
                    command.Parameters.AddWithValue("@MinimumAllowedAge", minimumAllowedAge);
                    command.Parameters.AddWithValue("@DefaultValidityLength", validityLength);
                    command.Parameters.AddWithValue("@ClassFees", classFees);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                            LicenseClassID = insertedID;


                    }
                    catch (Exception ex)
                    {
                        clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
                    }

                }
            }

            return LicenseClassID;

        }


        public static bool UpdateLicenseClass(int licenseClassID, string className, string classDescription, byte minimumAllowedAge, byte validityLength, float classFees)
        {
            int rowsAffected = 0;
            const string query = @"UPDATE LicenseClasses
                                       SET ClassName = @className
                                          ,ClassDescription = @classDescription 
                                          ,MinimumAllowedAge = @minimumAllowedAge
                                          ,DefaultValidityLength = @validityLength
                                          ,ClassFees = @classFees
                                  WHERE LicenseClassID = @licenseClassID;";

            using(SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@className", className);
                    command.Parameters.AddWithValue("@classDescription", classDescription);
                    command.Parameters.AddWithValue("@minimumAllowedAge", minimumAllowedAge);
                    command.Parameters.AddWithValue("@validityLength", validityLength);
                    command.Parameters.AddWithValue("@classFees", classFees);
                    command.Parameters.AddWithValue("@licenseClassID", licenseClassID);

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
