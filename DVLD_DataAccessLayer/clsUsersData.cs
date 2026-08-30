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
    public class clsUsersData
    {

        public static bool FindUserByID(int ID, ref int PersonID,ref string UserName,ref string Password,ref bool isActive)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select * from Users where UserID = @ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    isFound = true;
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];


                }

                reader.Close();
            }
            catch (Exception ex)
            {
                isFound=false;
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }

       
        public static bool FindUserByUsername(ref int ID, ref int PersonID, string UserName, ref string Password, ref bool isActive)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select * from Users where UserName = @username;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@username", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    ID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];


                }

                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }

        public static int AddNewUser(int PersonID,string UserName, string Password, bool isActive)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"INSERT INTO Users
                            (PersonID,UserName,Password,IsActive)
                            VALUES
                            (@PersonID, @UserName, @Password, @isActive)
                            select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@isActive", isActive);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    UserID = InsertedID;
                }

            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return UserID;


        }

        public static bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool isActive)
        {
            int rowAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"update Users 
                            set PersonID = @PersonID,
                                UserName = @UserName,
                                Password = @Password,
                                IsActive = @isActive
                            where UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@isActive", isActive);

            try
            {
                connection.Open();
                rowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally 
            { connection.Close(); }

            return (rowAffected > 0);
        }

        public static bool DeleteUser(int UserID)
        {
            int rowAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"DELETE FROM Users
                            WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand (query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                rowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }
            finally { connection.Close(); }
            return (rowAffected > 0);
        }

        public static DataTable ListUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT Users.UserID, Users.PersonID,
                            RTRIM(LTRIM(
                            People.FirstName+ ' '+
                            People.SecondName+' '+ 
                            ISNULL(People.ThirdName, '') + ' '
                            + People.LastName 
                            ))
                            as FullName
                            , Users.UserName, Users.IsActive
                            FROM Users INNER JOIN People ON Users.PersonID = People.PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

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
            catch (Exception ex) { clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error); }
            finally { connection.Close(); }
            return dt;
        }

        public static bool IsUserExist(int UserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select Found=1 from Users where UserID = @ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close(); 
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally { connection.Close(); }
            return isFound;
        }

        public static bool IsUserExist(string UserName)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select Found=1 from Users where UserName = @username;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@username", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close(); 
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally { connection.Close(); }
            return isFound;
        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select Found=1 from Users where PersonID = @PersonID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally { connection.Close(); }
            return isFound;
        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            int rowAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"update Users 
                            set 
                                Password = @Password
                            where UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Password", NewPassword);

            try
            {
                connection.Open();
                rowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally
            { connection.Close(); }

            return (rowAffected > 0);



        }

        public static bool FindUserByUsernameAndPassword(ref int ID, ref int PersonID, string UserName,  string Password, ref bool isActive)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"select * from Users where UserName = @username and Password = @password;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@username", UserName);
            command.Parameters.AddWithValue("@password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    ID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];


                }

                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.LogTheErrorInTheEvevtViewer(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }


        public static bool IsPersonInUsersTable(int PersonID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT Found=1
                                FROM People p
                                INNER JOIN Users u
                                ON p.PersonID = u.PersonID
                                where u.PersonID = @PersonID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
            
                isFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {

            }
            finally 
            {
                connection.Close();
            }

            return isFound;

        }

    }
}
