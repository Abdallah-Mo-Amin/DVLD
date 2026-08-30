using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew=0, Update=1 }
        private enMode _Mode = enMode.AddNew;
        public int DetainedID { get; set; }
        public int LicenseID { get; set; }
        //public clsLicense License { get; private set; }
        public DateTime DetainDate { get; set; }
        public float FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedUser { get; private set; }
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public clsUsers ReleasedUser { get; private set; }
        public int ReleaseApplicationID {  get; set; }
        public clsApplication ReleasedApplication { get; private set; }


        public clsDetainedLicense()
        {
            this.DetainedID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.MinValue;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleaseDate = DateTime.MinValue;
            this.ReleasedByUserID = -1;
            this.ReleaseApplicationID = -1;
            this._Mode = enMode.AddNew;
        }

        private clsDetainedLicense(int detainedID, int licenseID, DateTime detainDate, float fineFees, 
            int createdByUserID, bool isReleased, DateTime releaseDate,int releasedByUserID, int releaseApplicationID)
        {
            this.DetainedID= detainedID;
            this.LicenseID= licenseID;
            //this.License = clsLicense.FindLicenseByLicenseID(licenseID);
            this.DetainDate= detainDate;
            this.FineFees= fineFees;
            this.CreatedByUserID= createdByUserID;
            this.CreatedUser = clsUsers.FindUserByID(createdByUserID);
            this.IsReleased= isReleased;
            this.ReleaseDate = releaseDate;
            this.ReleasedByUserID = releasedByUserID;
            this.ReleasedUser = clsUsers.FindUserByID(releasedByUserID);
            this.ReleaseApplicationID = releaseApplicationID;
            this.ReleasedApplication= clsApplication.GetApplicationInfoByID(releaseApplicationID);
            this._Mode = enMode.Update;
        }


        public static bool IsDetainedLicense(int  licenseID)
        {
            return clsDetainedLicenseData.IsDetainedLicense(licenseID);
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, int ApplicationID)
        {
            //this.ReleaseDate = DateTime.Now;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ApplicationID;
            this.IsReleased = clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainedID, ReleasedByUserID, ApplicationID);
            return this.IsReleased;
            //return Save();
        }

        public static clsDetainedLicense FindDetainedLiceneseInfoByDetainID(int DetainID)
        {
            int LicenseID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
            DateTime DeatinDate = DateTime.MinValue, ReleaseDate= DateTime.MinValue;
            float FineFees = 0;
            bool isReleased = false;

            if(clsDetainedLicenseData.GetDetainedLiceneseInfoByDetainID(DetainID, ref LicenseID, ref DeatinDate, ref FineFees, ref CreatedByUserID, 
                ref isReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainID, LicenseID, DeatinDate, FineFees, CreatedByUserID, isReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            else
                return null;

        }

        public static clsDetainedLicense FindDetainedLiceneseInfoByLicenseID(int LicenseID)
        {
            int DetainID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
            DateTime DeatinDate = DateTime.MinValue, ReleaseDate = DateTime.MinValue;
            float FineFees = 0;
            bool isReleased = false;

            if (clsDetainedLicenseData.GetDetainedLiceneseInfoByLicenseID(ref DetainID,  LicenseID, ref DeatinDate, ref FineFees, ref CreatedByUserID,
                ref isReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainID, LicenseID, DeatinDate, FineFees, CreatedByUserID, isReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            else
                return null;

        }

        private bool _AddNewDetainedLicense()
        {
            this.DetainedID = clsDetainedLicenseData.AddNewDetainedLicense(this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased,
                this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);

            return (this.DetainedID != -1);
        }

        private bool _UpdateDetainLicense()
        {
            return clsDetainedLicenseData.UpdateDetainLicense(this.DetainedID, this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased,
                this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDetainedLicense())
                    {
                        this._Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdateDetainLicense();
            }
            return false;
        }

        public static DataTable GetAllDetainedLicensesList()
        {
            return clsDetainedLicenseData.GetAllDetainedLicensesInfo();
        }

    }
}
