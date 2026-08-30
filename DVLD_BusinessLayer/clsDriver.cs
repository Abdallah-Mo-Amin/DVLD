using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsDriver
    {
        public enum enMode { AddNew=1, Update=2};
        private enMode _Mode = enMode.AddNew;
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public clsPeople PersonInfo {  get; private set; }
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedByUser { get; private set; }
        public DateTime CreatedDate { get; set; }


        public clsDriver()
        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate= DateTime.MinValue;
        }
        private clsDriver(int driverID, int personID, int createdByUserID,  DateTime createdDate)
        {
            this.DriverID = driverID;
            this.PersonID = personID;
            this.PersonInfo = clsPeople.FindPersonInfoByID(personID);
            this.CreatedByUserID = createdByUserID;
            this.CreatedByUser = clsUsers.FindUserByID(createdByUserID);
            this.CreatedDate = createdDate;
            this._Mode = enMode.Update;
        }

        public static clsDriver FindDriverInfoByID(int driverID)
        {
            int personID=-1, createdByUserID=-1;
            DateTime createdDate= DateTime.MinValue;

            if(clsDriverData.FindDriverByID(driverID, ref personID, ref createdByUserID, ref createdDate))
                return new clsDriver(driverID, personID, createdByUserID, createdDate);
            else
                return null;
        }

        public static clsDriver FindDriverByPersonID(int personID)
        {
            int DriverID = -1, createdByUserID = -1;
            DateTime createdDate = DateTime.MinValue;

            if (clsDriverData.FindDriverByPersonID(ref DriverID, personID, ref createdByUserID, ref createdDate))
                return new clsDriver(DriverID, personID, createdByUserID, createdDate);
            else
                return null;
        }

        private bool _AddNewDriver()
        {
            this.DriverID = clsDriverData.AddNewDriver(this.PersonID, this.CreatedByUserID);
            return (this.DriverID != -1);
        }

        private bool _UpdateDriverInfo()
        {
            return clsDriverData.UpdatedDriverInfo(this.DriverID, this.PersonID, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if(_AddNewDriver())
                    {
                        this._Mode= enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                            return _UpdateDriverInfo();
                        }
            return false;
        }

        public static bool DeleteDriver(int  driverID)
        {
            return clsDriverData.DeleteDriverInfo(driverID);
        }

        public static bool IsDriverExistByDriverID(int driverID)
        {
            return clsDriverData.IsDriverExistByDriverID(driverID);
        }
        public static bool IsDriverExistByPersonID(int personID)
        {
            return clsDriverData.IsDriverExistByPersonID(personID);
        }
        public static DataTable GetDriversList()
        {
            return clsDriverData.GetDriversInfo();
        }

        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetLicenses(DriverID);
        }

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsLicense.GetInternationalLicenses(DriverID);
        }


    }
}
