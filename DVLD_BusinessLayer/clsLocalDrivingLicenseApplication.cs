using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsLocalDrivingLicenseApplication
    {
        public enum enMode { AddNew=1, Update=2}
        private enMode _Mode = enMode.AddNew;
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public clsApplication Application { get; private set; }
        public int LicenseClassID { get; set; }
        public clsLicenseClass LicenseClass { get; private set; }


        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.ApplicationID = -1;
            this.Application = new clsApplication();
            this.LicenseClassID = -1;
            this.LicenseClass = new clsLicenseClass();
            this._Mode = enMode.AddNew;
        }

        private clsLocalDrivingLicenseApplication(int localDrivingLicenseApplicationID,  int applicationID, int licenseClassID)
        {
            this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.ApplicationID = applicationID;
            this.Application = clsApplication.GetApplicationInfoByID(applicationID);
            this.LicenseClassID = licenseClassID;
            this.LicenseClass =clsLicenseClass.FindLicenseClassById(licenseClassID);
            this._Mode = enMode.Update;
        }

        public static clsLocalDrivingLicenseApplication FindLocalDrivingLicenseApplicationByID(int LDLAid)
        {
            int applicationID = -1, licenseClassID=-1;
            bool isFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingApplicationInfoByID(LDLAid, ref applicationID, ref licenseClassID);
            if(isFound) 
                return new clsLocalDrivingLicenseApplication(LDLAid, applicationID, licenseClassID);
            else
                return null;
        }
        private bool _AddNewLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(this.ApplicationID, this.LicenseClassID);
            return (this.LocalDrivingLicenseApplicationID != -1);
        }
        private bool _UpdateLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationData.UpdateLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
        }
        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLocalDrivingLicenseApplication())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                        return _UpdateLocalDrivingLicenseApplication();
                    
            }
            return false;
        }
        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseApplicationData.DeleteLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID);
        }
        public bool DeleteLocalDrivingLicenseApplication()
        {
            if(!clsLocalDrivingLicenseApplicationData.DeleteLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID))
                return false;

            return clsApplication.DeleteApplication(this.ApplicationID);
        }

        public static bool HasActiveLocalDrivingLicenseApplication(int personID,  int licenseID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesPersonHaveActiveLocalDrivingLicenseApplication(personID, licenseID);
        }
        public static DataTable GetAllLocalDrivingLicenseApplicationInfo()
        {
            return clsLocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplicationInfo();
        }
        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public  bool DoesPassTestType(int TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesPassTestType(this.LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public bool DoesPassPreviousTest(clsTestType.enTestType CurrentTestType)
        {
            return DoesPassTestType(this.LocalDrivingLicenseApplicationID, ((int)CurrentTestType - 1));
        }
        public bool DoesAttendTestType(clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesAttendTestType(this.LocalDrivingLicenseApplicationID , (int)TestTypeID);
        }
        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public byte TotalTrialsPerTest(clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public static bool AttendedTest(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID) > 0;
        }
        public bool AttendedTest(clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(this.LocalDrivingLicenseApplicationID, (int)TestTypeID) > 0;
        }
        public static bool IsThereIsAnActiveScheduleTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.IsThereIsAnActiveScheduleTest(LocalDrivingLicenseApplicationID, TestTypeID) ;
        }
        public bool IsThereIsAnActiveScheduleTest(int TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.IsThereIsAnActiveScheduleTest(this.LocalDrivingLicenseApplicationID, TestTypeID) ;
        }
        public clsTest GetLastTestPerTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTest.GetLastTestPerTestType(this.LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public byte GetPassedTestCount()
        {
            return (byte)clsTestData.NumberOfPassedTestsByID(this.LocalDrivingLicenseApplicationID);
        }
        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return (byte)clsTestData.NumberOfPassedTestsByID(LocalDrivingLicenseApplicationID);
        }
        public bool PassedAllTests()
        {
            return clsTest.PassedAllTests(this.LocalDrivingLicenseApplicationID);
        }
        public bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            return clsTest.PassedAllTests(LocalDrivingLicenseApplicationID);
        }


        

        public int IssueLicenseForTheFirstTime(string Notes, int CreatedByUserID)
        {
            int DriverID = -1;

            clsDriver Driver = clsDriver.FindDriverByPersonID(this.Application.ApplicantPersonID);
            if(Driver == null)
            {
                Driver = new clsDriver();
                Driver.PersonID = this.Application.ApplicantPersonID;
                Driver.CreatedByUserID = CreatedByUserID;
                Driver.CreatedDate = DateTime.Now;

                if(Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = Driver.DriverID;
            }

            clsLicense License = new clsLicense();
            License.ApplicationID = this.ApplicationID;
            License.DriverID = DriverID;
            License.LicenseClassID = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClass.ValidityLength);
            License.Notes = Notes;
            License.PaidFees = this.LicenseClass.ClassFees;
            License.IsActive = true;
            License.IssueReason = clsLicense.enIssueReason.FirstTime;
            License.CreatedByUserID = CreatedByUserID;

            if(License.Save())
            {
                this.Application.SetComplete();
                return License.LicenseID;
            }
            else
                { return -1; }



        }
        
        public bool IsLicenseIssued()
        {
            return GetActiveLicenseID() != -1;
        }

        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(this.Application.ApplicantPersonID, this.LicenseClassID);
        }




    }
}
