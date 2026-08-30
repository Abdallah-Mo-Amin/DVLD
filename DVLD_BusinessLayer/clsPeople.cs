using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsPeople
    {

        public enum enMode { AddNew=0, Update=1};
        public enMode Mode = enMode.AddNew;

        public int ID {  get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName {  get; set; }
        public string LastName {  get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        //public string CountryName {  get; set; }
        public int CountryID { get; set; }
        public clsCountries CountryInfo { get; set; }
        public string ImagePath { get; set; }


        public clsPeople()
        {
            this.ID = -1;
            this.NationalNo = string.Empty;
            this.FirstName = string.Empty;
            this.SecondName = string.Empty;
            this.ThirdName = string.Empty;
            this.LastName = string.Empty;
            this.DateOfBirth = DateTime.Now;
            this.Gender = 0;
            this.Address = string.Empty;
            this.Phone = string.Empty;
            this.Email = string.Empty;
            //this.CountryName = string.Empty;
            this.CountryInfo = new clsCountries();
            this.ImagePath = string.Empty;
            Mode =enMode.AddNew;
        }

        
        private clsPeople(int ID, string NationalNo, string FirstName,
            string SecondName, string ThirdName, string LastName, DateTime DateOfBirth,
            byte Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            this.ID = ID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gender;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.CountryID = CountryID;
            this.CountryInfo = clsCountries.Find(CountryID);
            this.ImagePath = ImagePath;
            Mode = enMode.Update;

        }

       

        private bool _AddNewPerson()
        {
            this.ID = clsPeopleData.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gender, this.Address, this.Phone, this.Email, this.CountryID, this.ImagePath);
            return (this.ID != -1);
        }
        private bool _UpdatePerson()
        {
            return clsPeopleData.UpdatePersonInfo(this.ID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gender, this.Address, this.Phone, this.Email, this.CountryID, this.ImagePath);
        }

        public static clsPeople     FindPersonInfoByID(int ID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "",  ImagePath = "";
            int CountryID = -1;
            byte Gender=0;
            DateTime DateOfBirth = DateTime.Now;

            if(clsPeopleData.FindPersonByID(ID,ref NationalNo,ref FirstName,ref SecondName,ref ThirdName,ref LastName,ref DateOfBirth,ref Gender,ref Address,ref Phone,ref Email,ref CountryID,ref ImagePath))
            {
                return new clsPeople(ID, NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gender,Address,Phone,Email,CountryID,ImagePath);
            }
            else
            {
                return null;
            }

        }

        public static clsPeople FindPersonInfoByNationalNo(string NationalNo)
        {
            int ID = -1;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", CountryName = "", ImagePath = "";
            int CountryID = -1;
            byte Gender = 222;
            DateTime DateOfBirth = DateTime.Now;

            if(clsPeopleData.FindPersonByNationalNo(NationalNo, ref ID,ref FirstName,ref SecondName,ref ThirdName,ref LastName,ref DateOfBirth,ref Gender,ref Address,ref Phone,ref Email,ref CountryID,ref ImagePath))
            {
                return new clsPeople(ID, NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gender,Address,Phone,Email,CountryID,ImagePath);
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
                    if(_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdatePerson();
            }

            return false;
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPeopleData.DeletePerson(PersonID);
        }

        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();
            return clsPeopleData.ListPeople();
        }

        public static bool IsPersonExistByID(int PersonID)
        {
            return clsPeopleData.IsPersonExist(PersonID);
        }

        public static bool IsPersonExistByNationalNo(string NationalNo)
        {
            return clsPeopleData.IsPersonExist(NationalNo);
        }

        public string FullName()
        {
            return this.FirstName + " " + this.SecondName + " " + this.ThirdName + " " + this.LastName;
        }

        public string GetGender()
        {
            return (this.Gender == 0 ? "Male" : "Female");
        }

        public static bool IsPersonReferenced(int PersonID)
        {
            return clsPeopleData.IsPersonReferenced(PersonID);
        }

    }
}
