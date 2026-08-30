using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsUsers
    {
        public int UserID { get; set; }
        public clsPeople Person { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        enum enMode { AddNew=0, Update=1 }
        enMode Mode = enMode.AddNew;


        public clsUsers()
        {
            this.UserID = -1;
            Person = new clsPeople();
            this.UserName = string.Empty;
            this.Password = string.Empty;
            this.IsActive = false;
            Mode = enMode.AddNew;
        }

        private clsUsers(int userID, clsPeople person, string userName, string password, bool isActive)
        {
            this.UserID = userID;
            this.Person = person;
            this.UserName = userName;
            this.Password = password;
            this.IsActive = isActive;
            Mode = enMode.Update;
        }

        private bool _AddNewUser()
        {
            if (clsPeople.IsPersonExistByID(this.Person.ID))
            {
                if (!(IsUserExist(this.UserName)))
                    this.UserID = clsUsersData.AddNewUser(this.Person.ID, this.UserName, this.Password, this.IsActive);
            }
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            if (clsPeople.IsPersonExistByID(this.Person.ID))
            {
                return clsUsersData.UpdateUser(this.UserID, this.Person.ID, this.UserName, this.Password, this.IsActive);
            }
            else
            {
                return false;
            }

        }

        public static clsUsers FindUserByID(int userID)
        {
            clsPeople Person;
            int PersonID = -1;
            string UserName= "", Password="";
            bool isActive = false;

            if(clsUsersData.FindUserByID(userID,ref PersonID,ref UserName, ref Password,ref isActive))
            {
                Person = clsPeople.FindPersonInfoByID(PersonID);
                if(Person !=  null)
                {
                    return new clsUsers(userID, Person, UserName, Password, isActive);
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }

        }

        public static clsUsers FindUserByUsername(string UserName)
        {
            clsPeople Person;
            int PersonID = -1, userID = -1;
            string Password = "";
            bool isActive = false;

            if (clsUsersData.FindUserByUsername(ref userID, ref PersonID,  UserName, ref Password, ref isActive))
            {
                Person = clsPeople.FindPersonInfoByID(PersonID);
                if (Person != null)
                {
                    return new clsUsers(userID, Person, UserName, Password, isActive);
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public static clsUsers FindUserByUsernameAndPassword(string UserName, string Password)
        {
            clsPeople Person;
            int PersonID = -1, userID = -1;
            bool isActive = false;
            if(clsUsersData.FindUserByUsernameAndPassword(ref userID,ref PersonID, UserName, Password, ref isActive))
            {
                Person = clsPeople.FindPersonInfoByID(PersonID);
                if(Person != null)
                    return new clsUsers(userID, Person, UserName, Password, isActive);
                else
                    return null;
            }
            else
            {
                return null;
            }


        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();
            }

            return false;
        }

        static public bool DeleteUser(int  UserID)
        {
            return clsUsersData.DeleteUser(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return clsUsersData.ListUsers();
        }

        public static bool IsUserExist(int UserID)
        {
            return clsUsersData.IsUserExist(UserID);
        }

        public static bool IsUserExist(string UserName)
        {
            return clsUsersData.IsUserExist(UserName);
        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUsersData.IsUserExistForPersonID(PersonID);
        }

        public static bool IsPersonInUsersTable(int personID)
        {
            return clsUsersData.IsPersonInUsersTable(personID);
        }

        public  bool ChangePassword()
        {
            return clsUsersData.ChangePassword(this.UserID, this.Password);
        }

    }
}
